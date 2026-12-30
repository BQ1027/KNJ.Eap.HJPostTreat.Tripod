using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using knj.Db.Dao;
using knj.Db.Entity;

namespace KNJ.Eap.HJPostTreat.Tripod.ViewModels.UserControls
{
    /// <summary>
    /// 参数设定记录页面ViewModel
    /// </summary>
    public partial class ParameterRecordPageViewModel : ObservableObject
    {
        private readonly ParameterRecordDao _dao = new();

        /// <summary>查询结果集合</summary>
        [ObservableProperty]
        private ObservableCollection<ParameterRecord> _records = new();

        /// <summary>查询开始日期</summary>
        [ObservableProperty]
        private DateTime? _startDate;

        /// <summary>查询结束日期</summary>
        [ObservableProperty]
        private DateTime? _endDate;

        /// <summary>查询批号</summary>
        [ObservableProperty]
        private string _searchLotNo = string.Empty;

        /// <summary>查询料号</summary>
        [ObservableProperty]
        private string _searchMatNo = string.Empty;

        public ParameterRecordPageViewModel()
        {
            LoadRecords();
        }

        /// <summary>查询命令</summary>
        [RelayCommand]
        private void Search()
        {
            LoadRecords();
        }

        /// <summary>加载参数设定记录</summary>
        private void LoadRecords()
        {
            var records = _dao.Search(StartDate, EndDate, SearchLotNo, SearchMatNo);
            for (int i = 0; i < records.Count; i++)
                records[i].RowNumber = i + 1;
            Records = new ObservableCollection<ParameterRecord>(records);
        }
    }
}
