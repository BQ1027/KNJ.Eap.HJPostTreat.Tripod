using KNJ.Eap.HJPostTreat.Tripod.ViewModels.UserControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KNJ.Eap.HJPostTreat.Tripod.Views.Pages
{
    /// <summary>
    /// ParameterSettingRecordPage.xaml 的交互逻辑
    /// </summary>
    public partial class ParameterRecordPage : UserControl
    {
        public ParameterRecordPage()
        {
            InitializeComponent();
            DataContext = new ParameterRecordPageViewModel();
        }
    }
}
