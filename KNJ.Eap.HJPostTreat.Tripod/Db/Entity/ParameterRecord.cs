using System;
using SqlSugar;

namespace knj.Db.Entity
{
    /// <summary>
    /// 参数设定记录（S15F21 / RD0201）
    /// 字段对齐 S15F21 报文：時間/料號/層別/批號/板長/板寬/板厚/超音波功率/烘乾溫度
    /// </summary>
    [SugarTable("TB_ParameterRecord")]
    public class ParameterRecord
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>记录类型代码</summary>
        public string EventId { get; set; } = "RD0201";

        /// <summary>参数1: 时间</summary>
        public DateTime ReportTime { get; set; }

        /// <summary>参数2: 料号</summary>
        public string MatNo { get; set; } = string.Empty;

        /// <summary>参数3: 层别</summary>
        public string Layer { get; set; } = string.Empty;

        /// <summary>参数4: 批号</summary>
        public string LotNo { get; set; } = string.Empty;

        /// <summary>参数5: 板长</summary>
        public string BoardLength { get; set; } = string.Empty;

        /// <summary>参数6: 板宽</summary>
        public string BoardWidth { get; set; } = string.Empty;

        /// <summary>参数7: 板厚</summary>
        public string BoardThickness { get; set; } = string.Empty;

        /// <summary>参数8: 超音波功率</summary>
        public string UltrasonicPower { get; set; } = string.Empty;

        /// <summary>参数9: 烘干温度</summary>
        public string DryingTemperature { get; set; } = string.Empty;

        /// <summary>显示序号（非数据库字段）</summary>
        [SugarColumn(IsIgnore = true)]
        public int RowNumber { get; set; }
    }
}
