using System;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model.Accounts
{
    /// <summary>
    /// 第三方授权
    /// </summary>
    public class Oauth : BasePoco,ITenant
    {
        public static readonly string WxApp = "memberWxapp";
        public static readonly string WxMp = "WxMp";
        [Display(Name = "来源")]
        [StringLength(200)]
        public string Source { get; set; }
        [Display(Name = "外部id")]
        [StringLength(500)]
        public string OpenId { get; set; }

        [Display(Name = "绑定的用户")]
        public Guid TargetUserId { get; set; }
        public virtual FrameworkUserBase TargetUser { get; set; }
        public string Params { get; set; }
        [Display(Name = "租户")]
        [StringLength(1000)]
        public string TenantCode { get; set; }
    }
}
