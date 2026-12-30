using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using knj;
using knj.Db.Dao;
using knj.Db.Entity;
using knj.Models;
using KNJ.Eap.HJPostTreat.Tripod.Views.Pages.AlarmSubPages;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;

namespace KNJ.Eap.HJPostTreat.Tripod.ViewModels.UserControls
{
    public partial class AlarmRecordPageViewModel : ObservableObject
    {
        [ObservableProperty]
        private object currentDataGrid;

        [ObservableProperty]
        private bool isCurrentAlarmView = true;

        [ObservableProperty]
        private string statusText = "当前报警：0 条";

        [ObservableProperty]
        private Brush statusTextColor = new SolidColorBrush(Color.FromRgb(255, 87, 34));

        /// <summary>当前正在报警的列表（事件驱动，实时更新，数据源为 MC 链路 AlarmItem）</summary>
        [ObservableProperty]
        private ObservableCollection<AlarmItem> _currentAlarms = new();

        /// <summary>历史报警记录（从数据库查询）</summary>
        [ObservableProperty]
        private ObservableCollection<AlarmRecord> _historyAlarms = new();

        private readonly AlarmRecordDao _alarmDao = new();

        public AlarmRecordPageViewModel()
        {
            CurrentDataGrid = new CurrentAlarmPage();
            SubscribeAlarms();
        }

        /// <summary>
        /// 订阅 MC 链路（Global.mcPlc.Status.Alarms）所有 AlarmItem 的 PropertyChanged，
        /// IsActive 变化时动态增删当前报警集合
        /// </summary>
        private void SubscribeAlarms()
        {
            // 页面正常在 InitPlc 之后创建；若 MC 链路尚未就绪则延迟重试，避免静默空列表
            if (Global.mcPlc == null)
            {
                var retry = new System.Windows.Threading.DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(500)
                };
                retry.Tick += (s, e) =>
                {
                    if (Global.mcPlc == null) return;
                    retry.Stop();
                    SubscribeAlarms();
                };
                retry.Start();
                return;
            }

            foreach (var alarm in Global.mcPlc.Status.Alarms)
            {
                if (alarm.IsActive && !CurrentAlarms.Contains(alarm))
                    CurrentAlarms.Add(alarm);

                alarm.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName != nameof(AlarmItem.IsActive)) return;
                    var a = (AlarmItem)s!;

                    Application.Current.Dispatcher.InvokeAsync(() =>
                    {
                        if (a.IsActive && !CurrentAlarms.Contains(a))
                            CurrentAlarms.Add(a);
                        else if (!a.IsActive)
                            CurrentAlarms.Remove(a);

                        RefreshCurrentRowNumbers();

                        if (IsCurrentAlarmView)
                            StatusText = $"当前报警：{CurrentAlarms.Count} 条";
                    });
                };
            }
            RefreshCurrentRowNumbers();
            StatusText = $"当前报警：{CurrentAlarms.Count} 条";
        }

        [RelayCommand]
        private void SwitchView(string viewType)
        {
            if (viewType == "Current")
            {
                IsCurrentAlarmView = true;
                CurrentDataGrid = new CurrentAlarmPage();
                StatusText = $"当前报警：{CurrentAlarms.Count} 条";
                StatusTextColor = new SolidColorBrush(Color.FromRgb(255, 87, 34));
            }
            else if (viewType == "History")
            {
                IsCurrentAlarmView = false;
                CurrentDataGrid = new HistoryAlarmPage();
                LoadHistoryAlarms();
                StatusTextColor = new SolidColorBrush(Color.FromRgb(102, 102, 102));
            }
        }

        private void LoadHistoryAlarms()
        {
            var records = _alarmDao.GetRecentRecords(500);
            for (int i = 0; i < records.Count; i++)
                records[i].RowNumber = i + 1;
            HistoryAlarms = new ObservableCollection<AlarmRecord>(records);
            StatusText = $"报警记录：{HistoryAlarms.Count} 条";
        }

        private void RefreshCurrentRowNumbers()
        {
            for (int i = 0; i < CurrentAlarms.Count; i++)
                CurrentAlarms[i].RowNumber = i + 1;
        }

    }
}
