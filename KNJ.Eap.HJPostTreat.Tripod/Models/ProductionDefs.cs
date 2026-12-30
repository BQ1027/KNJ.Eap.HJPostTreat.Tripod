namespace knj.Models
{
    /// <summary>
    /// 生产履历 S6F11 RD0101 点位定义
    /// 注意：PLC 地址不能带前导 0（如 D123，不能写成 D0123）
    /// </summary>
    public static class ProductionDefs
    {
        public record struct ParamDef(string Name, string[] Addresses, double Scale, string Format, bool Is32Bit = false);

        public record struct PointDef(string Address, string Name, string Group);

        /// <summary>噴壓 42 点明细（顺序与报文一致）</summary>
        public static readonly PointDef[] SprayPressurePoints =
        {
            new("D10228", "純水洗後水洗1顯示值", "純水洗後水洗"),
            new("D10230", "純水洗後水洗2顯示值", "純水洗後水洗"),
            new("D10232", "純水洗後水洗3顯示值", "純水洗後水洗"),
            new("D10234", "純水洗後水洗1過濾罐實際值", "純水洗後水洗"),
            new("D10236", "純水洗後水洗2過濾罐實際值", "純水洗後水洗"),
            new("D10238", "純水洗後水洗3過濾罐實際值", "純水洗後水洗"),
            new("D10240", "純水洗後水洗1上實際值", "純水洗後水洗"),
            new("D10242", "純水洗後水洗1下實際值", "純水洗後水洗"),
            new("D10244", "純水洗後水洗2上實際值", "純水洗後水洗"),
            new("D10246", "純水洗後水洗2下實際值", "純水洗後水洗"),
            new("D10248", "純水洗後水洗3上實際值", "純水洗後水洗"),
            new("D10250", "純水洗後水洗3下實際值", "純水洗後水洗"),
            new("D10252", "超音波水洗過濾罐實際值", "超音波水洗"),
            new("D10254", "超音波水洗後水洗1顯示值", "超音波水洗後水洗"),
            new("D10256", "超音波水洗後水洗2顯示值", "超音波水洗後水洗"),
            new("D10258", "超音波水洗後水洗3顯示值", "超音波水洗後水洗"),
            new("D10260", "超音波水洗後水洗4顯示值", "超音波水洗後水洗"),
            new("D10300", "超音波水洗後水洗1過濾罐實際值", "超音波水洗後水洗"),
            new("D10302", "超音波水洗後水洗2過濾罐實際值", "超音波水洗後水洗"),
            new("D10304", "超音波水洗後水洗3過濾罐實際值", "超音波水洗後水洗"),
            new("D10306", "超音波水洗後水洗4過濾罐實際值", "超音波水洗後水洗"),
            new("D10308", "超音波水洗後水洗1上實際值", "超音波水洗後水洗"),
            new("D10310", "超音波水洗後水洗1下實際值", "超音波水洗後水洗"),
            new("D10312", "超音波水洗後水洗2上實際值", "超音波水洗後水洗"),
            new("D10314", "超音波水洗後水洗2下實際值", "超音波水洗後水洗"),
            new("D10316", "超音波水洗後水洗3上實際值", "超音波水洗後水洗"),
            new("D10318", "超音波水洗後水洗3下實際值", "超音波水洗後水洗"),
            new("D10320", "超音波水洗後水洗4上實際值", "超音波水洗後水洗"),
            new("D10322", "超音波水洗後水洗4下實際值", "超音波水洗後水洗"),
            new("D10324", "冷風吹乾1上1實際值", "冷風吹乾"),
            new("D10326", "冷風吹乾1下1實際值", "冷風吹乾"),
            new("D10328", "冷風吹乾1上2實際值", "冷風吹乾"),
            new("D10330", "冷風吹乾1下2實際值", "冷風吹乾"),
            new("D10332", "冷風吹乾1上3實際值", "冷風吹乾"),
            new("D10334", "冷風吹乾1下3實際值", "冷風吹乾"),
            new("D10336", "冷風吹乾2上1實際值", "冷風吹乾"),
            new("D10338", "冷風吹乾2下1實際值", "冷風吹乾"),
            new("D10340", "冷風吹乾2上2實際值", "冷風吹乾"),
            new("D10342", "冷風吹乾2下2實際值", "冷風吹乾"),
            new("D10344", "熱風車1實際值", "熱風車"),
            new("D10346", "熱風車2實際值", "熱風車"),
            new("D10348", "熱風車3實際值", "熱風車"),
        };
         /// <summary>参数9 溫度 7 点明细（实际值 W550~W556，顺序与报文一致）</summary>
        public static readonly PointDef[] TemperaturePoints =
        {
            new("W550", "純水洗溫度", "溫度"),
            new("W551", "純水洗後水洗溫度", "溫度"),
            new("W552", "超音波水洗溫度", "溫度"),
            new("W553", "超音波水洗後水洗溫度", "溫度"),
            new("W554", "熱風烘乾1溫度", "溫度"),
            new("W555", "熱風烘乾2溫度", "溫度"),
            new("W556", "熱風烘乾3溫度", "溫度"),
        };

        /// <summary>参数7: 生产数量（暂无点位，默认空）</summary>
        public static readonly ParamDef Quantity = new("生產數量", Array.Empty<string>(), 1.0, "0.###");

        /// <summary>参数8: 速度 D4100，保留两位小数</summary>
        public static readonly ParamDef Speed = new("速度", new[] { "D4100" }, 0.01, "F2");

        /// <summary>参数9: 溫度 7 点（实际值 W550~W556），×0.1，保留一位小数，各值用"_"分隔</summary>
        public static readonly ParamDef Temperature = new("溫度", TemperaturePoints.Select(p => p.Address).ToArray(), 0.1, "F1");

        /// <summary>参数10: 噴壓 42 点（D10228~D10260、D10300~D10348，步进2），保留一位小数，各值用"_"分隔</summary>
        public static readonly ParamDef SprayPressure = new("噴壓", SprayPressurePoints.Select(p => p.Address).ToArray(), 0.1, "F1");

        /// <summary>参数11: 溢流量（暂无点位，默认空）</summary>
        public static readonly ParamDef Overflow = new("溢流量", Array.Empty<string>(), 1.0, "0.###");

        /// <summary>参数12: 过滤桶压力（暂无点位，默认空）</summary>
        public static readonly ParamDef FilterTankPressure = new("過濾桶壓力", Array.Empty<string>(), 1.0, "0.###");

        /// <summary>参数13: 磨刷线速（暂无点位，默认空）</summary>
        public static readonly ParamDef BrushSpeed = new("磨刷線速", Array.Empty<string>(), 1.0, "0.###");

        /// <summary>参数14: 磨刷电流（暂无点位，默认空）</summary>
        public static readonly ParamDef BrushCurrent = new("磨刷電流", Array.Empty<string>(), 1.0, "0.###");

   }
}
