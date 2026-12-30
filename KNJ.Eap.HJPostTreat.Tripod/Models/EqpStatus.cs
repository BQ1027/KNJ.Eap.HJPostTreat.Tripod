using CommunityToolkit.Mvvm.ComponentModel;

namespace knj.Models
{
    public partial class EqpStatus : ObservableObject
    {
        [ObservableProperty] private bool _lampGreen;
        [ObservableProperty] private bool _lampYellow;
        [ObservableProperty] private bool _lampRed;

        public List<LiquidLevelItem> LiquidLevels { get; } =
            LiquidLevelDefs.CreateItems();

        public List<SensorItem> Sensors { get; } =
            SensorDefs.CreateItems();

        public List<AlarmItem> Alarms { get; } =
            AlarmDefs.CreateItems();
    }
}
