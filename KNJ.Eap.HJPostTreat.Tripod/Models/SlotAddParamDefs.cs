namespace knj.Models
{
    /// <summary>
    /// 自动添加数据 S15F38 点位定义
    /// 注意：PLC 地址不能带前导 0（如 D710，不能写成 D00000710）
    /// </summary>
    public static class SlotAddParamDefs
    {
        public record struct ParamDef(string SlotName, string ParamName, string SetAddress, string ActualAddress, double Scale, string Format, bool Is32Bit = false);

        public static readonly ParamDef[] All =
        {
            new("H2SO4保養槽", "DI Water補充超時", "D710", "D711", 1.0, "0.###"),
            new("H2SO4保養槽", "H2SO4杯數", "D712", "D713", 1.0, "0.###"),
            new("H2SO4保養槽", "攪拌時間", "D716", "D717", 1.0, "0.###"),
            new("NaOH保養槽", "DI Water補充超時", "D720", "D721", 1.0, "0.###"),
            new("NaOH保養槽", "NaOH杯數", "D722", "D723", 1.0, "0.###"),
            new("NaOH保養槽", "攪拌時間", "D726", "D727", 1.0, "0.###"),
        };
    }
}
