using HslCommunication;
using HslCommunication.Profinet.Melsec;
using knj.Models;
using knj.util;

namespace knj.Communication
{
    public class McPlc
    {
        private readonly MelsecMcUdp _plc;

        private Thread? _dataThread;
        private bool _stopFlag;

        public bool IsConnected { get; private set; }
        public EqpStatus Status { get; } = new EqpStatus();

        public event Action<bool>? OnConnectionChanged;

        public McPlc(string ip, int port)
        {
            Authorization.SetAuthorizationCode("fe49cdb6-b388-4c05-9b66-0e3f1ad3627f");
            _plc = new MelsecMcUdp(ip, port);

            _dataThread = new Thread(DataLoop)
            {
                Name = "McPlcDataLoop",
                IsBackground = true
            };
            _dataThread.Start();
        }


        private void DataLoop()
        {
            while (!_stopFlag)
            {
                try
                {
                    if (!IsConnected)
                    {
                        IsConnected = _plc.ConnectServer().IsSuccess;
                        if (!IsConnected)
                        {
                            Thread.Sleep(2000);
                            continue;
                        }
                        OnConnectionChanged?.Invoke(true);
                    }

                    // 设备灯号 Y205(红) Y206(黄) Y207(绿)
                    Status.LampRed = ReadBool("Y205") ?? false;
                    Status.LampYellow = ReadBool("Y206") ?? false;
                    Status.LampGreen = ReadBool("Y207") ?? false;

                    // 光电感应器
                    ReadSensors();

                    // 液位开关
                    ReadLiquidLevels();

                    // 报警（按 B/M/Y 位批量读）
                    ReadAlarms();

                }
                catch (Exception)
                {
                    IsConnected = false;
                    OnConnectionChanged?.Invoke(false);
                }
                finally
                {
                    Thread.Sleep(500);
                }
            }
        }

        private void ReadSensors()
        {
            foreach (var sensor in Status.Sensors)
                sensor.IsActive = ReadBool(sensor.Address) ?? false;
        }

        private void ReadLiquidLevels()
        {
            foreach (var item in Status.LiquidLevels)
                item.IsActive = ReadBool(item.Address) ?? false;
        }

        private void ReadAlarms()
        {
            var groups = new bool[]?[AlarmDefs.Groups.Length];
            for (int i = 0; i < AlarmDefs.Groups.Length; i++)
                groups[i] = ReadBool(AlarmDefs.Groups[i].StartAddress, AlarmDefs.Groups[i].Length);

            foreach (var alarm in Status.Alarms)
            {
                var data = groups[alarm.Group];
                if (data == null || alarm.Offset >= data.Length) continue;
                alarm.IsActive = data[alarm.Offset];
            }
        }

        public void Dispose()
        {
            _stopFlag = true;
            _plc?.ConnectClose();
        }

        // === 连接（手动） ===

        public bool Connect()
        {
            IsConnected = _plc.ConnectServer().IsSuccess;
            return IsConnected;
        }

        public void Disconnect()
        {
            _plc.ConnectClose();
            IsConnected = false;
        }

        // === 批量读（返回数组，失败返回null） ===

        public short[]? ReadInt16(string address, ushort length)
        {
            var r = _plc.ReadInt16(address, length);
            return r.IsSuccess ? r.Content : null;
        }

        public int[]? ReadInt32(string address, ushort length)
        {
            var r = _plc.ReadInt32(address, length);
            return r.IsSuccess ? r.Content : null;
        }

        public float[]? ReadFloat(string address, ushort length)
        {
            var r = _plc.ReadFloat(address, length);
            return r.IsSuccess ? r.Content : null;
        }

        public bool[]? ReadBool(string address, ushort length)
        {
            var r = _plc.ReadBool(address, length);
            return r.IsSuccess ? r.Content : null;
        }

        // === 单个读（失败返回null） ===

        public short? ReadInt16(string address)
        {
            var r = _plc.ReadInt16(address);
            return r.IsSuccess ? r.Content : null;
        }

        public int? ReadInt32(string address)
        {
            var r = _plc.ReadInt32(address);
            return r.IsSuccess ? r.Content : null;
        }

        public float? ReadFloat(string address)
        {
            var r = _plc.ReadFloat(address);
            return r.IsSuccess ? r.Content : null;
        }

        public bool? ReadBool(string address)
        {
            var r = _plc.ReadBool(address);
            return r.IsSuccess ? r.Content : null;
        }

        // === 写入 ===

        public bool Write(string address, short value) => _plc.Write(address, value).IsSuccess;
        public bool Write(string address, int value) => _plc.Write(address, value).IsSuccess;
        public bool Write(string address, float value) => _plc.Write(address, value).IsSuccess;
        public bool Write(string address, bool value) => _plc.Write(address, value).IsSuccess;

        public bool Write(string address, short[] values) => _plc.Write(address, values).IsSuccess;
        public bool Write(string address, int[] values) => _plc.Write(address, values).IsSuccess;
        public bool Write(string address, float[] values) => _plc.Write(address, values).IsSuccess;
        public bool Write(string address, bool[] values) => _plc.Write(address, values).IsSuccess;

    }
}
