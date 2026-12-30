using knj.Base.Sys;
using knj.Db.Dao;
using System;
using System.Threading;

namespace knj.Services
{
    /// <summary>
    /// SECS 通讯日志清理服务 — 每天 00:05 删除超过保留天数的记录
    /// </summary>
    public class SecsLogCleanupService : IDisposable
    {
        /// <summary>定时清理时间：每天 00:05</summary>
        private const int CLEANUP_MINUTE = 5;

        private const int DAILY_INTERVAL_MS = 24 * 3600 * 1000;

        private readonly SecsMessageRecordDao _dao = new();
        private readonly Timer _dailyTimer;

        public SecsLogCleanupService()
        {
            DateTime now = DateTime.Now;
            var dueTime = (NextRunTime(now) - now).TotalMilliseconds;
            _dailyTimer = new Timer(_ => RunCleanup(), null, (long)dueTime, DAILY_INTERVAL_MS);
        }

        /// <summary>保留天数每次执行时读取配置，设置页修改后下次清理即生效；无效值按30天</summary>
        private void RunCleanup()
        {
            int keepDays = int.TryParse(SysConfig.SecsLogKeepDays, out var days) && days > 0 ? days : 30;
            _dao.Cleanup(keepDays);
        }

        /// <summary>下一次执行时间：当天 00:05，已过则顺延到次日</summary>
        internal static DateTime NextRunTime(DateTime now)
        {
            DateTime next = now.Date.AddMinutes(CLEANUP_MINUTE);
            return next > now ? next : next.AddDays(1);
        }

        public void Dispose()
        {
            _dailyTimer?.Dispose();
        }
    }
}
