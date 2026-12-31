using knj.Base.Sys;
using knj.Communication;
using knj.Db.Dao;
using knj.Db.Entity;
using knj.util;
using KNJ.Eap.HJPostTreat.Tripod.Db;
using KNJ.Eap.HJPostTreat.Tripod.Views.Dialogs;

namespace knj.Services
{
    public class InitAppService
    {
        public event Action<int, string, string> ProgressChanged;

        /// <summary>SECS 通讯日志清理服务实例</summary>
        private static SecsLogCleanupService _secsLogCleanup;

        public async Task InitializeAsync()
        {
            try
            {
                OnProgressChanged(10, "初始化日志系统...", "正在配置日志");
                await Task.Delay(300);

                OnProgressChanged(30, "加载应用程序配置...", "正在读取配置文件");
                await Task.Run(() => LoadINI());

                OnProgressChanged(50, "初始化数据库连接...", "正在连接到数据库");
                await Task.Run(() => InitDatabase());
                await Task.Delay(300);

                OnProgressChanged(70, "连接PLC...", "正在建立MC连接");
                PlcService.InitPlc();
                await Task.Delay(300);

                OnProgressChanged(80, "连接健鼎EAP系统...", "正在建立SECS连接");
                await Task.Run(() => InitSecs());

                OnProgressChanged(90, "初始化应用服务...", "正在启动后台服务");
                await Task.Delay(300);

                OnProgressChanged(100, "初始化完成", "正在启动主界面");
                await Task.Delay(200);

                LogUtil.Info("应用初始化完成");
            }
            catch (Exception ex)
            {
                LogUtil.Error("应用初始化失败", ex);
                throw;
            }
        }

        private void LoadINI()
        {
            string iniPath = AppDomain.CurrentDomain.BaseDirectory + "Config/SYS.INI";
            Global.iniConfig = new IniConfigUtil(iniPath);

            SysConfig.CsvPath = Global.iniConfig.ReadString("FilePath", "CsvPath", "D:\\QCS\\");
            SysConfig.SECSEnable = Global.iniConfig.ReadString("IF-SECS", "SECSEnable", "1");
            SysConfig.SECS_IP = Global.iniConfig.ReadString("IF-SECS", "SECS_IP", "127.0.0.1");
            SysConfig.SECS_PORT = Global.iniConfig.ReadString("IF-SECS", "SECS_PORT", "5000");
            SysConfig.Equipment_Group = Global.iniConfig.ReadString("CommonSet", "Equipment_Group", "ILDES");
            SysConfig.TrackInInterval = Global.iniConfig.ReadString("ControlSet", "TrackInInterval", "500");
            SysConfig.AlarmReportEnable = Global.iniConfig.ReadString("ControlSet", "AlarmReportEnable", "1");
            SysConfig.PressureReportInterval = Global.iniConfig.ReadString("ControlSet", "PressureReportInterval", "60");
            SysConfig.SecsLogKeepDays = Global.iniConfig.ReadString("ControlSet", "SecsLogKeepDays", "30");
            SysConfig.PARAM_QUERY_CODE = Global.iniConfig.ReadString("ControlSet", "PARAM_QUERY_CODE", "Six2Auaft");
            SysConfig.PLC_IP = Global.iniConfig.ReadString("IF-PLC", "PLC_IP", "192.168.1.100");
            SysConfig.PLC_PORT = Global.iniConfig.ReadString("IF-PLC", "PLC_PORT", "6000");

            LogUtil.Info("INI配置加载完成");
        }

        private void InitSecs()
        {
            try
            {
                if (SysConfig.SECSEnable == "1")
                {
                    LogUtil.Info("SECS启动开始");

                    Global.secsClient = new TripodSecsTemplate(
                        SysConfig.SECS_IP,
                        int.Parse(SysConfig.SECS_PORT)
                    );
                    Global.secsClient.S2F41Received += OnS2F41Received;

                    LogUtil.Info("SECS连接已启动（TCP连通后自动握手）");
                }
                else
                {
                    LogUtil.Info("SECS功能未启用");
                }
            }
            catch (Exception ex)
            {
                LogUtil.Error("SECS初始化失败", ex);
            }
        }

        private void InitDatabase()
        {
            try
            {
                var dbContext = new DbContext();
                dbContext.Db.CodeFirst.InitTables(
                    typeof(AndonRecord),
                    typeof(AlarmRecord),
                    typeof(ProductionRecord),
                    typeof(ParameterRecord),
                    typeof(SecsMessageRecord)
                );

                // 每天 00:05 定时清理超过保留天数的 SECS 通讯日志，防止表无限增长导致查询变慢
                _secsLogCleanup = new SecsLogCleanupService();
                LogUtil.Info("数据库表初始化成功");
            }
            catch (Exception ex)
            {
                LogUtil.Error("数据库初始化失败", ex);
                throw;
            }
        }

        protected virtual void OnProgressChanged(int progress, string status, string detail)
        {
            ProgressChanged?.Invoke(progress, status, detail);
        }

        private async void OnS2F41Received(object? sender, S2F41ReceivedEventArgs e)
        {
            try
            {
                await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    var result = MessageConfirmDialog.Show(
                        e.DeviceCode, e.ParamCode, e.ParamValue);

                    if (result != null)
                    {
                        Global.secsClient.S2F42(result.DeviceCode, result.ParamCode, result.EmployeeId, result.FeedbackResult);
                        string action = result.FeedbackResult == 1 ? "同意" : "拒绝";
                        LogUtil.Info($"消息反馈已发送: {action}, 员工={result.EmployeeId}");
                    }
                });
            }
            catch (Exception ex)
            {
                LogUtil.Error("处理S2F41消息失败", ex);
            }
        }
    }
}
