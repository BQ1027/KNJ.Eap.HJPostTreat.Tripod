using CommunityToolkit.Mvvm.ComponentModel;

namespace knj.Models
{
    public partial class LiquidLevelItem : ObservableObject
    {
        public string Address { get; init; } = "";
        public string TankName { get; init; } = "";
        public string LevelType { get; init; } = "";

        [ObservableProperty]
        private bool _isActive;
    }
}
