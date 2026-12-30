using KNJ.Eap.HJPostTreat.Tripod.ViewModels.UserControls;
using System.Windows.Controls;

namespace KNJ.Eap.HJPostTreat.Tripod.Views.Pages.HomeSubPages
{
    /// <summary>
    /// RealTimeMonitorPage.xaml 的交互逻辑
    /// </summary>
    public partial class RealTimeMonitorPage : UserControl
    {
        private readonly RealTimeMonitorPageViewModel _viewModel;

        public RealTimeMonitorPage()
        {
            InitializeComponent();
            _viewModel = new RealTimeMonitorPageViewModel();
            DataContext = _viewModel;
            Loaded += (s, e) => _viewModel.Start();
            Unloaded += (s, e) => _viewModel.Stop();
        }
    }
}
