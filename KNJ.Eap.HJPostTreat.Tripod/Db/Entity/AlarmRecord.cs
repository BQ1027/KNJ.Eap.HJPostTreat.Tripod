using SqlSugar;

namespace knj.Db.Entity
{
    [SugarTable("TB_AlarmRecord")]
    public class AlarmRecord
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>时间</summary>
        public DateTime ReportTime { get; set; }

        /// <summary>料号</summary>
        public string MatNo { get; set; } = string.Empty;

        /// <summary>批号</summary>
        public string LotNo { get; set; } = string.Empty;

        /// <summary>设备状态</summary>
        public string EqpStatus { get; set; } = string.Empty;

        /// <summary>警报代码</summary>
        public string AlarmCode { get; set; } = string.Empty;

        /// <summary>警报内容</summary>
        public string AlarmDesc { get; set; } = string.Empty;

        /// <summary>警报状态</summary>
        public string AlarmSwitch { get; set; } = string.Empty;

        /// <summary>图表显示序号</summary>
        [SugarColumn(IsIgnore = true)]
        public int RowNumber { get; set; }
    }
}

