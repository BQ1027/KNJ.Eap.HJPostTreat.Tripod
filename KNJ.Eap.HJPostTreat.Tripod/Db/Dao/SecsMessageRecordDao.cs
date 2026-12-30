using System;
using System.Collections.Generic;
using knj.Db.Entity;
using knj.util;
using KNJ.Eap.HJPostTreat.Tripod.Db;

namespace knj.Db.Dao
{
    public class SecsMessageRecordDao
    {
        private DbContext db = new DbContext();

        /// <summary>
        /// 保存Secs消息记录
        /// </summary>
        public void Save(SecsMessageRecord record)
        {
            try
            {
                db.SecsMessageRecordDb.Insert(record);
            }
            catch (Exception ex)
            {
                LogUtil.Error("保存Secs消息记录失败", ex);
            }
        }

        /// <summary>
        /// 查询 Secs 消息记录（支持按日期范围、消息类型过滤）
        /// 按自增主键 Id 倒序（Id 带索引且与 Time 同向递增，避免 Time 无索引全表排序）
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="messageType">消息类型（S几F几，如 S15F31 / S5F01，模糊匹配报文内容）</param>
        public List<SecsMessageRecord> Search(DateTime? startDate, DateTime? endDate, string messageType, int count = 200)
        {
            try
            {
                var query = db.Db.Queryable<SecsMessageRecord>();

                if (startDate.HasValue)
                    query = query.Where(it => it.Time >= startDate.Value);
                if (endDate.HasValue)
                    query = query.Where(it => it.Time < endDate.Value.AddDays(1));
                if (!string.IsNullOrWhiteSpace(messageType))
                    query = query.Where(it => it.Message.Contains(messageType));

                return query.OrderByDescending(it => it.Id)
                    .Take(count)
                    .ToList();
            }
            catch (Exception ex)
            {
                LogUtil.Error("查询Secs消息记录失败", ex);
                return new List<SecsMessageRecord>();
            }
        }

        /// <summary>
        /// 清理 keepDays 天前的 Secs 消息记录，控制表大小防止无限增长
        /// </summary>
        public void Cleanup(int keepDays = 30)
        {
            try
            {
                var cutoff = DateTime.Now.AddDays(-keepDays);
                db.Db.Deleteable<SecsMessageRecord>()
                    .Where(it => it.Time < cutoff)
                    .ExecuteCommand();
                LogUtil.Info($"SECS 日志已清理：仅保留最近 {keepDays} 天");
            }
            catch (Exception ex)
            {
                LogUtil.Error("清理Secs消息记录失败", ex);
            }
        }
    }
}
