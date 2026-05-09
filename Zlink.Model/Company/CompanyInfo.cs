using System;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model.Company
{
    /// <summary>
    /// 单位表
    /// </summary>
    public class CompanyInfo : BasePoco, IWorkflow
    {
        /// <summary>
        /// 单位名称
        /// </summary>
        [Display(Name = "单位名称")]
        [StringLength(255, ErrorMessage = "{0}长度不超过255")]
        public string Name { get; set; }
        /// <summary>
        /// 单位地址
        /// </summary>
        [Display(Name = "地址")]
        [StringLength(255, ErrorMessage = "{0}长度不超过255")]
        public string Address { get; set; }
        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "类型")]
        public CustomerType Type { get; set; }
    }
}
