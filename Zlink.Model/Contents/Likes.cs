using System;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using Zlink.Model.Account;

namespace Zlink.Model.Contents
{
    /// <summary>
    /// 点赞
    /// </summary>
    public class Likes : BasePoco,ITenant
    {
        /// <summary>
        /// 点赞的对象
        /// </summary>
        public Guid TargetId { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public string TargetType { get; set; }
        public Guid UserId { get; set; }
        public FrameworkUser User { get; set; }
        public Guid? UserAvatarId { get; set; }
        [Display(Name = "租户")]
        [StringLength(1000)]
        public string TenantCode { get; set; }
    }
}
