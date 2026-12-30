using System.Windows;
using KNJ.Eap.HJPostTreat.Tripod.ViewModels.Dialogs;

namespace KNJ.Eap.HJPostTreat.Tripod.Views.Dialogs
{
    public partial class MessageConfirmDialog : Window
    {
        private readonly MessageConfirmDialogViewModel _viewModel;

        public MessageConfirmDialog(string deviceCode, string paramCode, string messageContent)
        {
            InitializeComponent();

            _viewModel = new MessageConfirmDialogViewModel(deviceCode, paramCode, messageContent);
            DataContext = _viewModel;

            _viewModel.CloseDialog = () => Close();

            Loaded += (s, e) => EmployeeIdTextBox.Focus();
        }

        /// <summary>
        /// 显示对话框并返回结果（静态方法）
        /// </summary>
        /// <param name="deviceCode">设备代码</param>
        /// <param name="paramCode">参数代码（C001+随机值）</param>
        /// <param name="messageContent">消息内容</param>
        /// <returns>反馈结果，null表示取消</returns>
        public static MessageConfirmResult Show(string deviceCode, string paramCode, string messageContent)
        {
            var dialog = new MessageConfirmDialog(deviceCode, paramCode, messageContent);
            dialog.ShowDialog();

            if (!dialog._viewModel.DialogResult)
                return null;

            return new MessageConfirmResult
            {
                DeviceCode = deviceCode,
                ParamCode = paramCode,
                EmployeeId = dialog._viewModel.ValidatedEmployeeId,
                FeedbackResult = dialog._viewModel.FeedbackResult
            };
        }
    }

    /// <summary>
    /// 消息反馈结果
    /// </summary>
    public class MessageConfirmResult
    {
        /// <summary>设备代码</summary>
        public string DeviceCode { get; set; }
        /// <summary>参数代码（原样返回）</summary>
        public string ParamCode { get; set; }
        /// <summary>验证后的员工工号</summary>
        public string EmployeeId { get; set; }
        /// <summary>反馈结果：1=同意，0=拒绝</summary>
        public int FeedbackResult { get; set; }
    }
}
