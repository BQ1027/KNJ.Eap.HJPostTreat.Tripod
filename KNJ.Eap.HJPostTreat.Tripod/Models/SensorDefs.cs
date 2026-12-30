namespace knj.Models
{
    public static class SensorDefs
    {
        public record struct Entry(string Address, string Name);

        // X 地址为十六进制，不能带前导零（如 XA、X30）
        public static readonly Entry[] All =
        {
            new("XA", "放板機完板"),
            new("XB", "收板機準備"),
            new("X30", "入料"),
            new("X31", "入料計數"),
            new("X32", "出料"),
            new("X33", "出料計數"),
        };

        public static List<SensorItem> CreateItems()
        {
            var list = new List<SensorItem>();
            foreach (var e in All)
            {
                list.Add(new SensorItem
                {
                    Address = e.Address,
                    Name = e.Name,
                });
            }
            return list;
        }
    }
}
