namespace knj.Models
{
    /// <summary>
    /// 参数设定记录 S15F21 RD0201 点位定义
    /// 注意：PLC 地址不能带前导 0（如 W14，不能写成 W0000014）
    /// </summary>
    public static class ParameterSettingDefs
    {
        public record struct ParamDef(string Name, string Address, double Scale, string Format, bool Is32Bit = false);

        /// <summary>参数5: 板长 W14，保留两位小数</summary>
        public static readonly ParamDef BoardLength = new("板長", "W14", 0.01, "F2");

        /// <summary>参数6: 板宽 W15，保留两位小数</summary>
        public static readonly ParamDef BoardWidth = new("板寬", "W15", 0.01, "F2");

        /// <summary>参数7: 板厚（暂无点位，默认空）</summary>
        public static readonly ParamDef BoardThickness = new("板厚", "", 1.0, "0.###");

        /// <summary>参数8: 超音波功率（暂无点位，默认空）</summary>
        public static readonly ParamDef UltrasonicPower = new("超音波功率", "", 1.0, "0.###");

        /// <summary>参数9: 烘乾溫度（7 个温度设定值 W500~W506，×0.1，上报时用"_"连接）</summary>
        public static readonly ParamDef Temp1 = new("純水洗溫度", "W500", 0.1, "F1");
        public static readonly ParamDef Temp2 = new("純水洗後水洗溫度", "W501", 0.1, "F1");
        public static readonly ParamDef Temp3 = new("超音波水洗溫度", "W502", 0.1, "F1");
        public static readonly ParamDef Temp4 = new("超音波水洗後水洗溫度", "W503", 0.1, "F1");
        public static readonly ParamDef Temp5 = new("熱風烘乾1溫度", "W504", 0.1, "F1");
        public static readonly ParamDef Temp6 = new("熱風烘乾2溫度", "W505", 0.1, "F1");
        public static readonly ParamDef Temp7 = new("熱風烘乾3溫度", "W506", 0.1, "F1");

        public static readonly ParamDef[] Temps = { Temp1, Temp2, Temp3, Temp4, Temp5, Temp6, Temp7 };

        /// <summary>需监控变化的设定参数（有地址的）</summary>
        public static readonly ParamDef[] Monitored = { BoardLength, BoardWidth, Temp1, Temp2, Temp3, Temp4, Temp5, Temp6, Temp7 };
    }
}
