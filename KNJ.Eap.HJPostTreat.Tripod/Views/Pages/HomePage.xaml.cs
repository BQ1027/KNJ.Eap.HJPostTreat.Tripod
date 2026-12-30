using KNJ.Eap.HJPostTreat.Tripod.ViewModels.UserControls;
using System.Windows.Controls;

namespace KNJ.Eap.HJPostTreat.Tripod.Views.Pages
{
    /// <summary>
    /// Interaction logic for HomePage.xaml
    /// </summary>
    public partial class HomePage : UserControl
    {
        private readonly HomePageViewModel _viewModel;
        public HomePage()
        {
            InitializeComponent();
            _viewModel = new HomePageViewModel();
            DataContext = _viewModel;
        }
    }
}
