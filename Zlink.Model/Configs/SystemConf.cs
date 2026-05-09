using System.ComponentModel.DataAnnotations;

namespace Zlink.Model.Configs
{
    public class SystemConf
    {
        [Display(Name = "后台地图key")]
        public string BackEndQMapKey { get; set; }

        [Display(Name = "阿里短信Id")]
        public string AliAccessKeyId { get; set; }
        [Display(Name = "阿里短信密钥")]
        public string AliAccessKeySecret { get; set; }
        [Display(Name = "阿里短信签名")]
        public string AliSignName { get; set; }
        [Display(Name = "验证码短信模板")]
        public string AliVCodeTemplateCode { get; set; }

        /// <summary>
        /// 开启之后当检测到弱口令则要求用户修改密码才可以继续使用。
        /// </summary>
        [Display(Name = "开启弱口令强制修改")]
        public bool WeakPwdCheck { get; set; } = false;
        /// <summary>
        /// 开启重复登录检测之后，同一个账号只运行在一处地方登录
        /// </summary>
        [Display(Name = "开启重复登录检测")]
        public bool DuplicateLoginCheck { get; set; }=false;
    }
}
