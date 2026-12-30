using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using TCPClient;
using knj.util;
using knj.Db.Dao;
using knj.Db.Entity;

namespace knj.Communication
{
    public class S2F41ReceivedEventArgs : EventArgs
    {
        public string RawMessage { get; set; }
        /// <summary>內容1: 設備代碼（設備IP）</summary>
        public string DeviceCode { get; set; }
        /// <summary>內容2: 參數代碼（消息下發:C001+8位隨機值）</summary>
        public string ParamCode { get; set; }
        /// <summary>內容3: 參數值（消息内容）</summary>
        public string ParamValue { get; set; }
    }
    public class TripodSecsTemplate
    {
        public string eqpId = "EAP";

        public SimpleAsyncTcpClient tcpClient;

        private readonly SecsMessageRecordDao _secsLogDao = new();

        public bool connectedFlagSecs = false;
        public bool readSuccessFlagSecs = true;
        private bool reConnectedSecsFlag = true; // 是否需要重连
        private string ipAddress;
        private int port;
        static string preClientLog = "";

        // 添加连接状态变化事件
        public event EventHandler<bool> ConnectionStatusChanged;
        // 添加收到消息事件
        public event EventHandler<S2F41ReceivedEventArgs> S2F41Received;

        public TripodSecsTemplate(string ip, int port)
        {
            this.ipAddress = ip;
            this.port = port;
            ConnectToSecs(ip, port);
        }

        /// <summary>
        /// 记录Secs日志：写后台log + 写数据库，不触发UI
        /// </summary>
        private void LogSecs(string message)
        {
            LogUtil.Info($"[{eqpId}] {message}");
            try
            {
                _secsLogDao.Save(new SecsMessageRecord
                {
                    Time = DateTime.Now,
                    Message = message
                });
            }
            catch { }
        }

        /// <summary>
        /// 记录Secs错误日志：写后台log + 写数据库，不触发UI
        /// </summary>
        private void LogSecsError(string message, Exception ex = null)
        {
            if (ex != null)
                LogUtil.Error($"[{eqpId}] {message}", ex);
            else
                LogUtil.Error($"[{eqpId}] {message}");
            try
            {
                _secsLogDao.Save(new SecsMessageRecord
                {
                    Time = DateTime.Now,
                    Message = $"[ERROR] {message}"
                });
            }
            catch { }
        }


        /// <summary>
        /// 连接SECS服务器（无限重连，阻塞直到连接成功）
        /// </summary>
        /// <param name="secsIP">服务器IP</param>
        /// <param name="port">端口</param>
        /// <returns>连接是否成功</returns>
        public bool ConnectToSecs(string secsIP, int port)
        {
            int retry = 0;
            while (true)
            {
                try
                {
                    if (tcpClient == null)
                    {
                        //获取IP
                        IPAddress ip = IPAddress.Parse(secsIP.Trim());

                        tcpClient = new SimpleAsyncTcpClient(secsIP, port);
                        tcpClient.Encoding = Encoding.UTF8;

                        //与服务器的连接发生异常事件
                        tcpClient.ServerExceptionOccurred +=
                          new EventHandler<TcpServerExceptionOccurredEventArgs>(secs_ServerExceptionOccurred);
                        //与服务器的连接已建立事件
                        tcpClient.ServerConnected +=
                          new EventHandler<TcpServerConnectedEventArgs>(secs_ServerConnected);
                        //与服务器的连接已断开事件
                        tcpClient.ServerDisconnected +=
                          new EventHandler<TcpServerDisconnectedEventArgs>(secs_ServerDisconnected);
                        //收到服务器的消息事件
                        tcpClient.DatagramReceived +=
                          new EventHandler<TcpDatagramReceivedEventArgs<byte[]>>(secs_DatagramReceived);
                    }
                    //启动客户端
                    tcpClient.Connect();
                    retry = 0;   // 连上后重置计数
                    return true;
                }
                catch (Exception ex)
                {
                    LogSecsError($"SECS连接失败: {ex.Message}");
                    tcpClient?.Dispose();
                    tcpClient = null;

                    retry++;
                    int delay = Math.Min(retry, 30); // 1s, 2s, 3s... 最大30s
                    LogSecsError($"SECS重连第{retry}次，等待{delay}秒...");
                    Thread.Sleep(TimeSpan.FromSeconds(delay));
                    // while(true) 继续无限重连
                }
            }
        }

        /// <summary>
        /// SECS服务器异常事件处理
        /// </summary>
        private void secs_ServerExceptionOccurred(object sender, TcpServerExceptionOccurredEventArgs e)
        {
            LogSecsError($"SECS TCP客户端异常: {e.Exception.Message}");
            LogSecsError("SECS TCP客户端异常", e.Exception);
        }

        /// <summary>
        /// SECS服务器连接成功事件处理
        /// </summary>
        private void secs_ServerConnected(object sender, TcpServerConnectedEventArgs e)
        {
            LogSecs("连接成功");
            connectedFlagSecs = true;
            ConnectionStatusChanged?.Invoke(this, true);
        }

        /// <summary>
        /// SECS服务器断开连接事件处理
        /// </summary>
        private void secs_ServerDisconnected(object sender, TcpServerDisconnectedEventArgs e)
        {
            tcpClient?.Dispose();
            tcpClient = null;
            connectedFlagSecs = false;
            ConnectionStatusChanged?.Invoke(this, false);

            if (reConnectedSecsFlag)
            {
                LogSecs("连接关闭,10秒后尝试重连");
                for (int i = 0; i < 10; i++)
                {
                    if (reConnectedSecsFlag)
                    {
                        Thread.Sleep(1000);
                    }
                    else
                    {
                        break;
                    }
                }
                if (reConnectedSecsFlag)
                {
                    ConnectToSecs(ipAddress.ToString(), port);
                }
            }
            else
            {
                LogSecs(preClientLog + "连接主动断开");
            }
        }

        private void secs_DatagramReceived(object sender, TcpDatagramReceivedEventArgs<byte[]> e)
        {
            try
            {
                string message = Encoding.UTF8.GetString(e.Datagram);
                LogSecs($"SECS <== {message}");

                if (message.StartsWith("S2F41"))
                {
                    ParseAndRaiseS2F41(message);
                }
                else if (HasHeader(message, "S1F3"))
                {
                    // 设备状态查询：回复当前设备状态
                    ReplyS1F4();
                }
            }
            catch (Exception ex)
            {
                LogSecsError("解析接收消息失败", ex);
            }
        }

        /// <summary>
        /// 向SECS发送消息并等待回复
        /// </summary>
        /// <param name="id">消息ID</param>
        /// <param name="msg">消息内容</param>
        /// <returns>回复内容</returns>
        public string SendWithReply(string msg)
        {
            try
            {
                if (!msg.StartsWith("S"))
                {
                    LogSecs($"消息不是S开头");
                    return "not send";
                }
                if (!msg.Contains("F"))
                {
                    LogSecs($"消息不是F开头");
                    return "not send";
                }
                if (!msg.Contains("$"))
                {
                    LogSecs($"消息不含$");
                    return "not send";
                }
                LogSecs($"SECS --> {msg}");
                if (connectedFlagSecs && tcpClient != null)
                {
                    string reply = tcpClient.SendWithReply(1, msg);
                    LogSecs($"SECS <-- {reply ?? "未接收到返回值"}");
                    return reply;
                }
                else
                {
                    LogSecsError("SECS消息发送失败,原因:连接已断开");
                }
            }
            catch (Exception ex)
            {
                LogSecsError("发送SECSClient失败");
                LogSecsError($"发送SECS信息失败: Message => {msg}", ex);
            }
            return null;
        }

        public string SendWithoutReply(string msg)
        {
            try
            {
                if (!msg.StartsWith("S"))
                {
                    LogSecs($"消息不是S开头");
                    return "not send";
                }
                if (!msg.Contains("F"))
                {
                    LogSecs($"消息不包含F");
                    return "not send";
                }
                if (!msg.Contains("$"))
                {
                    LogSecs($"消息不含$");
                    return "not send";
                }

                LogSecs($"SECS --> {msg}");

                if (connectedFlagSecs && tcpClient != null)
                {
                    // 使用UTF8编码发送，不等待回复
                    tcpClient.Send(Encoding.UTF8.GetBytes(msg));
                }
                else
                {
                    LogSecsError("SECS消息发送失败,原因:连接已断开");
                }
                return msg;
            }
            catch (Exception ex)
            {
                LogSecsError($"发送SECS信息失败: Message => {msg}", ex);
                return "Send Error";
            }
        }

        private void ParseAndRaiseS2F41(string message)
        {
            try
            {
                string msg = message.TrimEnd(';');
                string[] parts = msg.Split('$');

                // 报文格式：S2F41$設備代碼$參數代碼$參數值;
                string deviceCode = parts.Length > 1 ? parts[1] : "";
                string paramCode = parts.Length > 2 ? parts[2] : "";
                string paramValue = parts.Length > 3 ? parts[3] : "";

                LogSecs($"收到S2F41: DeviceCode={deviceCode}, ParamCode={paramCode}, ParamValue={paramValue}");

                S2F41Received?.Invoke(this, new S2F41ReceivedEventArgs
                {
                    RawMessage = message,
                    DeviceCode = deviceCode,
                    ParamCode = paramCode,
                    ParamValue = paramValue
                });
            }
            catch (Exception ex)
            {
                LogSecsError("解析S2F41消息失败", ex);
            }
        }

        /// <summary>判断报文是否包含指定 SxFy 报文头（兼容带/不带 設備IP$ 前缀）</summary>
        private static bool HasHeader(string message, string header)
        {
            string[] parts = message.Split('$');
            return parts.Any(p => p.Equals(header, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 回复设备状态查询：S1F4$狀態代碼
        /// 按三色灯推导：紅=006 Others、綠=003 Run、黃=001 IDLE
        /// </summary>
        private void ReplyS1F4()
        {
            string code = GetEqpStatusCode();
            SendWithoutReply($"S1F4${code};");
            LogSecs($"S1F3 收到设备状态查询，回复 S1F4: {code}");
        }

        private static string GetEqpStatusCode()
        {
            var status = Global.mcPlc?.Status;
            if (status == null) return "001";

            if (status.LampRed) return "006";
            if (status.LampGreen) return "003";
            return "001";
        }

        /// <summary>
        /// 消息反馈
        /// 报文格式：S2F42$設備代碼$參數代碼$人員工號$結果回覆信息;
        /// </summary>
        public string S2F42(string deviceCode, string paramCode, string employeeId, int result)
        {
            string sendMsg = $"S2F42${deviceCode}${paramCode}${employeeId}${result};";
            return SendWithoutReply(sendMsg);
        }

        /// <summary>
        /// 机台报警记录上传
        /// </summary>
        public string S5F01(string msg)
        {
            string sendMsg = $"S5F01${msg};";
            return SendWithoutReply(sendMsg);
        }

        /// <summary>
        /// 安灯系统
        /// </summary>
        /// <param name="msg">消息内容</param>
        /// <returns></returns>
        public string S6F36(string msg)
        {
            string sendMsg = $"S6F36${msg};";
            return SendWithoutReply(sendMsg);
        }

        /// <summary>
        /// 液位计上报
        /// </summary>
        /// <param name="msg">消息内容</param>
        /// <returns></returns>
        public string S6F37(string msg)
        {
            string sendMsg = $"S6F37{msg}";
            return SendWithoutReply(sendMsg);
        }

        /// <summary>
        /// 入账发送消息
        /// </summary>
        /// <param name="msg">消息内容</param>
        /// <returns></returns>
        public string S15F29(string msg)
        {
            string sendMsg = $"S15F29{msg}";
            return SendWithReply(sendMsg);
        }

        /// <summary>
        /// 设备灯号
        /// </summary>
        /// <param name="msg">消息内容</param>
        /// <returns></returns>
        public string S2F14(string msg)
        {
            string sendMsg = $"S2F14{msg}";
            return SendWithoutReply(sendMsg);
        }

        /// <summary>
        /// 光电感应器
        /// </summary>
        /// <param name="msg">消息内容</param>
        /// <returns></returns>
        public string S6F25(string msg)
        {
            string sendMsg = $"S6F25{msg}";
            return SendWithoutReply(sendMsg);
        }

        /// <summary>
        /// 生产履历上报
        /// </summary>
        /// <param name="msg">消息内容</param>
        /// <returns></returns>
        public string S6F11(string msg)
        {
            string sendMsg = $"S6F11{msg}";
            return SendWithoutReply(sendMsg);
        }

        public string S15F21(string msg)
        {
            string sendMsg = $"S15F21{msg}";
            return SendWithoutReply(sendMsg);
        }

        public string S15F31(string msg)
        {
            string sendMsg = $"S15F31{msg}";
            return SendWithoutReply(sendMsg);
        }

        /// <summary>
        /// 槽别添加参数上报
        /// </summary>
        public string S15F38(string msg)
        {
            string sendMsg = $"S15F38{msg}";
            return SendWithoutReply(sendMsg);
        }

    }
}
