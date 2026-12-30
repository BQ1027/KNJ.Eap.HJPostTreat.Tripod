using CommunityToolkit.Mvvm.ComponentModel;

namespace knj.Models
{
    public partial class SensorItem : ObservableObject
    {
        public string Address { get; init; } = "";
        public string Name { get; init; } = "";

        [ObservableProperty]
        private bool _isActive;
    }
}
