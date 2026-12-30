using knj.Communication;
using knj.util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TCPClient;

namespace knj
{
    public static class Global
    {
        public static TripodSecsTemplate secsClient;
        public static IniConfigUtil iniConfig;
        public static McPlc mcPlc;

        public static string MatNo { get; set; } = "";
        public static string LotNo { get; set; } = "";
        public static string EmployeeId { get; set; } = "";
        public static string ProductionType { get; set; } = "";

        public static string Layer { get; set; } = "";

    }
}
