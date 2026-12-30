using knj;
using knj.Models;
using knj.util;

namespace knj.Services
{
    /// <summary>
    /// 入板/出板传感器上报服务 — 监听所有传感器变化，组装 S6F25 报文上报 MES
    /// </summary>
    public class SensorReportService
    {
        public SensorReportService(EqpStatus status)
        {
            foreach (var sensor in status.Sensors)
            {
                sensor.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(SensorItem.IsActive))
                        ReportSensor(sensor);
                };
            }
            LogUtil.Info($"传感器上报服务已启动: {status.Sensors.Count}个点位");
        }

        private static void ReportSensor(SensorItem sensor)
        {
            try
            {
                if (Global.secsClient == null || !Global.secsClient.connectedFlagSecs) return;

                string state = sensor.IsActive ? "1" : "0";
                string dateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

                string msg = $"$RD0501${dateTime}${sensor.Name}${state};";
                Global.secsClient.S6F25(msg);

                LogUtil.Info($"传感器上报: {sensor.Name} = {state}");
            }
            catch (Exception ex)
            {
                LogUtil.Error($"传感器上报失败: {sensor.Name}", ex);
            }
        }
    }
}
