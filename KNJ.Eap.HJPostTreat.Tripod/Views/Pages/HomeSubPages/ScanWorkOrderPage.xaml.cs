using KNJ.Eap.HJPostTreat.Tripod.ViewModels.UserControls;
using KNJ.Wpf.Controls.MessageDialog;
using System.Windows.Controls;
using System.Windows.Input;

namespace KNJ.Eap.HJPostTreat.Tripod.Views.Pages.HomeSubPages
{
    /// <summary>
    /// ScanWorkOrderPage.xaml 的交互逻辑
    /// </summary>
    public partial class ScanWorkOrderPage : UserControl
    {
        private readonly ScanWorkOrderPageViewModel _viewModel;

        public ScanWorkOrderPage()
        {
            InitializeComponent();
            _viewModel = new ScanWorkOrderPageViewModel();
            DataContext = _viewModel;
            // 订阅清除完成事件
            _viewModel.ClearCompleted += OnClearCompleted;
            // 页面加载完成后，自动聚焦到扫码输入框
            Loaded += (s, e) => txtScanRegion.Focus();
        }

        /// <summary>
        /// 清除完成后，重置状态并聚焦到扫码输入框
        /// </summary>
        private void OnClearCompleted(object? sender, System.EventArgs e)
        {
            txtScanRegion.Clear();
            txtScanRegion.Focus();
        }

        /// <summary>
        /// 條碼掃描框按键事件：Enter时根据内容代入相應欄位後即清空
        /// 人員工號：10碼，第1碼Z，第10碼$
        /// 工單批號：≥16碼，第5碼為"-"
        /// </summary>
        private void ScanRegion_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                string scannedText = txtScanRegion.Text.Trim();
                if (string.IsNullOrEmpty(scannedText)) return;

                if (IsEmployeeId(scannedText))
                    _viewModel.EmployeeId = scannedText;
                else if (IsLotNo(scannedText))
                    _viewModel.WorkOrderNo = scannedText;
                else
                    MessageDialog.ShowWarning("無法識別的條碼格式！");

                // 清空扫码框，等待下一次扫码
                txtScanRegion.Clear();
            }
        }

        /// <summary>
        /// 判断是否为人员工号：10码，第1码为Z，最后一码为$
        /// </summary>
        private static bool IsEmployeeId(string text)
        {
            return text.Length == 10 && text.StartsWith("Z") && text.EndsWith("$");
        }

        /// <summary>
        /// 判断是否为工单批号：≥16码，第5码为-
        /// </summary>
        private static bool IsLotNo(string text)
        {
            return text.Length >= 16 && text[4] == '-';
        }
    }
}
