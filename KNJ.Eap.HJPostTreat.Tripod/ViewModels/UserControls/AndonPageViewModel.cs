using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using knj;
using knj.Db.Dao;
using knj.Db.Entity;
using knj.util;
using KNJ.Eap.HJPostTreat.Tripod.Views.Dialogs;
using KNJ.Wpf.Controls.MessageDialog;
using System.Collections.ObjectModel;

public partial class AndonPageViewModel : ObservableObject
{
    private readonly AndonRecordDao _andonRecordDao = new AndonRecordDao();

    /// <summary>
    /// 当前激活的安灯模式
    /// </summary>
    [ObservableProperty]
    private string _currentAnDon = "inactive";

    /// <summary>
    /// 最后更新时间
    /// </summary>
    [ObservableProperty]
    private string _lastUpdateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

    /// <summary>
    /// 历史记录集合（绑定到 DataGrid）
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<AndonRecord> _historyRecords = new();

    [ObservableProperty]
    private string _employeeId = null;

    public AndonPageViewModel()
    {
        CurrentAnDon = _andonRecordDao.CheckActiveAnDon();
        // 加载历史记录
        LoadHistoryRecords();
    }

    /// <summary>
    /// 从数据库加载最近 200 条记录
    /// </summary>
    private void LoadHistoryRecords()
    {
        try
        {
            // 从数据库获取最近 200 条记录，按时间倒序
            var records = _andonRecordDao.GetRecentRecords(200);
            // 让表格按顺序显示
            int index = 0;
            // 清空并重新加载
            HistoryRecords.Clear();
            foreach (var record in records)
            {
                record.Id = ++index;
                HistoryRecords.Add(record);
            }

            if (records.Count > 0)
            {
                LastUpdateTime = records[0].ReportTime.ToString("yyyy-MM-dd HH:mm:ss");
            }
            else
            {
                LastUpdateTime = "无记录";
            }
        }
        catch (Exception ex)
        {
            LogUtil.Error("LoadHistoryRecords", ex);
        }
    }

    /// <summary>
    /// 安灯按钮点击命令
    /// 参数：模式名称
    /// </summary>
    [RelayCommand]
    private void ReportAndon(string modeName)
    {
        if (CurrentAnDon != "inactive")
        {
            if (CurrentAnDon != modeName)
            {
                // 特殊处理：制造叫修 -> 维修模式
                if (CurrentAnDon == "製造叫修" && modeName == "維修模式")
                {
                    // 先扫码获取维修人员工号
                    EmployeeId = EmployeeScanDialog.Show();

                    if (EmployeeId == null)
                        return;

                    try
                    {
                        string sendTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

                        // 1. 结束"制造叫修"
                        _andonRecordDao.SaveAndonRecord("製造叫修", EmployeeId, "結束");
                        string[] data1 = { "製造叫修", "結束時間" + sendTime, EmployeeId };
                        Global.secsClient?.S6F36(string.Join("$", data1));

                        // 2. 开始"维修模式"
                        _andonRecordDao.SaveAndonRecord("維修模式", EmployeeId, "開始");
                        string[] data2 = { "維修模式", "開始時間" + sendTime, EmployeeId };
                        Thread.Sleep(100);
                        Global.secsClient?.S6F36(string.Join("$", data2));

                        // 3. 更新 UI
                        CurrentAnDon = "維修模式";

                        LogUtil.Info("安灯系统", $"製造叫修 -> 維修模式 自动切换, 工号: {EmployeeId}");

                        // 刷新历史记录
                        LoadHistoryRecords();
                    }
                    catch (Exception ex)
                    {
                        LogUtil.Error("ReportAndon", ex);
                        MessageDialog.ShowError("操作失败", ex.Message);
                    }
                    finally
                    {
                        EmployeeId = null;
                    }

                    // 特殊处理完成，直接返回，不进入普通流程
                    return;
                }

                MessageDialog.ShowWarning("目前有正在進行中的安燈模式，無法操作！");
                return;
            }
        }

        EmployeeId = EmployeeScanDialog.Show();

        if (EmployeeId == null)
            return;

        if (CurrentAnDon == "inactive")
        {
            StartAnDon(modeName);
        }
        else
        {
            StopAnDon(modeName);
        }

        EmployeeId = null;
    }

    /// <summary>
    /// 恢复普通模式命令（结束当前安灯）
    /// </summary>
    [RelayCommand]
    private void NormalMode()
    {
        // 如果当前没有激活的安灯模式
        if (CurrentAnDon == "inactive")
        {
            MessageDialog.ShowInfo("提示", "當前沒有正在進行的安燈");
            return;
        }

        // 扫码获取工号
        EmployeeId = EmployeeScanDialog.Show();

        if (EmployeeId == null)
            return;

        // 结束当前安灯模式
        StopAnDon(CurrentAnDon);

        EmployeeId = null;
    }


    private void StartAnDon(string modeName)
    {
        try
        {
            // 保存到数据库
            _andonRecordDao.SaveAndonRecord(modeName, EmployeeId, "開始");

            // 发送 SECS 消息
            string sendTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            string[] data = { modeName, "開始時間" + sendTime, EmployeeId };
            string msg = string.Join("$", data);
            Global.secsClient?.S6F36(msg);

            // 更新 UI
            CurrentAnDon = modeName;

            // 记录日志
            LogUtil.Info("安灯系统", $"开始 {modeName}, 工号: {EmployeeId}");

            LoadHistoryRecords();
        }
        catch (Exception ex)
        {
            LogUtil.Error("StartAnDon", ex);
            MessageDialog.ShowError("操作失败", ex.Message);
        }
    }

    private void StopAnDon(string modeName)
    {
        try
        {
            string startEmployeeId = _andonRecordDao.GetStartEmployeeId(modeName);
            if (string.IsNullOrEmpty(startEmployeeId))
            {
                MessageDialog.ShowError("錯誤", "未找到該模式的開始記錄！");
                return;
            }

            if (startEmployeeId != EmployeeId)
            {
                MessageDialog.ShowError("錯誤", $"工號不一致！\n開始工號：{startEmployeeId}\n當前工號：{EmployeeId}");
                return;
            }

            // 保存到数据库
            _andonRecordDao.SaveAndonRecord(modeName, EmployeeId, "結束");

            // 发送 SECS 消息
            string sendTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            string[] data = { modeName, "結束時間" + sendTime, EmployeeId };
            string msg = string.Join("$", data);
            Global.secsClient?.S6F36(msg);

            // 更新 UI
            CurrentAnDon = "inactive";

            // 记录日志
            LogUtil.Info("安灯系统", $"结束 {modeName}, 工号: {EmployeeId}");

            LoadHistoryRecords();
        }
        catch (Exception ex)
        {
            LogUtil.Error("StartAnDon", ex);
            MessageDialog.ShowError("操作失败", ex.Message);
        }
    }
}