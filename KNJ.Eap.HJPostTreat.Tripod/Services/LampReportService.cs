using knj;
using knj.Models;
using knj.util;
using System.Net;
using System.Net.Sockets;

namespace knj.Services
{
    /// <summary>
    /// 三色灯上报服务 — 监听 EqpStatus 灯号变化，组装 S2F14 报文上报 MES
    /// </summary>
    public class LampReportService
    {
        private readonly string _eqpId;
        private string _lastLampCode = "";

        public LampReportService(EqpStatus status, string eqpId = "MC")
        {
            _eqpId = eqpId;
            status.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName is nameof(EqpStatus.LampRed)
                    or nameof(EqpStatus.LampGreen)
                    or nameof(EqpStatus.LampYellow))
                    ReportLamp(status);
            };
        }

        private void ReportLamp(EqpStatus status)
        {
            try
            {
                string red = status.LampRed ? "1" : "0";
                string green = status.LampGreen ? "1" : "0";
                string yellow = status.LampYellow ? "1" : "0";
                string lampCode = $"{red}{green}{yellow}00";

                if (lampCode == _lastLampCode) return;
                _lastLampCode = lampCode;

                if (Global.secsClient == null || !Global.secsClient.connectedFlagSecs) return;

                string dateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                string ip = GetLocalIP();
                string msg = $"${dateTime}${ip}$Lamp${lampCode};";
                Global.secsClient.S2F14(msg);

                LogUtil.Info($"[{_eqpId}] 灯号上报: {lampCode}");
            }
            catch (Exception ex)
            {
                LogUtil.Error($"[{_eqpId}] 灯号上报失败", ex);
            }
        }

        private static string GetLocalIP()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                        return ip.ToString();
                }
            }
            catch { }
            return "127.0.0.1";
        }
    }
}
