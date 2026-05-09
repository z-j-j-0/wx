using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model
{
    /// <summary>
    /// 审批流程演示测试
    /// </summary>
    public class WorkflowDemo : BasePoco,ITenant, IWorkflow, IUserGroup
    {

        public Guid UserGroupId { get; set; }
        public FrameworkGroup UserGroup { get; set; }
        [Display(Name ="姓名")]
        public string UserName { get; set; }
        [Display(Name ="手机号码")]
        public string Phone { get; set; }
        [Display(Name ="请假天数")]
        public int Days { get; set; }
        [Display(Name ="原因")]
        public string Reason { get; set; }
        //[Display(Name ="当前的审核节点名称")]
        //public string NodeName { get; set; }
        [Display(Name = "租户")]
        [StringLength(1000)]
        public string TenantCode { get; set; }
    }
}
