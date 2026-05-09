using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model.Payment
{

    public class PaymentLog : BasePoco,ITenant
    {
        [Display(Name = "流水号")]
        [MaxLength(64,ErrorMessage ="{0}长度不能超过64")]
        public string SerialNo { get; set; }
        [Display(Name = "交易金额")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        [Display(Name = "原始金额")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal OriginalAmount { get; set; }
        [Display(Name = "优惠金额")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }
        [Display(Name = "是否成功")]
        public bool Success { get; set; }
        [Display(Name = "记录ID")]
        public string TargetId { get; set; }
        [Display(Name = "记录类型")]
        public string LogType { get; set; }
        [Display(Name = "交易发起的报文")]
        public string RawReq { get; set; }
        /// <summary>
        /// 第三方平台的交易号
        /// </summary>
        [Display(Name = "交易号")]
        public string TradeNo { get; set; }
        [Display(Name = "付款时间")]
        public DateTime? PayedTime { get; set; }
        [Display(Name = "回调的报文")]
        public string CallBackRaw { get; set; }
        [Display(Name = "支付接口")]
        public string ApiName { get; set; }
        [Display(Name = "备注")]
        public string Remark { get; set; }
        [Display(Name = "参数")]
        public string Paramters { get; set; }
        public static List<KV> AllLogTypes = new List<KV>
        {
          

        };
        [Display(Name = "支付渠道")]
        public string PaymentMethod { get; set; }
        public static string GetLogTypeName(string key)
        {
            return AllLogTypes.FirstOrDefault(x => x.Key.Equals(key))?.Value ?? key.Split(".").Last();
        }
        [Display(Name = "租户")]
        [StringLength(1000)]
        public string TenantCode { get; set; }
    }
}
