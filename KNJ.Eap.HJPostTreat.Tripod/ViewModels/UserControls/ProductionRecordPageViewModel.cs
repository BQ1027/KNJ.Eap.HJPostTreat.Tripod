using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using knj.Db.Dao;
using knj.Db.Entity;
using System.Collections.ObjectModel;

namespace KNJ.Eap.HJPostTreat.Tripod.ViewModels.UserControls
{
    public partial class ProductionRecordPageViewModel : ObservableObject
    {
        private readonly ProductionRecordDao _dao = new();

        [ObservableProperty]
        private ObservableCollection<ProductionRecord> _records = new();

        [ObservableProperty]
        private DateTime? _startDate;

        [ObservableProperty]
        private DateTime? _endDate;

        [ObservableProperty]
        private string _searchLotNo = string.Empty;

        [ObservableProperty]
        private string _searchMatNo = string.Empty;

        [ObservableProperty]
        private string _statusText = "生產履歷：0 條";

        public ProductionRecordPageViewModel()
        {
            LoadRecords();
        }

        [RelayCommand]
        private void Search()
        {
            LoadRecords();
        }

        private void LoadRecords()
        {
            var records = _dao.Search(StartDate, EndDate, SearchLotNo, SearchMatNo);
            for (int i = 0; i < records.Count; i++)
                records[i].RowNumber = i + 1;
            Records = new ObservableCollection<ProductionRecord>(records);
            StatusText = $"生產履歷：{Records.Count} 條";
        }
    }
}
