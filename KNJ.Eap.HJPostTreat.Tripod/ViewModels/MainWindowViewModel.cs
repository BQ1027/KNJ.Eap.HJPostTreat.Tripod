using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using knj;
using knj.Models;
using KNJ.Eap.HJPostTreat.Tripod.Views.Pages;
using KNJ.Wpf.Controls.MessageDialog;
using System.Data;
using System.Net;
using System.Net.Sockets;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace KNJ.Eap.HJPostTreat.Tripod.ViewModels
{
    public partial class MainWindowViewModel : ObservableObject
    {
        private readonly Dictionary<string, UserControl> _pageCache = new();

        [ObservableProperty]
        private UserControl? _currentView;

        [ObservableProperty]
        private string _currentPageName = "Home";

        [ObservableProperty]
        private string _eapConnectionStatus = "DISCONNECT";

        [ObservableProperty]
        private string _plcConnectionStatus = "DISCONNECT";

        private DispatcherTimer _clockTimer;

        [ObservableProperty]
        private string _currentTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

        [ObservableProperty]
        private string _localIpAddress = "获取中...";

        public string VersionInfo
        {
            get
            {
                var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
                var buildDate = "20260206";
                return $"V{version.Major}.{version.Minor}.{version.Build} {buildDate}";
            }
        }

        public MainWindowViewModel()
        {
            Navigate("Home");
            SubscribeToSecsEvents();
            SubscribeToPlcEvents();
            StartClockTimer();
            GetLocalIpAddress();
        }

        private void SubscribeToPlcEvents()
        {
            if (Global.mcPlc == null) return;

            // 连接/断开事件
            Global.mcPlc.OnConnectionChanged += (connected) =>
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    PlcConnectionStatus = connected ? GetPlcStatusText() : "DISCONNECT";
                });
            };

            // 灯号变化事件（连接状态下实时更新）
            Global.mcPlc.Status.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName is nameof(EqpStatus.LampGreen)
                    or nameof(EqpStatus.LampYellow)
                    or nameof(EqpStatus.LampRed))
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        if (Global.mcPlc.IsConnected)
                            PlcConnectionStatus = GetPlcStatusText();
                    });
                }
            };

            PlcConnectionStatus = Global.mcPlc.IsConnected ? GetPlcStatusText() : "DISCONNECT";
        }

        private string GetPlcStatusText()
        {
            if (Global.mcPlc == null) return "DISCONNECT";
            if (Global.mcPlc.Status.LampRed) return "ALARM";
            if (Global.mcPlc.Status.LampGreen) return "RUN";
            if (Global.mcPlc.Status.LampYellow) return "IDLE";
            return "IDLE";
        }

        private void StartClockTimer()
        {
            _clockTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _clockTimer.Tick += (s, e) =>
            {
                CurrentTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            };
            _clockTimer.Start();
        }

        private void GetLocalIpAddress()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        LocalIpAddress = $"IP:{ip}";
                        return;
                    }
                }
                LocalIpAddress = "IP:未获取";
            }
            catch
            {
                LocalIpAddress = "IP:未获取";
            }
        }

        [RelayCommand]
        private void Navigate(string pageName)
        {
            CurrentPageName = pageName;

            if (_pageCache.TryGetValue(pageName, out var cachedPage))
            {
                CurrentView = cachedPage;
                return;
            }

            UserControl? newPage = pageName switch
            {
                "Home" => new HomePage(),
                "Andon" => new AndonPage(),
                "Setting" => new SettingsPage(),
                "About" => new AboutPage(),
                "ProductionHistory" => new ProductionRecordPage(),
                "ParameterRecord" => new ParameterRecordPage(),
                "AlarmRecord" => new AlarmRecordPage(),
                _ => null
            };

            if (newPage != null)
            {
                _pageCache[pageName] = newPage;
                CurrentView = newPage;
            }
        }

        private void SubscribeToSecsEvents()
        {
            try
            {
                if (Global.secsClient != null)
                {
                    Global.secsClient.ConnectionStatusChanged += OnSecsConnectionChanged;
                    if (Global.secsClient.connectedFlagSecs)
                        EapConnectionStatus = "CONNECT";
                    else
                        EapConnectionStatus = "DISCONNECT";
                }
            }
            catch (Exception ex)
            {
                EapConnectionStatus = "DISCONNECT";
                MessageDialog.ShowError("订阅异常" + ex.Message);
            }
        }

        private void OnSecsConnectionChanged(object sender, bool isConnected)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                EapConnectionStatus = isConnected ? "CONNECT" : "DISCONNECT";
            });
        }

        [RelayCommand]
        private void MinimizeWindow()
        {
            Application.Current.MainWindow.WindowState = WindowState.Minimized;
        }

        [RelayCommand]
        private void ExitApplication()
        {
            if (MessageDialog.ShowConfirm("確定要退出系統嗎？", "退出確認"))
            {
                Application.Current.Shutdown();
            }
        }
    }
}
