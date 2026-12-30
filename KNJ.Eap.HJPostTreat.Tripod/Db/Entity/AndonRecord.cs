using SqlSugar;

namespace knj.Db.Entity
{
    [SugarTable("TB_AndonRecord")]
    public class AndonRecord
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }
        public string AndonMode { get; set; }        // 安灯模式
        public DateTime ReportTime { get; set; }      // 报告时间
        public string EmployeeId { get; set; }       // 工号
        public string Event { get; set; }           // 事件：1：开始 0：结束
    }
}
