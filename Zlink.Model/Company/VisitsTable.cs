using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;
using Zlink.Model.Account;

namespace Zlink.Model.Company
{
    /// <summary>
    /// 拜访管理表
    /// </summary>
    public class VisitsTable : BasePoco, IWorkflow
    {
        /// <summary>
        /// 客户管理表
        /// </summary>
        [Display(Name = "客户")]
        public Guid CustomerTableId { get; set; }
        public CustomerTable CustomerTable { get; set; }
        /// <summary>
        /// 拜访人
        /// </summary>
        [Display(Name = "拜访人")]
        public Guid UserId { get; set; }
        public FrameworkUser User { get; set; }
        /// <summary>
        /// 拜访日期
        /// </summary>
        [Display(Name = "拜访日期")]
        public DateTime VisitDate {  get; set; }
        /// <summary>
        /// 拜访地址（默认单位地址）
        /// </summary>
        [Display(Name = "拜访地址")]
        [StringLength(200, ErrorMessage = "{0}长度不超过200")]
        public string Address { get; set; }
        /// <summary>
        /// 拜访主题
        /// </summary>
        [Display(Name = "拜访主题")]
        public string Visit_Theme { get; set; }
        /// <summary>
        /// 实际拜访人
        /// </summary>
        [Display(Name = "实际拜访人")]
        public Guid? Actual_UserId { get; set; }
        public FrameworkUser Actual_User { get; set; }
        /// <summary>
        /// 实际拜访日期
        /// </summary>
        [Display(Name = "实际拜访日期")]
        public DateTime? Actual_VisitDate { get; set; }
        /// <summary>
        /// 拜访反馈
        /// </summary>
        [Display(Name = "拜访反馈")]
        public string FeedBack { get; set; }
        /// <summary>
        /// 下次拜访日期
        /// </summary>
        [Display(Name = "下次拜访日期")]
        public DateTime? Next_Visit { get; set; }
        /// <summary>
        /// 拜访备注
        /// </summary>
        [Display(Name = "拜访备注")]
        public string Remark { get; set; }
        /// <summary>
        /// 拜访提醒
        /// </summary>
        [Display(Name = "拜访已提醒")]
        public bool? Flang { get; set; } = false;
        /// <summary>
        /// 是否完成
        /// </summary>
        [Display(Name = "是否已拜访")]
        public bool? isFlag { get; set; } = false;
    }
}
