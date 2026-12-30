namespace knj.Models
{
    public static class LiquidLevelDefs
    {
        public record struct Entry(string Address, string TankName, string LevelType);

        // X 地址为十六进制，不能带前导零
        public static readonly Entry[] All =
        {
            // 纯水洗
            new("X60", "純水洗", "HH"),
            new("X61", "純水洗", "H"),
            new("X62", "純水洗", "L"),
            new("X63", "純水洗", "LL"),
            new("X64", "純水洗", "W.L"),
            // 纯水洗后水洗
            new("X6A", "純水洗後水洗", "HH"),
            new("X6B", "純水洗後水洗", "H"),
            new("X6C", "純水洗後水洗1", "LL"),
            new("X6D", "純水洗後水洗2", "LL"),
            new("X6E", "純水洗後水洗3", "LL"),
            // 超音波水洗
            new("X76", "超音波水洗", "HH"),
            new("X77", "超音波水洗", "H"),
            new("X78", "超音波水洗", "LL"),
            new("X79", "超音波水洗", "W.L"),
            // 超音波水洗后水洗
            new("X7F", "超音波水洗後水洗", "HH"),
            new("X80", "超音波水洗後水洗", "H"),
            new("X81", "超音波水洗後水洗1", "LL"),
            new("X82", "超音波水洗後水洗2", "LL"),
            new("X83", "超音波水洗後水洗3", "LL"),
            new("X84", "超音波水洗後水洗4", "LL"),
            // H2SO4清洗槽
            new("X90", "H2SO4清洗槽", "HH"),
            new("X91", "H2SO4清洗槽", "H"),
            new("X92", "H2SO4清洗槽", "L"),
            new("X93", "H2SO4清洗槽", "LL"),
            new("X94", "H2SO4清洗槽", "M"),
            new("X95", "H2SO4添加槽", "H"),
            // NaOH清洗槽
            new("X99", "NaOH清洗槽", "HH"),
            new("X9A", "NaOH清洗槽", "H"),
            new("X9B", "NaOH清洗槽", "L"),
            new("X9C", "NaOH清洗槽", "LL"),
            new("X9D", "NaOH清洗槽", "M"),
            new("X9E", "NaOH添加槽", "H"),
        };

        public static List<LiquidLevelItem> CreateItems()
        {
            var list = new List<LiquidLevelItem>();
            foreach (var e in All)
            {
                list.Add(new LiquidLevelItem
                {
                    Address = e.Address,
                    TankName = e.TankName,
                    LevelType = e.LevelType,
                });
            }
            return list;
        }
    }
}
