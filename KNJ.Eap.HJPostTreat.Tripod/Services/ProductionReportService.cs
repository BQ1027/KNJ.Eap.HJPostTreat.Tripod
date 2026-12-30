using knj.Db.Dao;
using knj.Db.Entity;
using knj.Models;
using knj.util;
using System.Text;

namespace knj.Services
{
    /// <summary>
    /// 生产履历上报服务 — 监听生产灯号跳变（绿灯开始/黄灯结束），
    /// 组装 S6F11 RD0101 报文上报 MES 并记录数据库
    /// </summary>
    public class ProductionReportService
    {
        private readonly ProductionRecordDao _dao = new();
        private readonly EqpStatus _status;
        private bool _isProducing;
        private bool _lastLampGreen;
        private bool _lastLampYellow;

        public ProductionReportService(EqpStatus status)
        {
            _status = status;
            _lastLampGreen = status.LampGreen;
            _lastLampYellow = status.LampYellow;
            status.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName is nameof(EqpStatus.LampGreen) or nameof(EqpStatus.LampYellow))
                    CheckProductionLamp();
            };
            LogUtil.Info("生产履历上报服务已启动");
        }

        /// <summary>检测灯号跳变触发 S6F11（绿灯=开始，黄灯=结束）</summary>
        private void CheckProductionLamp()
        {
            bool green = _status.LampGreen;
            bool yellow = _status.LampYellow;

            // 绿灯 OFF→ON：开始生产
            if (green && !_lastLampGreen && !_isProducing)
            {
                _isProducing = true;
                ReportS6F11("開始");
            }

            // 黄灯 OFF→ON：结束生产
            if (yellow && !_lastLampYellow && _isProducing)
            {
                _isProducing = false;
                ReportS6F11("結束");
            }

            _lastLampGreen = green;
            _lastLampYellow = yellow;
        }

        private void ReportS6F11(string stage)
        {
            try
            {
                var now = DateTime.Now;

                var record = new ProductionRecord
                {
                    EventId = "RD0101",
                    ReportTime = now,
                    MatNo = Global.MatNo,
                    Layer = Global.Layer,
                    LotNo = Global.LotNo,
                    EmployeeId = Global.EmployeeId,
                    ProductionType = Global.ProductionType,
                    Quantity = ReadValue(ProductionDefs.Quantity),
                    Speed = ReadValue(ProductionDefs.Speed),
                    Temperature = ReadValue(ProductionDefs.Temperature),
                    SprayPressure = ReadValue(ProductionDefs.SprayPressure),
                    Overflow = ReadValue(ProductionDefs.Overflow),
                    FilterTankPressure = ReadValue(ProductionDefs.FilterTankPressure),
                    BrushSpeed = ReadValue(ProductionDefs.BrushSpeed),
                    BrushCurrent = ReadValue(ProductionDefs.BrushCurrent),
                };

                // 报文格式：S6F11$RD0101$時間$料號$層別$批號$人員工號$生產類別$生產數量$速度$溫度$噴壓$溢流量$過濾桶壓力$磨刷線速$磨刷電流;
                var sb = new StringBuilder();
                sb.Append("$RD0101");
                sb.Append($"${now:yyyy/MM/dd HH:mm:ss}");
                sb.Append($"${record.MatNo}");
                sb.Append($"${record.Layer}");
                sb.Append($"${record.LotNo}");
                sb.Append($"${record.EmployeeId}");
                sb.Append($"${record.ProductionType}");
                sb.Append($"${record.Quantity}");
                sb.Append($"${record.Speed}");
                sb.Append($"${record.Temperature}");
                sb.Append($"${record.SprayPressure}");
                sb.Append($"${record.Overflow}");
                sb.Append($"${record.FilterTankPressure}");
                sb.Append($"${record.BrushSpeed}");
                sb.Append($"${record.BrushCurrent};");

                Global.secsClient?.S6F11(sb.ToString());
                LogUtil.Info($"S6F11 生产履历上报({stage}): 料號={record.MatNo}, 批號={record.LotNo}");

                _dao.Save(record);
            }
            catch (Exception ex)
            {
                LogUtil.Error("S6F11 生产履历上报失败", ex);
            }
        }

        internal static string ReadValue(ProductionDefs.ParamDef def)
        {
            var values = ReadValues(def);
            if (values.All(string.IsNullOrEmpty)) return "";
            return string.Join("_", values);
        }

        /// <summary>按 def.Addresses 顺序返回每个点位的格式化值（读取失败为""）</summary>
        internal static string[] ReadValues(ProductionDefs.ParamDef def)
        {
            var values = Enumerable.Repeat("", def.Addresses.Length).ToArray();
            if (def.Addresses.Length == 0) return values;
            var plc = Global.mcPlc;
            if (plc == null) return values;

            // D 地址连续区间一次批量读（如 42 个噴壓点 → 1 次请求），避免逐个读取时离线长时间阻塞
            var nums = new int[def.Addresses.Length];
            bool allD = !def.Is32Bit;
            for (int i = 0; i < nums.Length; i++)
            {
                string a = def.Addresses[i];
                if (a.Length < 2 || a[0] != 'D' || !int.TryParse(a.Substring(1), out nums[i])) { allD = false; break; }
            }
            if (allD)
            {
                int min = nums.Min(), max = nums.Max();
                if (max - min + 1 <= 256)
                {
                    var data = plc.ReadInt16($"D{min}", (ushort)(max - min + 1));
                    if (data == null) return values;
                    for (int i = 0; i < nums.Length; i++)
                        values[i] = (data[nums[i] - min] * def.Scale).ToString(def.Format);
                    return values;
                }
            }

            for (int i = 0; i < def.Addresses.Length; i++)
            {
                double? raw = def.Is32Bit
                    ? (double?)plc.ReadInt32(def.Addresses[i])
                    : plc.ReadInt16(def.Addresses[i]);
                if (raw.HasValue) values[i] = (raw.Value * def.Scale).ToString(def.Format);
            }
            return values;
        }
    }
}
