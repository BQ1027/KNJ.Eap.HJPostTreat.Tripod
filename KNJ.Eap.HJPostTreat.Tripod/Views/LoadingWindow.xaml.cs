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
using System.Windows.Shapes;
using System.Windows.Threading;

namespace KNJ.Eap.HJPostTreat.Tripod.Views
{
    /// <summary>
    /// LoadingWindow.xaml 的交互逻辑
    /// </summary>
    public partial class LoadingWindow : Window
    {
        private DispatcherTimer _autoCloseTimer;
        private DispatcherTimer _rotationTimer;
        private double _currentAngle = 0;

        public LoadingWindow()
        {
            InitializeComponent();

            //手动设置居中位置
            this.Loaded += LoadingWindow_Loaded;

            InitializeAnimation();

            // 自动关闭计时器
            _autoCloseTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(35)
            };
            _autoCloseTimer.Tick += (s, e) =>
            {
                _autoCloseTimer.Stop();
                Close();
            };
        }

        private void LoadingWindow_Loaded(object sender, RoutedEventArgs e)
        {
            //计算屏幕中心位置
            var screenWidth = SystemParameters.PrimaryScreenWidth;
            var screenHeight = SystemParameters.PrimaryScreenHeight;

            this.Left = (screenWidth - this.Width) / 2;
            this.Top = (screenHeight - this.Height) / 2;
        }

        private void InitializeAnimation()
        {
            // 使用 DispatcherTimer 手动旋转
            _rotationTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(16) // 约60FPS
            };
            _rotationTimer.Tick += RotationTimer_Tick;
        }

        private void RotationTimer_Tick(object sender, EventArgs e)
        {
            _currentAngle += 6;
            if (_currentAngle >= 360)
                _currentAngle = 0;

            LoadingRotation.Angle = _currentAngle;
        }

        public void SetMessage(string message)
        {
            Dispatcher.Invoke(() =>
            {
                LoadingMessage.Text = message;
            });
        }

        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);
            _rotationTimer?.Start();
            _autoCloseTimer?.Start();
        }

        protected override void OnClosed(EventArgs e)
        {
            _rotationTimer?.Stop();
            _autoCloseTimer?.Stop();
            base.OnClosed(e);
        }
    }
}
