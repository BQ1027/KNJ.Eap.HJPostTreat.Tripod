using knj.Db.Dao;
using knj.Db.Entity;
using knj.Models;
using knj.util;
using System.Text;

namespace knj.Services
{
    /// <summary>
    /// 参数设定记录上报服务（S15F21 / RD0201）
    /// 定时轮询监控设定参数（板长 W14、板宽 W15），发现变化即上报 MES 并入库
    /// </summary>
    public class SettingReportService : IDisposable
    {
        private const int POLL_INTERVAL_MS = 2000;

        private readonly ParameterRecordDao _dao = new();
        private readonly object _lock = new();
        private Timer? _timer;
        private readonly Dictionary<ParameterSettingDefs.ParamDef, short> _baseline = new();
        private bool _hasBaseline;

        public SettingReportService()
        {
            _timer = new Timer(OnTick, null, POLL_INTERVAL_MS, POLL_INTERVAL_MS);
            LogUtil.Info("S15F21 参数设定记录监听服务已启动");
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
                LogUtil.Error("S15F21 设定参数监听异常", ex);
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

            // 读取需监控的设定参数原始值
            var current = new Dictionary<ParameterSettingDefs.ParamDef, short>();
            foreach (var def in ParameterSettingDefs.Monitored)
            {
                if (string.IsNullOrWhiteSpace(def.Address)) continue;
                var val = plc.ReadInt16(def.Address);
                if (!val.HasValue) return;   // 任一读取失败，等下一轮
                current[def] = val.Value;
            }
            if (current.Count == 0) return;

            // 首次建立 baseline 不上报
            if (!_hasBaseline)
            {
                foreach (var kv in current) _baseline[kv.Key] = kv.Value;
                _hasBaseline = true;
                LogUtil.Info("S15F21 设定参数 baseline 已建立，等待变更");
                return;
            }

            bool changed = current.Any(kv => !_baseline.TryGetValue(kv.Key, out var old) || old != kv.Value);
            if (!changed) return;

            foreach (var kv in current) _baseline[kv.Key] = kv.Value;
            ReportS15F21();
        }

        private void ReportS15F21()
        {
            try
            {
                var now = DateTime.Now;

                string[] temps = ParameterSettingDefs.Temps.Select(ReadValue).ToArray();
                string dryingTemperature = temps.Any(v => !string.IsNullOrEmpty(v))
                    ? string.Join("_", temps)
                    : "";

                var record = new ParameterRecord
                {
                    EventId = "RD0201",
                    ReportTime = now,
                    MatNo = Global.MatNo,
                    Layer = Global.Layer,
                    LotNo = Global.LotNo,
                    BoardLength = ReadValue(ParameterSettingDefs.BoardLength),
                    BoardWidth = ReadValue(ParameterSettingDefs.BoardWidth),
                    BoardThickness = ReadValue(ParameterSettingDefs.BoardThickness),
                    UltrasonicPower = ReadValue(ParameterSettingDefs.UltrasonicPower),
                    DryingTemperature = dryingTemperature,
                };

                // 报文格式：S15F21$RD0201$時間$料號$層別$批號$板長$板寬$板厚$超音波功率$烘乾溫度;
                var sb = new StringBuilder();
                sb.Append("$RD0201");
                sb.Append($"${now:yyyy/MM/dd HH:mm:ss}");
                sb.Append($"${record.MatNo}");
                sb.Append($"${record.Layer}");
                sb.Append($"${record.LotNo}");
                sb.Append($"${record.BoardLength}");
                sb.Append($"${record.BoardWidth}");
                sb.Append($"${record.BoardThickness}");
                sb.Append($"${record.UltrasonicPower}");
                sb.Append($"${record.DryingTemperature};");

                Global.secsClient?.S15F21(sb.ToString());
                LogUtil.Info($"S15F21 参数设定记录上报: 板長={record.BoardLength}, 板寬={record.BoardWidth}");

                _dao.Save(record);
            }
            catch (Exception ex)
            {
                LogUtil.Error("S15F21 参数设定记录上报失败", ex);
            }
        }

        private static string ReadValue(ParameterSettingDefs.ParamDef def)
        {
            if (string.IsNullOrWhiteSpace(def.Address)) return "";
            var plc = Global.mcPlc;
            if (plc == null) return "";

            double? raw = def.Is32Bit
                ? (double?)plc.ReadInt32(def.Address)
                : plc.ReadInt16(def.Address);
            if (!raw.HasValue) return "";

            return (raw.Value * def.Scale).ToString(def.Format);
        }
    }
}
