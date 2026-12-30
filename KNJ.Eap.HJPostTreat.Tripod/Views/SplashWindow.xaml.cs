using knj.Services;
using KNJ.Wpf.Controls.MessageDialog;
using System.Windows;
using System.Windows.Threading;

namespace KNJ.Eap.HJPostTreat.Tripod.Views
{
    /// <summary>
    /// SplashWindow.xaml 的交互逻辑
    /// </summary>
    public partial class SplashWindow : Window
    {
        private readonly DispatcherTimer _timer;
        private readonly InitAppService _initAppService;

        public SplashWindow()
        {
            InitializeComponent();

            // 业务加载都写在 InitializationManager 中，初始化业务管理器
            _initAppService = new InitAppService();
            _initAppService.ProgressChanged += OnProgressChanged;

            // 初始化定时器用于动画效果
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(100)
            };
            _timer.Tick += Timer_Tick;
        }

        /// <summary>
        /// 开始加载流程
        /// </summary>
        public async Task StartLoadingAsync()
        {
            _timer.Start();

            try
            {
                // 使用 InitializationManager 执行初始化
                await _initAppService.InitializeAsync();

                // 加载完成，等待一小段时间显示100%
                await Task.Delay(500);

                // 启动主窗口
                await StartMainWindow();
            }
            catch (Exception ex)
            {
                // 处理初始化错误
                await Dispatcher.InvokeAsync(() =>
                {
                    MessageDialog.ShowError("应用程序初始化失败", ex.Message);
                    Application.Current.Shutdown();
                });
            }
            finally
            {
                _timer.Stop();
            }
        }

        /// <summary>
        /// 处理初始化进度变更事件
        /// </summary>
        private void OnProgressChanged(int progress, string status, string detail)
        {
            // 确保在UI线程中更新UI
            Dispatcher.InvokeAsync(() =>
            {
                LoadingProgressBar.Value = progress;
                ProgressText.Text = $"{progress}%";
                LoadingStatusText.Text = status;
                DetailText.Text = detail;
            });
        }

        /// <summary>
        /// 启动主窗口
        /// </summary>
        private async Task StartMainWindow()
        {
            await Dispatcher.InvokeAsync(() =>
            {
                var mainWindow = new MainWindow();
                Application.Current.MainWindow = mainWindow;
                mainWindow.Show();
                this.Close();
            });
        }

        /// <summary>
        /// 定时器用于平滑动画效果
        /// </summary>
        private void Timer_Tick(object sender, EventArgs e)
        {
            // 这里可以添加一些动画效果，比如旋转的加载图标
            // 例如：RotateTransform 等
        }

        protected override void OnClosed(EventArgs e)
        {
            // 清理事件订阅
            if (_initAppService != null)
            {
                _initAppService.ProgressChanged -= OnProgressChanged;
            }

            base.OnClosed(e);
        }
    }
}
