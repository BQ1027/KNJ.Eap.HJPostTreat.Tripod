using KNJ.Eap.HJPostTreat.Tripod.ViewModels.UserControls;
using System.Windows;
using System.Windows.Controls;

namespace KNJ.Eap.HJPostTreat.Tripod.Views.Pages
{
    /// <summary>
    /// Interaction logic for SettingsPage.xaml
    /// </summary>
    public partial class SettingsPage : UserControl
    {
        private readonly SettingsPageViewModel _viewModel;
        public SettingsPage()
        {
            InitializeComponent();
            _viewModel = new SettingsPageViewModel();
            DataContext = _viewModel;
            // 页面加载后,根据 ViewModel 的值设置 RadioButton 的选中状态
            Loaded += SettingsPage_Loaded;
        }

        private void SettingsPage_Loaded(object sender, RoutedEventArgs e)
        {
            // 根据配置值设置初始选中状态
            if (_viewModel.SecsEnable == "0")
            {
                rbSecsDisable.IsChecked = true;
            }
            else
            {
                rbSecsEnable.IsChecked = true;
            }
        }
    }
}
