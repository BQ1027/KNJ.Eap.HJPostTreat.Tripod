using System.Windows;
using KNJ.Eap.HJPostTreat.Tripod.ViewModels.Dialogs;

namespace KNJ.Eap.HJPostTreat.Tripod.Views.Dialogs
{
    public partial class EmployeeScanDialog : Window
    {
        private readonly EmployeeScanDialogViewModel _viewModel;

        public EmployeeScanDialog()
        {
            InitializeComponent();

            _viewModel = new EmployeeScanDialogViewModel();
            DataContext = _viewModel;

            _viewModel.CloseDialog = () => Close();

            // 窗口加载后自动聚焦到输入框
            Loaded += (s, e) => EmployeeIdTextBox.Focus();
        }

        /// <summary>
        /// 显示对话框并返回工号（静态方法）
        /// </summary>
        public static string Show()
        {
            var dialog = new EmployeeScanDialog();
            dialog.ShowDialog();

            return dialog._viewModel.DialogResult
                ? dialog._viewModel.ValidatedEmployeeId
                : null;
        }
    }
}


