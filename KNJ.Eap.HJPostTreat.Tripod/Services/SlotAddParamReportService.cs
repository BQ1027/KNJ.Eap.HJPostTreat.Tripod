using knj.Models;
using knj.util;

namespace knj.Services
{
    /// <summary>
    /// 自动添加数据上报服务（S15F38）
    /// 定时轮询监控各槽参数设定值/实际值，任一变化即单独组装 S15F38 报文上报 MES
    /// 报文格式: S15F38$时间$槽別名稱$參數名稱$序號$設定值$實際值;
    /// </summary>
    public class SlotAddParamReportService : IDisposable
    {
        private const int POLL_INTERVAL_MS = 2000;

        private readonly object _lock = new();
        private Timer? _timer;
        private readonly Dictionary<SlotAddParamDefs.ParamDef, (short Set, short Actual)> _baseline = new();
        private bool _hasBaseline;

        public SlotAddParamReportService()
        {
            _timer = new Timer(OnTick, null, POLL_INTERVAL_MS, POLL_INTERVAL_MS);
            LogUtil.Info("S15F38 自动添加数据监听服务已启动");
        }

        public void Dispose()
        {
            _timer?.Dispose();
            _timer = null;
        }

        private void OnTick(object? state)
        {
            if (!Monitor.TryEnter(_lock)) return;
            try
            {
                DoCheck();
            }
            catch (Exception ex)
            {
                LogUtil.Error("S15F38 槽别参数监听异常", ex);
            }
            finally
            {
                Monitor.Exit(_lock);
            }
        }

        private void DoCheck()
        {
            var plc = Global.mcPlc;
            if (plc == null || !plc.IsConnected) return;

            var current = new Dictionary<SlotAddParamDefs.ParamDef, (short Set, short Actual)>();
            foreach (var def in SlotAddParamDefs.All)
            {
                var setVal = plc.ReadInt16(def.SetAddress);
                var actualVal = plc.ReadInt16(def.ActualAddress);
                if (!setVal.HasValue || !actualVal.HasValue) return;   // 任一读取失败，等下一轮
                current[def] = (setVal.Value, actualVal.Value);
            }
            if (current.Count == 0) return;

            // 首次建立 baseline 不上报
            if (!_hasBaseline)
            {
                foreach (var kv in current) _baseline[kv.Key] = kv.Value;
                _hasBaseline = true;
                LogUtil.Info("S15F38 槽别参数 baseline 已建立，等待变更");
                return;
            }

            var now = DateTime.Now;
            foreach (var kv in current)
            {
                if (_baseline.TryGetValue(kv.Key, out var old) && old == kv.Value)
                    continue;

                _baseline[kv.Key] = kv.Value;
                ReportS15F38(kv.Key, kv.Value.Set, kv.Value.Actual, now);
            }
        }

        private static void ReportS15F38(SlotAddParamDefs.ParamDef def, short setRaw, short actualRaw, DateTime now)
        {
            try
            {
                string settingVal = (setRaw * def.Scale).ToString(def.Format);
                string actualVal = (actualRaw * def.Scale).ToString(def.Format);

                string msg = $"${now:yyyy/MM/dd HH:mm:ss}"
                    + $"${def.SlotName}"
                    + $"${def.ParamName}"
                    + "$1"
                    + $"${settingVal}"
                    + $"${actualVal};";

                Global.secsClient?.S15F38(msg);
                LogUtil.Info($"S15F38 自动添加数据上报: 槽別={def.SlotName}, 參數={def.ParamName}, 設定值={settingVal}, 實際值={actualVal}");
            }
            catch (Exception ex)
            {
                LogUtil.Error("S15F38 自动添加数据上报失败", ex);
            }
        }
    }
}
