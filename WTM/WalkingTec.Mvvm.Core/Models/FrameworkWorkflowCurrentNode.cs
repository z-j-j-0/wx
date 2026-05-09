using System.ComponentModel.DataAnnotations;

namespace WalkingTec.Mvvm.Core.Models
{
    /// <summary>
    /// 用于记录回撤节点
    /// </summary>
    public class FrameworkWorkflowCurrentNode : BasePoco, ITenant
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
        [Display(Name = "_Admin.Tenant")]
        [StringLength(50)]
        public string TenantCode { get ; set ; }
        /// <summary>
        /// 对象id
        /// </summary>
        [StringLength(100)]
        public string ContentId { get; set; }
        /// <summary>
        /// 提交的人
        /// </summary>
        [StringLength(100)]
        public string Submitter { get; set; }
        /// <summary>
        /// 对象类型
        /// </summary>
        [StringLength(450)]
        public string ContentType { get; set; }
        /// <summary>
        /// 操作的方法，OnExecute 回到上一个；OnResume 回到这个的执行之前
        /// </summary>
        [StringLength(100)]
        public string Method { get; set; }
    }
}
