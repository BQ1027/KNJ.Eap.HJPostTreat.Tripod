using CommunityToolkit.Mvvm.ComponentModel;

namespace knj.Models
{
    public partial class AlarmItem : ObservableObject
    {
        /// <summary>报警代码(位元件地址，如 B2001/M1201/Y243)</summary>
        public string Code { get; init; } = "";
        /// <summary>PLC地址(显示用)</summary>
        public string Address { get; init; } = "";
        /// <summary>读取分组索引</summary>
        public int Group { get; init; }
        /// <summary>分组内位偏移</summary>
        public int Offset { get; init; }
        /// <summary>报警描述</summary>
        public string Description { get; init; } = "";

        [ObservableProperty]
        private bool _isActive;

        /// <summary>当前报警列表行号（UI 显示用）</summary>
        [ObservableProperty]
        private int _rowNumber;
    }
}
