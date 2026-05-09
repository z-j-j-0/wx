using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zlink.Model.Configs
{
    public class SmtpConfig
    {
        public string Sender { get; set; }
        public string StmpServer { get; set; }
        public int StmpPort { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
