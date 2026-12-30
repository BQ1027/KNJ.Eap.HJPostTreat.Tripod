using KNJ.Eap.HJPostTreat.Tripod.ViewModels.UserControls;
using System.Windows.Controls;

namespace KNJ.Eap.HJPostTreat.Tripod.Views.Pages.HomeSubPages
{
    /// <summary>
    /// Secs通讯日志页面
    /// </summary>
    public partial class SecsLogPage : UserControl
    {
        public SecsLogPage()
        {
            InitializeComponent();
            DataContext = new SecsLogPageViewModel();
        }
    }
}
