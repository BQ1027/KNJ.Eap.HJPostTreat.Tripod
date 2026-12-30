using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KNJ.Wpf.Controls.MessageDialog;

namespace KNJ.Eap.HJPostTreat.Tripod.ViewModels.Dialogs
{
    public partial class EmployeeScanDialogViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _employeeIdInput = string.Empty;

        public string ValidatedEmployeeId { get; private set; }
        public bool DialogResult { get; private set; }
        public Action CloseDialog { get; set; }

        [RelayCommand]
        private void Confirm()
        {
            if (ValidateEmployeeId())
            {
                DialogResult = true;
                CloseDialog?.Invoke();
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            DialogResult = false;
            CloseDialog?.Invoke();
        }

        private bool ValidateEmployeeId()
        {
            string content = EmployeeIdInput?.Trim();

            if (string.IsNullOrEmpty(content))
            {
                MessageDialog.ShowWarning("输入验证", "请扫描或输入人员工号！");
                return false;
            }

            if (content.Length != 10)
            {
                MessageDialog.ShowWarning("格式错误", "人员工号必须是 10 位！\n格式：Z12345678$");
                EmployeeIdInput = "";
                return false;
            }

            if (!content.StartsWith("Z"))
            {
                MessageDialog.ShowWarning("格式错误", "人员工号第 1 位必须是 Z！\n格式：Z12345678$");
                EmployeeIdInput = "";
                return false;
            }

            if (!content.EndsWith("$"))
            {
                MessageDialog.ShowWarning("格式错误", "人员工号第 10 位必须是 $！\n格式：Z12345678$");
                EmployeeIdInput = "";
                return false;
            }

            ValidatedEmployeeId = content.Substring(1, 8);
            return true;
        }
    }
}