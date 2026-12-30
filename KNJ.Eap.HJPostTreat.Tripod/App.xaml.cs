using System.Configuration;
using System.Data;
using System.Threading;
using System.Windows;
using KNJ.Eap.HJPostTreat.Tripod.Views;
using KNJ.Eap.HJPostTreat.Tripod.Utils;
using KNJ.Wpf.Controls.MessageDialog;

namespace KNJ.Eap.HJPostTreat.Tripod
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static Mutex _mutex;

        /// <summary>
        /// 应用程序启动事件
        /// </summary>
        protected override async void OnStartup(StartupEventArgs e)
        {
            _mutex = new Mutex(true, "KNJ.Eap.HJPostTreat.Tripod", out bool createdNew);
            if (!createdNew)
            {
                MessageDialog.ShowWarning("程序已在运行中");
                Shutdown();
                return;
            }

            base.OnStartup(e);

            // 创建并显示启动窗口
            var splashWindow = new SplashWindow();
            splashWindow.Show();

            // 开始加载流程
            await splashWindow.StartLoadingAsync();
        }
    }
}
