using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using knj.Db.Entity;
using knj.util;
using KNJ.Eap.HJPostTreat.Tripod.Db;

namespace knj.Db.Dao
{
    public class ParameterRecordDao
    {
        private DbContext db = new DbContext();

        /// <summary>
        /// 保存参数设定记录
        /// </summary>
        public void Save(ParameterRecord record)
        {
            try
            {
                db.ParameterRecordDb.Insert(record);
            }
            catch (Exception ex)
            {
                LogUtil.Error("保存参数设定记录失败", ex);
            }
        }

        /// <summary>
        /// 查询参数设定记录
        /// </summary>
        public List<ParameterRecord> Search(DateTime? startDate, DateTime? endDate, string lotNo, string matNo, int count = 500)
        {
            try
            {
                var query = db.Db.Queryable<ParameterRecord>();

                if (startDate.HasValue)
                    query = query.Where(it => it.ReportTime >= startDate.Value);
                if (endDate.HasValue)
                    query = query.Where(it => it.ReportTime < endDate.Value.AddDays(1));
                if (!string.IsNullOrWhiteSpace(lotNo))
                    query = query.Where(it => it.LotNo.Contains(lotNo));
                if (!string.IsNullOrWhiteSpace(matNo))
                    query = query.Where(it => it.MatNo.Contains(matNo));

                return query.OrderByDescending(it => it.ReportTime)
                    .Take(count)
                    .ToList();
            }
            catch (Exception ex)
            {
                LogUtil.Error("查询参数设定记录失败", ex);
                return new List<ParameterRecord>();
            }
        }
    }
}

