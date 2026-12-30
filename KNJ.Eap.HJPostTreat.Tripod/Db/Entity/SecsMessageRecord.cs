using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

namespace knj.Db.Entity
{
    [SugarTable("TB_SecsMessageRecord")]
    public class SecsMessageRecord
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>记录时间</summary>
        public DateTime Time { get; set; }

        /// <summary>消息内容（如 SECS --> S15F29$...）</summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>显示序号（非数据库字段）</summary>
        [SugarColumn(IsIgnore = true)]
        public int RowNumber { get; set; }
    }
}

