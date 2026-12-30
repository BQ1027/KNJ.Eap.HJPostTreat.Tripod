using knj.Db.Entity;
using knj.util;
using KNJ.Eap.HJPostTreat.Tripod.Db;

namespace knj.Db.Dao
{
    public class AlarmRecordDao
    {
        private DbContext db = new DbContext();

        public void SaveAlarm(string alarmCode, string alarmDesc, string alarmSwitch,
            string lotNo = "", string materialNo = "", string eqpStatus = "")
        {
            try
            {
                var record = new AlarmRecord
                {
                    ReportTime = DateTime.Now,
                    MatNo = materialNo,
                    LotNo = lotNo,
                    EqpStatus = eqpStatus,
                    AlarmCode = alarmCode,
                    AlarmDesc = alarmDesc,
                    AlarmSwitch = alarmSwitch
                };
                db.AlarmRecordDb.Insert(record);
            }
            catch (Exception ex)
            {
                LogUtil.Error("SaveAlarm", ex);
            }
        }

        public List<AlarmRecord> GetRecentRecords(int count)
        {
            try
            {
                return db.Db.Queryable<AlarmRecord>()
                    .OrderByDescending(it => it.ReportTime)
                    .Take(count)
                    .ToList();
            }
            catch (Exception ex)
            {
                LogUtil.Error("GetRecentAlarms", ex);
                return new List<AlarmRecord>();
            }
        }
    }
}
