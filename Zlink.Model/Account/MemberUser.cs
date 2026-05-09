using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WalkingTec.Mvvm.Core;
using Zlink.Model.Account;

namespace Zlink.Model.Accounts
{
    /// <summary>
    /// 前端会员用户
    /// </summary>
    [Table("FrameworkUsers")]
    public class MemberUser : FrameworkUserBase
    {
        //public MemberUser()
        //{
        //    //IsMaster = false;
        //}
        [ConcurrencyCheck]
        [Display(Name = "积分")]
        public int Points { get; set; }
        [Display(Name = "余额")]
        [ConcurrencyCheck]
        [Column(TypeName = "decimal(18,2)")]
        [DefaultValue(0)]
        public decimal Balance { get; set; }
        [Display(Name = "佣金")]
        [ConcurrencyCheck]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CommissionAmount { get; set; }
        [Display(Name = "赠金")]
        [ConcurrencyCheck]
        [Column(TypeName = "decimal(18,2)")]
        public decimal GiveBalance { get; set; }
        [NotMapped]
        public decimal TotalBanlance => Balance + GiveBalance;
        [Display(Name = "支付密码")]
        public string PayPassword { get; set; }
        [Display(Name = "昵称")]
        public string NickName { get; set; }
        [Display(Name = "注册来源")]
        public string Src { get; set; }
        [Display(Name = "推荐人")]
        public Guid? ParentId { get; set; }
    }
}
