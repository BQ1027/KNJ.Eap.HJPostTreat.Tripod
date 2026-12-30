using knj.Models;
using knj.util;

namespace knj.Services
{
    /// <summary>
    /// 液位计上报服务：
    /// 1) 监听所有液位开关状态变化，即时上报 S6F37
    /// 2) 启动10秒后全量上报一次，之后每小时定时全量上报
    /// 报文格式: S6F37$RD0502$时间$槽別名$液位別$1/0;
    /// </summary>
    public class LiquidLevelReportService : IDisposable
    {
        /// <summary>定时全量上报间隔：1小时</summary>
        private const int HOURLY_INTERVAL_MS = 60 * 60 * 1000;

        /// <summary>启动后首次定时上报延迟</summary>
        private const int INITIAL_DELAY_MS = 10_000;

        private readonly EqpStatus _status;
        private readonly Timer _timer;

        public LiquidLevelReportService(EqpStatus status)
        {
            _status = status;

            foreach (var item in status.LiquidLevels)
            {
                item.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(LiquidLevelItem.IsActive))
                        ReportLevel(item);
                };
            }

            _timer = new Timer(OnTimer, null, INITIAL_DELAY_MS, HOURLY_INTERVAL_MS);
            LogUtil.Info($"S6F37 液位计上报服务已启动: {status.LiquidLevels.Count}个点位，每小时定时全量上报");
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }

        /// <summary>定时全量上报所有液位点位</summary>
        private void OnTimer(object? state)
        {
            try
            {
                if (Global.secsClient == null || !Global.secsClient.connectedFlagSecs) return;

                foreach (var item in _status.LiquidLevels)
                    ReportLevel(item);

                LogUtil.Info($"S6F37 液位每小时定时上报完成: {_status.LiquidLevels.Count}个点位");
            }
            catch (Exception ex)
            {
                LogUtil.Error("S6F37 液位每小时定时上报失败", ex);
            }
        }

        private static void ReportLevel(LiquidLevelItem item)
        {
            try
            {
                if (Global.secsClient == null || !Global.secsClient.connectedFlagSecs) return;

                string state = item.IsActive ? "1" : "0";
                string dateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

                string msg = $"$RD0502${dateTime}${item.TankName}${item.LevelType}${state};";
                Global.secsClient.S6F37(msg);

                LogUtil.Info($"S6F37 液位上报: {item.TankName} {item.LevelType} = {state}");
            }
            catch (Exception ex)
            {
                LogUtil.Error($"S6F37 液位上报失败: {item.TankName} {item.LevelType}", ex);
            }
        }
    }
}
