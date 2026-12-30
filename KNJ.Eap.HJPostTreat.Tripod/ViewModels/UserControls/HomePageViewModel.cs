using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using knj.util;
using KNJ.Eap.HJPostTreat.Tripod.Views.Pages;
using KNJ.Eap.HJPostTreat.Tripod.Views.Pages.HomeSubPages;
using System.Collections.ObjectModel;
using System.Windows;

namespace KNJ.Eap.HJPostTreat.Tripod.ViewModels.UserControls
{
    public partial class HomePageViewModel : ObservableObject
    {
        /// <summary>
        /// 当前显示的子页面
        /// </summary>
        [ObservableProperty]
        private object _currentSubView;

        /// <summary>
        /// 当前选中的页面名称
        /// </summary>
        [ObservableProperty]
        private string _currentPageName = "ScanWorkOrder";

        [ObservableProperty]
        private ObservableCollection<string> _logMessages = new();

        public HomePageViewModel()
        {
            // 默认显示扫码工单页面
            NavigateToSubPage("ScanWorkOrder");
            // 订阅日志事件
            LogUtil.ShowInfo += OnShowInfo;
        }

        /// <summary>
        /// 导航到子页面
        /// </summary>
        [RelayCommand]
        private void NavigateToSubPage(string pageName)
        {
            CurrentPageName = pageName;

            switch (pageName)
            {
                case "ScanWorkOrder":
                    CurrentSubView = new ScanWorkOrderPage();
                    break;
                case "RealTimeMonitor":
                    CurrentSubView = new RealTimeMonitorPage();
                    break;
                case "SecsLog":
                    CurrentSubView = new SecsLogPage();
                    break;
                default:
                    CurrentSubView = new ScanWorkOrderPage();
                    break;
            }
        }

        private void OnShowInfo(string code, string msg)
        {
            // 在 UI 线程中添加日志
            Application.Current.Dispatcher.InvokeAsync(() =>
            {
                string logMessage = $"[{DateTime.Now:HH:mm:ss}] {code}: {msg}";
                LogMessages.Add(logMessage);

                // 限制日志数量
                if (LogMessages.Count > 100)
                {
                    LogMessages.RemoveAt(0);
                }
            });
        }

        public void Dispose()
        {
            LogUtil.ShowInfo -= OnShowInfo;
        }
    }
}
