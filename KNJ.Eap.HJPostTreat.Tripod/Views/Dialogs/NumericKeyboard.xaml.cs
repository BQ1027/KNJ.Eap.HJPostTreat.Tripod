using System.Windows;
using System.Windows.Controls;

namespace KNJ.Eap.HJPostTreat.Tripod.Views.Dialogs
{
    /// <summary>
    /// 非模态数字键盘 — 按键直接发送到目标TextBox，固定在屏幕右下角
    /// </summary>
    public partial class NumericKeyboard : Window
    {
        private static NumericKeyboard _instance;
        private TextBox _targetTextBox;

        private NumericKeyboard()
        {
            InitializeComponent();
            // 加载后定位到屏幕右下角
            Loaded += (s, e) =>
            {
                var screen = SystemParameters.WorkArea;
                Left = screen.Left + 20;
                Top = screen.Bottom - ActualHeight - 20;
            };
        }

        /// <summary>
        /// 显示数字键盘（单例，非模态），固定在屏幕右下角
        /// </summary>
        public static void ShowFor(TextBox target)
        {
            if (_instance == null || !_instance.IsLoaded)
            {
                _instance = new NumericKeyboard();
                _instance.Closed += (s, e) => _instance = null;
            }

            _instance._targetTextBox = target;

            if (!_instance.IsVisible)
                _instance.Show();

            _instance.Activate();
        }

        /// <summary>
        /// 关闭键盘
        /// </summary>
        public static void CloseKeyboard()
        {
            _instance?.Close();
        }

        /// <summary>
        /// 数字/符号按键：直接插入到目标TextBox
        /// </summary>
        private void NumKey_Click(object sender, RoutedEventArgs e)
        {
            if (_targetTextBox != null && sender is Button btn)
            {
                string ch = btn.Content.ToString();
                _targetTextBox.Text += ch;
                _targetTextBox.CaretIndex = _targetTextBox.Text.Length;
            }
        }

        /// <summary>
        /// 删除按键：删除目标TextBox最后一个字符
        /// </summary>
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_targetTextBox != null && _targetTextBox.Text.Length > 0)
            {
                _targetTextBox.Text = _targetTextBox.Text.Substring(0, _targetTextBox.Text.Length - 1);
                _targetTextBox.CaretIndex = _targetTextBox.Text.Length;
            }
        }

        /// <summary>
        /// 回车按键：关闭键盘
        /// </summary>
        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        /// <summary>
        /// 取消按键：关闭键盘
        /// </summary>
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
