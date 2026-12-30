using knj.Base.Sys;
using knj.Communication;
using knj.util;

namespace knj.Services
{
    public class PlcService
    {
        private static LampReportService? _lampReport;
        private static SensorReportService? _sensorReport;
        private static LiquidLevelReportService? _liquidLevelReport;
        private static AlarmReportService? _alarmReport;
        private static ProductionReportService? _productionReport;
        private static SettingReportService? _settingReport;
        private static SlotAddParamReportService? _slotAddParamReport;

        public static void InitPlc()
        {
            string ip = SysConfig.PLC_IP;
            int port = int.TryParse(SysConfig.PLC_PORT, out var p) ? p : 6000;

            Global.mcPlc = new McPlc(ip, port);
            LogUtil.Info($"MC PLC 初始化完成 {ip}:{port}");

            _lampReport = new LampReportService(Global.mcPlc.Status);
            _sensorReport = new SensorReportService(Global.mcPlc.Status);
            _liquidLevelReport = new LiquidLevelReportService(Global.mcPlc.Status);
            _alarmReport = new AlarmReportService(Global.mcPlc.Status);
            _productionReport = new ProductionReportService(Global.mcPlc.Status);
            _settingReport = new SettingReportService();
            _slotAddParamReport = new SlotAddParamReportService();
            LogUtil.Info("三色灯 / 传感器 / 液位 / 报警 / 生产履历 / 参数设定 / 自动添加数据上报服务已启动");
        }

        public static void StopAll()
        {
            Global.mcPlc?.Dispose();
            LogUtil.Info("MC PLC 已停止");
        }
    }
}
