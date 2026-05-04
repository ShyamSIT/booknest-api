using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookNest.Domain.Common.Config
{
    public class SmtpSetting
    {
        public string? EmailEnableSsl { get; set; }
        public string EmailHostName { get; set; } = string.Empty;
        public string? EmailPassword { get; set; }
        public string? EmailAppPassword { get; set; }
        public string? EmailPort { get; set; }
        public string? EmailUsername { get; set; }
        public string FromEmail { get; set; } = string.Empty;
        public string? FromName { get; set; }
    }
}
