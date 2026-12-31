using System;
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

        public SimpleAsyncTcpClient? tcpClient;

        private readonly SecsMessageRecordDao _secsLogDao = new();

        public volatile bool connectedFlagSecs = false;
        public bool readSuccessFlagSecs = true;
        private readonly string _ipAddress;
        private readonly int _port;
        private readonly object _connectionLock = new();
        private volatile bool _handshakeCompleted;
        private bool _onlineConfirmationRequested;
        private string? _expectedHandshakeReply;
        private TaskCompletionSource<bool>? _handshakeReply;
        private TaskCompletionSource<string?>? _pendingReply;

        private const int ConnectReplyTimeoutMs = 5000;
        private const int OnlineReplyTimeoutMs = 3000;
        private const int HandshakeRetryMs = 3000;

        public bool IsOnline => _handshakeCompleted;

        // 添加连接状态变化事件
        public event EventHandler<bool>? ConnectionStatusChanged;
        // 添加收到消息事件
        public event EventHandler<S2F41ReceivedEventArgs>? S2F41Received;

        public TripodSecsTemplate(string ip, int port)
        {
            _ipAddress = ip;
            _port = port;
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
        private void LogSecsError(string message, Exception? ex = null)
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
        /// 启动 TCP 连接，连通后由连接事件启动握手。
        /// </summary>
        /// <param name="secsIP">服务器IP</param>
        /// <param name="port">端口</param>
        /// <returns>连接是否已启动</returns>
        public bool ConnectToSecs(string secsIP, int port)
        {
            int retry = 0;
            while (true)
            {
                SimpleAsyncTcpClient? client = null;
                try
                {
                    lock (_connectionLock)
                    {
                        if (tcpClient != null) return true;

                        client = new SimpleAsyncTcpClient(IPAddress.Parse(secsIP.Trim()), port)
                        {
                            Encoding = Encoding.UTF8
                        };
                        client.ServerExceptionOccurred += secs_ServerExceptionOccurred;
                        client.ServerConnected += secs_ServerConnected;
                        client.ServerDisconnected += secs_ServerDisconnected;
                        client.DatagramReceived += (_, e) => HandleDatagram(client, e.Datagram);
                        tcpClient = client;
                    }

                    client.Connect();
                    return true;
                }
                catch (Exception ex)
                {
                    LogSecsError($"SECS连接失败: {ex.Message}");
                    if (client != null && ResetConnection(client))
                        client.Dispose();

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
        private void secs_ServerExceptionOccurred(object? sender, TcpServerExceptionOccurredEventArgs e)
        {
            LogSecsError($"SECS TCP客户端异常: {e.Exception.Message}");
            LogSecsError("SECS TCP客户端异常", e.Exception);
        }

        /// <summary>
        /// SECS服务器连接成功事件处理
        /// </summary>
        private void secs_ServerConnected(object? sender, TcpServerConnectedEventArgs e)
        {
            if (sender is not SimpleAsyncTcpClient client) return;
            lock (_connectionLock)
            {
                if (client != tcpClient) return;
                _handshakeCompleted = false;
                _onlineConfirmationRequested = false;
                connectedFlagSecs = true;
            }

            LogSecs("连接成功");
            ConnectionStatusChanged?.Invoke(this, true);

            // TCP 客户端在连接事件返回后开始接收，握手在后台等待应答。
            _ = Task.Run(() => HandshakeAsync(client));
        }

        /// <summary>
        /// SECS服务器断开连接事件处理
        /// </summary>
        private void secs_ServerDisconnected(object? sender, TcpServerDisconnectedEventArgs e)
        {
            if (sender is not SimpleAsyncTcpClient client || !ResetConnection(client)) return;

            client.Dispose();
            ConnectionStatusChanged?.Invoke(this, false);
            LogSecs("连接关闭，10秒后尝试重连");
            _ = Task.Run(async () =>
            {
                await Task.Delay(TimeSpan.FromSeconds(10));
                ConnectToSecs(_ipAddress, _port);
            });
        }

        private bool ResetConnection(SimpleAsyncTcpClient client)
        {
            lock (_connectionLock)
            {
                if (client != tcpClient) return false;

                connectedFlagSecs = false;
                _handshakeCompleted = false;
                _onlineConfirmationRequested = false;
                tcpClient = null;
                _handshakeReply?.TrySetResult(false);
                _handshakeReply = null;
                _expectedHandshakeReply = null;
                _pendingReply?.TrySetResult(null);
                _pendingReply = null;
                return true;
            }
        }

        private async Task HandshakeAsync(SimpleAsyncTcpClient client)
        {
            while (IsHandshaking(client))
            {
                bool connected = await SendHandshakeStepAsync(client, "S1F13$ConnectRequest;", "S1F14", ConnectReplyTimeoutMs);
                if (connected && await SendHandshakeStepAsync(client, "S1F1$HI;", "S1F2", OnlineReplyTimeoutMs))
                    return;

                if (!IsHandshaking(client)) return;
                LogSecs($"SECS握手未完成，{HandshakeRetryMs / 1000}秒后重试");
                await Task.Delay(HandshakeRetryMs);
            }
        }

        private bool IsHandshaking(SimpleAsyncTcpClient client)
        {
            lock (_connectionLock)
                return client == tcpClient && connectedFlagSecs && !_handshakeCompleted;
        }

        private async Task<bool> SendHandshakeStepAsync(SimpleAsyncTcpClient client, string request, string replyHeader, int timeoutMs)
        {
            var reply = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            try
            {
                lock (_connectionLock)
                {
                    if (client != tcpClient || !connectedFlagSecs || _handshakeCompleted) return false;

                    _expectedHandshakeReply = replyHeader;
                    _handshakeReply = reply;
                    client.Send(Encoding.UTF8.GetBytes(request));
                    if (replyHeader == "S1F2")
                        _onlineConfirmationRequested = true;
                }

                LogSecs($"SECS --> {request}");
                return await reply.Task.WaitAsync(TimeSpan.FromMilliseconds(timeoutMs));
            }
            catch (TimeoutException)
            {
                LogSecsError($"等待握手回复 {replyHeader} 超时（{timeoutMs}ms）");
                return false;
            }
            catch (Exception ex)
            {
                LogSecsError($"发送握手请求失败 {request}", ex);
                return false;
            }
            finally
            {
                lock (_connectionLock)
                {
                    if (ReferenceEquals(_handshakeReply, reply))
                    {
                        _handshakeReply = null;
                        _expectedHandshakeReply = null;
                    }
                }
            }
        }

        private void HandleDatagram(SimpleAsyncTcpClient client, byte[] datagram)
        {
            try
            {
                string message = Encoding.UTF8.GetString(datagram);
                string[] parts = message.Trim().TrimEnd(';').Split('$');
                int headerIndex = IPAddress.TryParse(parts[0], out _) && parts.Length > 1 ? 1 : 0;
                string header = parts[headerIndex].Trim().ToUpperInvariant();

                if (header == "S1F3")
                    ReplyS1F4(client);

                LogSecs($"SECS <== {message}");

                bool online = false;
                lock (_connectionLock)
                {
                    if (client != tcpClient || !connectedFlagSecs) return;

                    string status = parts.Length > headerIndex + 1
                        ? parts[headerIndex + 1].Trim().ToUpperInvariant()
                        : "";
                    switch (header)
                    {
                        case "S1F14":
                            if (_expectedHandshakeReply == "S1F14")
                                _handshakeReply?.TrySetResult(status == "OK");
                            else if (status == "NG")
                                _handshakeReply?.TrySetResult(false);
                            break;
                        case "S1F2":
                            if (_onlineConfirmationRequested && (status is "ONLINE" or "OK"))
                            {
                                online = !_handshakeCompleted;
                                _handshakeCompleted = true;
                                if (_expectedHandshakeReply == "S1F2")
                                    _handshakeReply?.TrySetResult(true);
                            }
                            else if (_expectedHandshakeReply == "S1F2")
                            {
                                _handshakeReply?.TrySetResult(false);
                            }
                            break;
                        case "S1F3":
                        case "S2F41":
                            break;
                        default:
                            _pendingReply?.TrySetResult(message);
                            break;
                    }
                }

                if (online)
                    LogSecs("SECS握手完成，EAP已确认在线");
                if (header == "S2F41")
                    ParseAndRaiseS2F41(message, parts, headerIndex);
            }
            catch (Exception ex)
            {
                LogSecsError("解析接收消息失败", ex);
            }
        }

        /// <summary>
        /// 向SECS发送消息并等待回复
        /// </summary>
        /// <param name="msg">消息内容</param>
        /// <returns>回复内容</returns>
        public string? SendWithReply(string msg)
        {
            var reply = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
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
                int timeoutMs;
                lock (_connectionLock)
                {
                    var client = tcpClient;
                    if (!connectedFlagSecs || !_handshakeCompleted || client == null || _pendingReply != null)
                        return null;

                    _pendingReply = reply;
                    timeoutMs = client.T3;
                    client.Send(Encoding.UTF8.GetBytes(msg));
                }

                LogSecs($"SECS --> {msg}");
                if (!reply.Task.Wait(timeoutMs))
                {
                    LogSecsError($"等待SECS业务回复超时 {msg}");
                    return null;
                }

                string? response = reply.Task.Result;
                LogSecs($"SECS <-- {response ?? "未接收到返回值"}");
                return response;
            }
            catch (Exception ex)
            {
                LogSecsError($"发送SECS信息失败 {msg}", ex);
                return null;
            }
            finally
            {
                lock (_connectionLock)
                {
                    if (ReferenceEquals(_pendingReply, reply))
                        _pendingReply = null;
                }
            }
        }

        public string SendWithoutReply(string msg)
        {
            return SendWithoutReplyCore(msg, requireHandshake: true);
        }

        private string SendWithoutReplyCore(string msg, bool requireHandshake)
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

                lock (_connectionLock)
                {
                    if (!connectedFlagSecs || tcpClient == null || (requireHandshake && !_handshakeCompleted))
                        return "not send";

                    tcpClient.Send(Encoding.UTF8.GetBytes(msg));
                }

                LogSecs($"SECS --> {msg}");
                return msg;
            }
            catch (Exception ex)
            {
                LogSecsError($"发送SECS信息失败: Message => {msg}", ex);
                return "Send Error";
            }
        }

        private void ParseAndRaiseS2F41(string message, string[] parts, int headerIndex)
        {
            try
            {
                // 报文格式：S2F41$設備代碼$參數代碼$參數值;
                string deviceCode = parts.Length > headerIndex + 1 ? parts[headerIndex + 1] : "";
                string paramCode = parts.Length > headerIndex + 2 ? parts[headerIndex + 2] : "";
                string paramValue = parts.Length > headerIndex + 3 ? parts[headerIndex + 3] : "";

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

        /// <summary>
        /// 回复设备状态查询：S1F4$狀態代碼
        /// 按三色灯推导：紅=006 Others、綠=003 Run、黃=001 IDLE
        /// </summary>
        private void ReplyS1F4(SimpleAsyncTcpClient client)
        {
            string code = GetEqpStatusCode();
            lock (_connectionLock)
            {
                if (client != tcpClient || !connectedFlagSecs) return;
                client.Send(Encoding.UTF8.GetBytes($"S1F4${code};"));
            }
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
            return SendWithoutReplyCore(sendMsg, requireHandshake: false);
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
        public string? S15F29(string msg)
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
