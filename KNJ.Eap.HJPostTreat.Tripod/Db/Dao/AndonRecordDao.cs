using knj.Db.Entity;
using SqlSugar;
using KNJ.Eap.HJPostTreat.Tripod.Db;
using knj.util;

namespace knj.Db.Dao
{
    public class AndonRecordDao
    {
        private DbContext db = new DbContext();

        /// <summary>
        /// 保存安灯记录
        /// </summary>
        public void SaveAndonRecord(string andonMode,string employeeId, string eventType)
        {
            try
            {
                AndonRecord record = new AndonRecord
                {
                    AndonMode = andonMode,
                    ReportTime = DateTime.Now,
                    EmployeeId = employeeId,
                    Event = eventType  // 1=开始, 0=结束
                };

                db.AndonRecordDb.Insert(record);
            }
            catch (Exception ex)
            {
                LogUtil.Error("SaveAndonRecord", ex);
            }
        }

        public string CheckActiveAnDon()
        {
            try
            {
                //获取最近的20条记录
                var recentRecords = db.Db.Queryable<AndonRecord>()
                .OrderBy(it => it.ReportTime,OrderByType.Desc)
                .Take(20)
                .ToList();

                if (recentRecords.Count == 0)
                    return "inactive";

                //从旧到新排序
                recentRecords.Reverse();
                Dictionary<string,AndonRecord> anDonRecords = new Dictionary<string,AndonRecord>();

                foreach (var record in recentRecords)
                {
                    if (record.Event == "開始")
                    {
                        // 检查是否有其他模式还在开启状态（异常情况）
                        foreach (var openRecord in anDonRecords.Values)
                        {
                            // 自动关闭之前未关闭的模式
                            SaveAndonRecord(openRecord.AndonMode, "SYSTEM", "結束");
                            LogUtil.Info($"自动关闭异常安灯模式: {openRecord.AndonMode}");
                        }
                        // 清空字典，因为之前的都已经自动关闭了
                        anDonRecords.Clear();

                        // 添加当前开启的模式
                        anDonRecords[record.AndonMode] = record;
                    }
                    else if (record.Event == "結束")
                    {
                        if (anDonRecords.ContainsKey(record.AndonMode))
                            anDonRecords.Remove(record.AndonMode);
                    }
                }

                string activeAnDon = null;
                foreach (var kvp in anDonRecords)
                {
                    activeAnDon = kvp.Key;
                    break;
                }
                if (activeAnDon == null)
                    return "inactive";

                return activeAnDon;

            }
            catch (Exception ex)
            {
                LogUtil.Error("CheckActiveAnDon", ex);
                return "inactive";
            }
        }

        /// <summary>
        /// 获取指定安灯模式开始时的员工号
        /// </summary>
        public string GetStartEmployeeId(string andonMode)
        {
            try
            {
                var record = db.Db.Queryable<AndonRecord>()
                    .Where(it => it.AndonMode == andonMode && it.Event == "開始")
                    .OrderByDescending(it => it.ReportTime)
                    .First();
                return record?.EmployeeId ?? "";
            }
            catch (Exception ex)
            {
                LogUtil.Error("GetStartEmployeeId", ex);
                return "";
            }
        }

        /// <summary>
        /// 获取最近的 N 条记录
        /// </summary>
        public List<AndonRecord> GetRecentRecords(int count)
        {
            try
            {
                return db.Db.Queryable<AndonRecord>()
                    .OrderByDescending(it => it.ReportTime)  // 按时间倒序
                    .Take(count)                              // 取前 N 条
                    .ToList();
            }
            catch (Exception ex)
            {
                LogUtil.Error("GetRecentRecords", ex);
                return new List<AndonRecord>();
            }
        }
    }
}
