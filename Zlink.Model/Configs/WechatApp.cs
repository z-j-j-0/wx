using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zlink.Model.Configs
{
    public class WechatApp
    {
        [Display(Name = "小程序appid")]
        public string WxAppid { get; set; }
        [Display(Name = "小程序密钥")]
        public string WxSecret { get; set; }
        [Display(Name = "小程序售票设置")]
        public Guid? WxappSaler { get; set; }
        [Display(Name = "小程序企业信息Url")]
        public string WxAboutUrl { get; set; }
        [Display(Name = "小程序使用帮助url")]
        public string WxHelpUrl { get; set; }
    }
}
