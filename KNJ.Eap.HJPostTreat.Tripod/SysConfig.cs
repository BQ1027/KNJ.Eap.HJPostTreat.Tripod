using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace knj.Base.Sys
{
    public class SysConfig
    {
        public static string CsvPath { get; set; }
        public static string SECSEnable { get; set; }
        public static string SECS_IP { get; set; }
        public static string SECS_PORT { get; set; }
        public static string Equipment_Group { get; set; }
        public static string TrackInInterval { get; set; }
        public static string AlarmReportEnable { get; set; }

        /// <summary>压力表定时上报间隔（秒），默认60</summary>
        public static string PressureReportInterval { get; set; }

        /// <summary>SECS 通讯日志保留天数，默认30</summary>
        public static string SecsLogKeepDays { get; set; }

        /// <summary>参数查询代码（S15F29），默认 Six2Auaft</summary>
        public static string PARAM_QUERY_CODE { get; set; }

        public static string PLC_IP { get; set; }
        public static string PLC_PORT { get; set; }
    }
}
