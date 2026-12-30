using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KNJ.Wpf.Controls.MessageDialog;

namespace KNJ.Eap.HJPostTreat.Tripod.ViewModels.Dialogs
{
    public partial class MessageConfirmDialogViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _employeeIdInput = string.Empty;

        /// <summary>消息内容（界面显示）</summary>
        public string MessageContent { get; }

        /// <summary>设备代码（不显示，发送时用）</summary>
        public string DeviceCode { get; }

        /// <summary>参数代码（不显示，发送时原样返回）</summary>
        public string ParamCode { get; }

        /// <summary>验证后的员工工号</summary>
        public string ValidatedEmployeeId { get; private set; }

        /// <summary>反馈结果：1=同意，0=拒绝</summary>
        public int FeedbackResult { get; private set; }

        /// <summary>对话框是否正常关闭（非取消）</summary>
        public bool DialogResult { get; private set; }

        public Action CloseDialog { get; set; }

        public MessageConfirmDialogViewModel(string deviceCode, string paramCode, string messageContent)
        {
            DeviceCode = deviceCode;
            ParamCode = paramCode;
            MessageContent = messageContent;
        }

        [RelayCommand]
        private void Accept()
        {
            if (ValidateEmployeeId())
            {
                FeedbackResult = 1; // 同意
                DialogResult = true;
                CloseDialog?.Invoke();
            }
        }

        [RelayCommand]
        private void Reject()
        {
            if (ValidateEmployeeId())
            {
                FeedbackResult = 0; // 拒绝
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
                MessageDialog.ShowWarning("輸入驗證", "請掃描或輸入人員工號！");
                return false;
            }

            if (content.Length != 10)
            {
                MessageDialog.ShowWarning("格式錯誤", "人員工號必須是 10 位！\n格式：Z12345678$");
                EmployeeIdInput = "";
                return false;
            }

            if (!content.StartsWith("Z"))
            {
                MessageDialog.ShowWarning("格式錯誤", "人員工號第 1 位必須是 Z！\n格式：Z12345678$");
                EmployeeIdInput = "";
                return false;
            }

            if (!content.EndsWith("$"))
            {
                MessageDialog.ShowWarning("格式錯誤", "人員工號第 10 位必須是 $！\n格式：Z12345678$");
                EmployeeIdInput = "";
                return false;
            }

            ValidatedEmployeeId = content.Substring(1, 8);
            return true;
        }
    }
}
