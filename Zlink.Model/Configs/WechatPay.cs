using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zlink.Model.Configs
{
    public class WechatPay
    {
        [Display(Name = "微信商户号")]
        public string WxMchId { get; set; }
        [Display(Name = "微信支付密钥")]
        public string WxPayKey { get; set; }
        [Display(Name = "微信支付证书路径")]
        public string WxPaySSLCertPath { get; set; }
        [Display(Name = "微信支付证书密码")]
        public string WxPaySSlCertPassword { get; set; }
    }
}
