using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataClass
{
    /// <summary>中转数据（静态类，单工位单线程使用）</summary>
    public static class MseUPdata
    {
        public static string carriercode { get; set; }
        public static string serialnumber { get; set; }
        public static string step { get; set; }
        public static string action { get; set; }
        public static string result { get; set; }
        public static string errorcode { get; set; }
        public static List<DataClass> classdata { get; set; }
    }

    public class DataClass
    {
        public string name { get; set; }
        public string value { get; set; } 
    }
}
