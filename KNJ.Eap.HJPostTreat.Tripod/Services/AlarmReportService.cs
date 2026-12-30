using knj;
using knj.Base.Sys;
using knj.Db.Dao;
using knj.Models;
using knj.util;

namespace knj.Services
{
    /// <summary>
    /// MC协议报警上报服务 — 监听 AlarmItem.IsActive 变化，
    /// 组装 S5F01 报文上报 MES，同时记录数据库
    /// </summary>
    public class AlarmReportService
    {
        private readonly AlarmRecordDao _alarmDao = new();
        private readonly AndonRecordDao _andonDao = new();
        private readonly EqpStatus _status;

        public AlarmReportService(EqpStatus status)
        {
            _status = status;
            foreach (var alarm in status.Alarms)
            {
                alarm.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(AlarmItem.IsActive))
                        OnAlarmChanged((AlarmItem)s!);
                };
            }
            LogUtil.Info($"报警上报服务已启动: {status.Alarms.Count}个点位");
        }

        private void OnAlarmChanged(AlarmItem alarm)
        {
            try
            {
                string switchText = alarm.IsActive ? "發生" : "結束";
                string reportTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

                // 1. 记录数据库
                _alarmDao.SaveAlarm(alarm.Code, alarm.Description, switchText);

                // 2. SECS上报 S5F01（安灯模式下禁止上报）
                if (Global.secsClient != null && Global.secsClient.connectedFlagSecs
                    && SysConfig.AlarmReportEnable == "1"
                    && _andonDao.CheckActiveAnDon() == "inactive")
                {
                    string eqpStatus = GetEqpStatus();
                    string msg = $"{reportTime}${Global.MatNo}${Global.LotNo}${eqpStatus}${alarm.Code}${alarm.Description}${switchText}";
                    Global.secsClient.S5F01(msg);
                }

                LogUtil.Info($"S5F01 报警上报: [{alarm.Code}] {alarm.Description} {switchText}");
            }
            catch (Exception ex)
            {
                LogUtil.Error($"S5F01 报警上报失败: {alarm.Code} {alarm.Description}", ex);
            }
        }

        /// <summary>
        /// 根据三色灯状态获取设备状态：
        /// 红灯 → ALARM，绿灯 → RUN，黄灯 → IDLE
        /// </summary>
        private string GetEqpStatus()
        {
            if (_status.LampRed) return "ALARM";
            if (_status.LampGreen) return "RUN";
            if (_status.LampYellow) return "IDLE";
            return "IDLE";
        }
    }
}
