using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using knj.Db.Entity;
using knj.util;
using KNJ.Eap.HJPostTreat.Tripod.Db;

namespace knj.Db.Dao
{
    public class ProductionRecordDao
    {
        private DbContext db = new DbContext();

        /// <summary>
        /// 保存生产履历
        /// </summary>
        public void Save(ProductionRecord record)
        {
            try
            {
                db.ProductionRecordDb.Insert(record);
            }
            catch (Exception ex)
            {
                LogUtil.Error("保存生产履历失败", ex);
            }
        }

        public List<ProductionRecord> Search(DateTime? startDate, DateTime? endDate, string lotNo, string matNo, int count = 500)
        {
            try
            {
                var query = db.Db.Queryable<ProductionRecord>();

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
                LogUtil.Error("查询生产履历失败", ex);
                return new List<ProductionRecord>();
            }
        }

    }
}
