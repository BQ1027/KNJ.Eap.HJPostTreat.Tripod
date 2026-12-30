using CommunityToolkit.Mvvm.ComponentModel;
using knj.Models;
using knj.Services;
using System.Windows;

namespace KNJ.Eap.HJPostTreat.Tripod.ViewModels.UserControls
{
    public partial class ProcessValueItem : ObservableObject
    {
        public string Group { get; init; } = "";
        public string Name { get; init; } = "";
        public string Address { get; init; } = "";

        [ObservableProperty]
        private string _value = "";
    }

    public partial class RealTimeMonitorPageViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _speed = string.Empty;           // 速度 D4100

        private readonly List<ProcessValueItem> _sprayItems = new();
        private readonly List<ProcessValueItem> _tempItems = new();

        public IReadOnlyList<ProcessValueItem> RinseAfterItems { get; }
        public IReadOnlyList<ProcessValueItem> UltrasonicItems { get; }
        public IReadOnlyList<ProcessValueItem> UltrasonicAfterItems { get; }
        public IReadOnlyList<ProcessValueItem> ColdDryItems { get; }
        public IReadOnlyList<ProcessValueItem> HotFanItems { get; }
        public IReadOnlyList<ProcessValueItem> TemperatureItems { get; }

        private readonly object _lock = new();
        private System.Threading.Timer? _timer;

        public RealTimeMonitorPageViewModel()
        {
            foreach (var p in ProductionDefs.SprayPressurePoints)
                _sprayItems.Add(new ProcessValueItem { Group = p.Group, Name = p.Name, Address = p.Address });

            RinseAfterItems = _sprayItems.Where(x => x.Group == "純水洗後水洗").ToList();
            UltrasonicItems = _sprayItems.Where(x => x.Group == "超音波水洗").ToList();
            UltrasonicAfterItems = _sprayItems.Where(x => x.Group == "超音波水洗後水洗").ToList();
            ColdDryItems = _sprayItems.Where(x => x.Group == "冷風吹乾").ToList();
            HotFanItems = _sprayItems.Where(x => x.Group == "熱風車").ToList();

            foreach (var p in ProductionDefs.TemperaturePoints)
                _tempItems.Add(new ProcessValueItem { Group = p.Group, Name = p.Name, Address = p.Address });
            TemperatureItems = _tempItems;
        }

        public void Start()
        {
            _timer ??= new System.Threading.Timer(OnTick, null, 0, 1000);
        }

        public void Stop()
        {
            _timer?.Dispose();
            _timer = null;
        }

        private void OnTick(object? state)
        {
            if (!Monitor.TryEnter(_lock)) return;
            try
            {
                ReadValues();
            }
            catch { }
            finally
            {
                Monitor.Exit(_lock);
            }
        }

        private void ReadValues()
        {
            string speed = ProductionReportService.ReadValue(ProductionDefs.Speed);
            string[] pressureValues = ProductionReportService.ReadValues(ProductionDefs.SprayPressure);
            string[] tempValues = ProductionReportService.ReadValues(ProductionDefs.Temperature);

            Application.Current?.Dispatcher.InvokeAsync(() =>
            {
                Speed = speed;
                for (int i = 0; i < _sprayItems.Count && i < pressureValues.Length; i++)
                    _sprayItems[i].Value = pressureValues[i];
                for (int i = 0; i < _tempItems.Count && i < tempValues.Length; i++)
                    _tempItems[i].Value = tempValues[i];
            });
        }
    }
}
