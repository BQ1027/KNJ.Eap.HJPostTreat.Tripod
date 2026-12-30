using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using knj;
using knj.Base.Sys;
using knj.util;
using KNJ.Eap.HJPostTreat.Tripod.Utils;
using KNJ.Wpf.Controls.MessageDialog;
using System;
using System.Windows;

namespace KNJ.Eap.HJPostTreat.Tripod.ViewModels.UserControls
{
    public partial class ScanWorkOrderPageViewModel : ObservableObject
    {
        #region 扫码参数
        [ObservableProperty]
        private string _workOrderNo = string.Empty;   // 工單批號/追溯碼/載具碼（條碼掃描自動代入）

        [ObservableProperty]
        private string _employeeId = string.Empty;    // 人員工號（條碼掃描自動代入）

        [ObservableProperty]
        private string _productionType = string.Empty;  // Normal / Rework（每次扫码默认不选）
        #endregion

        #region 工单设定参数（S15F27 回复解析结果）
        [ObservableProperty]
        private string _matNo = string.Empty;           // 参数1 料號

        [ObservableProperty]
        private string _layer = string.Empty;           // 参数2 層別

        [ObservableProperty]
        private string _lotNoList = string.Empty;       // 参数3 批號

        [ObservableProperty]
        private string _lineSpeed = string.Empty;       // 参数4 線速

        [ObservableProperty]
        private string _boardLength = string.Empty;     // 参数5 板長

        [ObservableProperty]
        private string _boardWidth = string.Empty;      // 参数6 板寬

        [ObservableProperty]
        private string _boardThickness = string.Empty;  // 参数7 板厚

        [ObservableProperty]
        private string _note = string.Empty;            // NOTE

        [ObservableProperty]
        private bool _isBusy;                           // 等待EAP回传期间锁定界面
        #endregion

        /// <summary>
        /// 清除完成事件，通知 View 进行聚焦
        /// </summary>
        public event EventHandler? ClearCompleted;

        /// <summary>
        /// 清除命令
        /// </summary>
        [RelayCommand]
        private void Clear()
        {
            WorkOrderNo = string.Empty;
            EmployeeId = string.Empty;
            ProductionType = string.Empty;

            // 触发事件，通知 View 进行聚焦
            ClearCompleted?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// 确定命令：发送 S15F29 入账
        /// 报文格式：S15F29$工單廠別_參數查詢代碼_批號/追溯碼/載具碼_生產類別;
        /// 例：S15F29$F001_Six2Auaft_M1909120023_Normal;
        /// 说明：批號/追溯碼/載具碼 三選一，无值填"空"
        /// </summary>
        [RelayCommand]
        private async Task Confirm()
        {
            // 1. 未设定项校验
            string rawWorkOrder = WorkOrderNo?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(rawWorkOrder))
            {
                MessageDialog.ShowWarning("請掃描工單批號");
                return;
            }

            string empInput = EmployeeId?.Trim() ?? "";
            if (empInput.Length != 10 || !empInput.StartsWith("Z") || !empInput.EndsWith("$"))
            {
                MessageDialog.ShowWarning("人員工號格式錯誤，格式：Z12345678$");
                return;
            }

            if (string.IsNullOrWhiteSpace(ProductionType))
            {
                MessageDialog.ShowWarning("請選擇生產類別");
                return;
            }

            // 2. 工单格式：F001-M1909120023，带"-"按厂别/批号拆分；否则视为追溯码/载具码
            string facCode = "";   // 厂别：F001
            string lotNo = rawWorkOrder;   // 批号：M1909120023
            if (rawWorkOrder.Contains("-"))
            {
                var lotParts = rawWorkOrder.Split('-');
                facCode = lotParts[0];
                lotNo = lotParts[1];
            }

            // 3. 批號/追溯碼/載具碼 三選一，无值填"空"
            string trackValue = string.IsNullOrWhiteSpace(lotNo) ? "空" : lotNo;

            // 4. 参数查询代码（默认 Six2Auaft，可在 INI 设定）
            string queryCode = string.IsNullOrWhiteSpace(SysConfig.PARAM_QUERY_CODE)
                ? "Six2Auaft"
                : SysConfig.PARAM_QUERY_CODE;

            // 5. 组装报文并发送（等待EAP回传30秒，期间锁定界面并提示加载中）
            string msg = $"${facCode}_{queryCode}_{trackValue}_{ProductionType};";
            LogUtil.Info($"S15F29 发送: {msg}");

            const int RequestTimeoutMs = 30000;
            string reply = "";
            bool timedOut = false;
            var mainWindow = Application.Current?.MainWindow;
            IsBusy = true;
            if (mainWindow != null) mainWindow.IsEnabled = false;
            LoadingManager.Show("加載中...");
            try
            {
                var sendTask = Task.Run(() => Global.secsClient?.S15F29(msg) ?? "not send");
                var completed = await Task.WhenAny(sendTask, Task.Delay(RequestTimeoutMs));
                if (completed != sendTask)
                    timedOut = true;
                else
                    reply = await sendTask;
            }
            finally
            {
                if (mainWindow != null) mainWindow.IsEnabled = true;
                LoadingManager.Close();
                IsBusy = false;
            }

            if (timedOut)
            {
                MessageDialog.ShowWarning("參數請求超時，請重新掃碼請求");
                return;
            }

            if (string.IsNullOrEmpty(reply) || reply == "not send")
            {
                MessageDialog.ShowWarning("入賬失敗，服務器未回應");
                return;
            }

            // 6. 解析回复并填充 UI
            if (!ParseS15F27Reply(reply))
            {
                MessageDialog.ShowWarning("入賬回覆解析失敗，請檢查報文格式");
                return;
            }

            // 7. 暂存到全局（供 S5F01 报警、S6F11 生产履历等引用）
            Global.MatNo = MatNo;
            Global.Layer = Layer;
            Global.LotNo = lotNo;
            Global.EmployeeId = empInput.Substring(1, 8);
            Global.ProductionType = ProductionType;

            // NOTE 不为空时，弹框提示
            if (!string.IsNullOrWhiteSpace(Note))
                MessageDialog.ShowWarning(Note);
            else
                MessageDialog.ShowSuccess("入賬完成");
        }

        /// <summary>
        /// 解析 S15F27 工单参数回复
        /// 报文格式：設備IP$S15F27$參數1$參數2$...$參數7$NOTE;
        /// 参数1-7：料號 / 層別 / 批號 / 線速 / 板長 / 板寬 / 板厚
        /// </summary>
        /// <returns>解析是否成功</returns>
        private bool ParseS15F27Reply(string reply)
        {
            try
            {
                string content = reply.TrimEnd(';');
                string[] parts = content.Split('$');

                // 定位 S15F27 报文头，忽略前导的設備IP$ 等字段
                int headerIdx = Array.FindIndex(parts, p => p.Equals("S15F27", StringComparison.OrdinalIgnoreCase));
                if (headerIdx < 0)
                {
                    LogUtil.Warn("S15F27 回复未找到报文头 S15F27");
                    return false;
                }

                // 参数从报文头下一位开始
                int offset = headerIdx + 1;
                const int S15F27_PARAM_COUNT = 7;
                if (parts.Length < offset + S15F27_PARAM_COUNT)
                {
                    LogUtil.Warn($"S15F27 回复参数不足: {parts.Length - offset}个, 期望至少{S15F27_PARAM_COUNT}个");
                    return false;
                }

                string Get(int paramIndex) => parts[offset + paramIndex - 1];

                MatNo = Get(1);            // 料號
                Layer = Get(2);            // 層別
                LotNoList = Get(3);        // 批號
                LineSpeed = Get(4);        // 線速
                BoardLength = Get(5);      // 板長
                BoardWidth = Get(6);       // 板寬
                BoardThickness = Get(7);   // 板厚

                // NOTE（可选，最后一段）
                Note = parts.Length > offset + S15F27_PARAM_COUNT
                    ? parts[offset + S15F27_PARAM_COUNT]
                    : string.Empty;

                LogUtil.Info($"S15F27 解析成功: 料號={MatNo}, 層別={Layer}, 批號={LotNoList}");
                return true;
            }
            catch (Exception ex)
            {
                LogUtil.Error($"解析S15F27回复失败: {ex.Message}");
                return false;
            }
        }

    }
}
