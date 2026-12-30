using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using knj;
using knj.Base.Sys;
using knj.util;
using KNJ.Wpf.Controls.MessageDialog;

namespace KNJ.Eap.HJPostTreat.Tripod.ViewModels.UserControls
{
    public partial class SettingsPageViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _equipmentGroup = string.Empty;

        [ObservableProperty]
        private string _csvPath = string.Empty;

        [ObservableProperty]
        private string _secsEnable = "1";

        [ObservableProperty]
        private string _secsIP = string.Empty;

        [ObservableProperty]
        private string _secsPort = string.Empty;

        [ObservableProperty]
        private string _trackInInterval = "500";

        [ObservableProperty]
        private bool _alarmReportEnable = true;

        [ObservableProperty]
        private string _secsLogKeepDays = "30";

        [ObservableProperty]
        private string _paramQueryCode = string.Empty;

        public SettingsPageViewModel()
        {
            LoadSettings();
        }

        /// <summary>
        /// 从 SysConfig 加载配置
        /// </summary>
        private void LoadSettings()
        {
            EquipmentGroup = SysConfig.Equipment_Group ?? "ILDES";
            CsvPath = SysConfig.CsvPath ?? "D:\\QCS\\";
            SecsEnable = SysConfig.SECSEnable;
            SecsIP = SysConfig.SECS_IP ?? "127.0.0.1";
            SecsPort = SysConfig.SECS_PORT ?? "12000";
            TrackInInterval = SysConfig.TrackInInterval ?? "500";
            AlarmReportEnable = (SysConfig.AlarmReportEnable ?? "1") == "1";
            SecsLogKeepDays = SysConfig.SecsLogKeepDays ?? "30";
            ParamQueryCode = SysConfig.PARAM_QUERY_CODE ?? "Six2Auaft";
        }

        /// <summary>
        /// 保存设置命令
        /// </summary>
        [RelayCommand]
        private void SaveSettings(string section)
        {
            try
            {
                if (section == "system")
                {
                    SysConfig.Equipment_Group = EquipmentGroup;
                    SysConfig.CsvPath = CsvPath;
                    SysConfig.SECSEnable = SecsEnable;
                    SysConfig.SECS_IP = SecsIP;
                    SysConfig.SECS_PORT = SecsPort;

                    Global.iniConfig.WriteString("CommonSet", "Equipment_Group", EquipmentGroup);
                    Global.iniConfig.WriteString("FilePath", "CsvPath", CsvPath);
                    Global.iniConfig.WriteString("IF-SECS", "SECSEnable", SecsEnable);
                    Global.iniConfig.WriteString("IF-SECS", "SECS_IP", SecsIP);
                    Global.iniConfig.WriteString("IF-SECS", "SECS_PORT", SecsPort);

                    MessageDialog.ShowSuccess("系統配置已保存，重啟後生效");
                }
                else if (section == "operation")
                {
                    SysConfig.TrackInInterval = TrackInInterval;
                    SysConfig.AlarmReportEnable = AlarmReportEnable ? "1" : "0";
                    SysConfig.SecsLogKeepDays = SecsLogKeepDays;
                    SysConfig.PARAM_QUERY_CODE = ParamQueryCode;

                    Global.iniConfig.WriteString("ControlSet", "TrackInInterval", TrackInInterval);
                    Global.iniConfig.WriteString("ControlSet", "AlarmReportEnable", AlarmReportEnable ? "1" : "0");
                    Global.iniConfig.WriteString("ControlSet", "SecsLogKeepDays", SecsLogKeepDays);
                    Global.iniConfig.WriteString("ControlSet", "PARAM_QUERY_CODE", ParamQueryCode);

                    MessageDialog.ShowSuccess("操作設置已保存");
                }
            }
            catch (Exception ex)
            {
                MessageDialog.ShowError("保存失敗！");
                LogUtil.Error("SaveSettings" + ex);
            }
        }

        /// <summary>
        /// 浏览文件夹命令
        /// </summary>
        [RelayCommand]
        private void BrowseFolder()
        {
            // TODO: 打开文件夹选择对话框
        }
    }
}
