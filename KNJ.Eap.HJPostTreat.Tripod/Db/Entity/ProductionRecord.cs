using SqlSugar;

namespace knj.Db.Entity
{
    [SugarTable("TB_ProductionRecord")]
    public class ProductionRecord
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>记录类型代码</summary>
        public string EventId { get; set; } = "RD0101";

        /// <summary>参数1: 时间</summary>
        public DateTime ReportTime { get; set; }

        /// <summary>参数2: 料号</summary>
        public string MatNo { get; set; } = string.Empty;

        /// <summary>参数3: 层别</summary>
        public string Layer { get; set; } = string.Empty;

        /// <summary>参数4: 批号</summary>
        public string LotNo { get; set; } = string.Empty;

        /// <summary>参数5: 人员工号</summary>
        public string EmployeeId { get; set; } = string.Empty;

        /// <summary>参数6: 生产类别</summary>
        public string ProductionType { get; set; } = string.Empty;

        /// <summary>参数7: 生产数量</summary>
        public string Quantity { get; set; } = string.Empty;

        /// <summary>参数8: 速度</summary>
        public string Speed { get; set; } = string.Empty;

        /// <summary>参数9: 温度</summary>
        public string Temperature { get; set; } = string.Empty;

        /// <summary>参数10: 喷压</summary>
        public string SprayPressure { get; set; } = string.Empty;

        /// <summary>参数11: 溢流量</summary>
        public string Overflow { get; set; } = string.Empty;

        /// <summary>参数12: 过滤桶压力</summary>
        public string FilterTankPressure { get; set; } = string.Empty;

        /// <summary>参数13: 磨刷线速</summary>
        public string BrushSpeed { get; set; } = string.Empty;

        /// <summary>参数14: 磨刷电流</summary>
        public string BrushCurrent { get; set; } = string.Empty;

        /// <summary>图表显示序号</summary>
        [SugarColumn(IsIgnore = true)]
        public int RowNumber { get; set; }
    }
}
