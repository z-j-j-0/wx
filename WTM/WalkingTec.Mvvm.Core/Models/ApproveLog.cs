using System.ComponentModel.DataAnnotations;

namespace WalkingTec.Mvvm.Core.Models
{
    /// <summary>
    /// 审核日志表
    /// </summary>
    public class ApproveLog: BasePoco,ITenant
    {
        /// <summary>
        /// 流程id
        /// </summary>
        [Required]
        [StringLength(50)]
        public string WorkflowId { get; set; }
        /// <summary>
        /// 流程名称
        /// </summary>
        public string WorkflowName { get; set; }
        /// <summary>
        /// 动作id
        /// </summary>
        [Required]
        [StringLength(50)]
        public string ActivityId { get; set; }

        [StringLength(200)]
        public string Action { get; set; }
        [Display(Name = "_Admin.Tenant")]
        [StringLength(50)]
        public string TenantCode { get; set; }
        /// <summary>
        /// 对象id
        /// </summary>
        [StringLength(100)]
        public string ContentId { get; set; }
        /// <summary>
        /// 对象类型
        /// </summary>
        [StringLength(450)]
        public string ContentType { get; set; }
        /// <summary>
        /// 提交的人
        /// </summary>
        [StringLength(100)]
        public string Submitter { get; set; }
        /// <summary>
        /// 审核的备注信息
        /// </summary>
        public string Remark { get; set; }
        [StringLength(500)]
        public string DisplayName { get;  set; }
    }
}
