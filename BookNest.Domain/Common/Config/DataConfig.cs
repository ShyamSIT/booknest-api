using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookNest.Domain.Common.Config
{
    public class DataConfig
    {
        public string? DefaultConnection { get; set; }
        public string? DateTimeFormat { get; set; }
        public string? DateFormat { get; set; }
        public string? DateTimeFormatServerSide { get; set; }
        public string? DateFormatServerSide { get; set; }
        public string? FilePath { get; set; }
        public int OTPExpiryMinute { get; set; }
        public string? AppUrl { get; set; }
    }
}
