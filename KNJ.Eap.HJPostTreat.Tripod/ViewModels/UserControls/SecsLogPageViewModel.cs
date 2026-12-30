using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using knj.Db.Dao;
using knj.Db.Entity;

namespace KNJ.Eap.HJPostTreat.Tripod.ViewModels.UserControls
{
    /// <summary>
    /// Secs日志页面ViewModel
    /// </summary>
    public partial class SecsLogPageViewModel : ObservableObject
    {
        private readonly SecsMessageRecordDao _dao = new();

        /// <summary>查询结果集合</summary>
        [ObservableProperty]
        private ObservableCollection<SecsMessageRecord> _records = new();

        /// <summary>查询开始日期</summary>
        [ObservableProperty]
        private DateTime? _startDate;

        /// <summary>查询结束日期</summary>
        [ObservableProperty]
        private DateTime? _endDate;

        /// <summary>查询消息类型（S几F几，如 S15F31 / S5F01）</summary>
        [ObservableProperty]
        private string _searchMessageType = string.Empty;

        public SecsLogPageViewModel()
        {
            LoadRecords();
        }

        /// <summary>刷新命令</summary>
        [RelayCommand]
        private void Refresh()
        {
            LoadRecords();
        }

        /// <summary>加载Secs消息记录（最多1000条，后台线程查询避免卡 UI）</summary>
        private void LoadRecords()
        {
            Task.Run(() =>
            {
                var records = _dao.Search(StartDate, EndDate, SearchMessageType, 1000);
                for (int i = 0; i < records.Count; i++)
                    records[i].RowNumber = i + 1;

                // 回到 UI 线程更新集合
                Application.Current.Dispatcher.Invoke(() =>
                {
                    Records = new ObservableCollection<SecsMessageRecord>(records);
                });
            });
        }
    }
}
