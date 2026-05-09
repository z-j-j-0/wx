using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model.Company
{
    /// <summary>
    /// 项目管理表
    /// </summary>
    public class ProjectManagMent : BasePoco, IWorkflow
    {
        /// <summary>
        /// 项目名称
        /// </summary>
        [Display(Name = "项目名称")]
        [StringLength(255, ErrorMessage = "{0}长度不超过255")]
        public string Name { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remark { get; set; }

        /// <summary>
        /// 信息提交人
        /// </summary>
        [Display(Name = "信息提交人")]
        [StringLength(255, ErrorMessage = "{0}长度不超过255")]
        public string Submitter { get; set; }
        /// <summary>
        /// 项目负责人
        /// </summary>
        [Display(Name = "项目负责人")]
        [StringLength(255, ErrorMessage = "{0}长度不超过255")]
        public string CarryOutLeader { get; set; }
        /// <summary>
        /// 实施负责人
        /// </summary>
        [Display(Name = "实施负责人")]
        [StringLength(255, ErrorMessage = "{0}长度不超过255")]
        public string ProjectLeader { get; set; }
        /// <summary>
        /// 客户名称(从已有客户列表中选择，没有则由技术部新建)
        /// </summary>
        public CustomerTable CustomerTable { get; set; }
        public Guid CustomerTableId { get; set; }
        /// <summary>
        /// 客户具体负表部门级
        /// </summary>
        [Display(Name = "客户具体负表部门级")]
        [StringLength(255, ErrorMessage = "{0}长度不超过255")]
        public string CustomerDepartment { get; set; }
        /// <summary>
        /// 客户负责人
        /// </summary>
        [Display(Name = "客户负责人")]
        [StringLength(255, ErrorMessage = "{0}长度不超过255")]
        public string CustomerName { get; set; }
        /// <summary>
        /// 项目概况
        /// </summary>
        [Display(Name = "项目概况")]
        public string ProjectProfile { get; set; }
        /// <summary>
        /// 存在和需协调的问题
        /// </summary>
        [Display(Name = "存在和需协调的问题")]
        public string Problem { get; set; }
        /// <summary>
        /// 项目状态
        /// </summary>
        [Display(Name = "项目状态")]
        public ProjectState State { get; set; }
        /// <summary>
        /// 项目类型
        /// </summary>
        [Display(Name = "项目类型")]
        public ProjectType Type { get; set; }

        /// <summary>
        /// 项目来源
        /// </summary>
        [Display(Name = "项目来源")]
        public string ProjectSource { get; set; }
        /// <summary>
        /// 合同金额
        /// </summary>
        [Display(Name = "合同金额")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ProjectAmount { get; set; }
        /// <summary>
        /// 合同开始时间
        /// </summary>
        [Display(Name = "合同开始时间")]
        public DateTime StartDate { get; set; }
        /// <summary>
        /// 合同结束时间
        /// </summary>
        [Display(Name = "合同结束时间")]
        public DateTime EndDate { get; set; }
        /// <summary>
        /// 运维/质保期到期日期
        /// </summary>
        [Display(Name = "运维/质保期到期日期")]
        public DateTime GuaranteeDate { get; set; }
        /// <summary>
        /// 质保金金额
        /// </summary>
        [Display(Name = "质保金金额")]
        public DateTime GuaranteeAmount { get; set; }
        /// <summary>
        /// 记录跟踪表
        /// </summary>
        [Display(Name = "记录跟踪表")]
        public List<ProjectManagMentLog> projectManagMentLogs { get; set; }
    }
    /// <summary>
    /// 记录跟踪表
    /// </summary>
    public class ProjectManagMentLog : BasePoco, IWorkflow
    {
        public Guid ProjectManagMentId { get; set; }
        public ProjectManagMent ProjectManagMent { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        [Display(Name = "日期")]
        public DateTime Date { get; set; }
        /// <summary>
        /// 跟进人
        /// </summary>
        [Display(Name = "跟进人")]
        [StringLength(100, ErrorMessage = "{0}长度不超过100")]
        public string Name { get; set; }
        /// <summary>
        /// 项目跟进情况
        /// </summary>
        [Display(Name = "项目跟进情况")]
        public string Condition { get; set; }
        /// <summary>
        /// 存在和需要协调的问题
        /// </summary>
        [Display(Name = "存在和需要协调的问题")]
        public string Problem { get; set; }
        /// <summary>
        /// 抄送人
        /// </summary>
        [Display(Name = "抄送人")]
        [StringLength(255, ErrorMessage = "{0}长度不超过255")]
        public string SendPeople { get; set; }
        /// <summary>
        /// 所属项目状态
        /// </summary>
        [Display(Name = "所属项目状态")]
        [StringLength(100, ErrorMessage = "{0}长度不超过100")]
        public string Status { get; set; }

    }
    /// <summary>
    /// 项目状态
    /// </summary>
    public enum ProjectState
    {
        /// <summary>
        /// 项目信息
        /// </summary>
        [Display(Name = "项目信息")]
        Message = 0,
        /// <summary>
        /// 项目前期
        /// </summary>
        [Display(Name = "项目前期")]
        EarlierStage = 1,
        /// <summary>
        /// 项目落地
        /// </summary>
        [Display(Name = "项目落地")]
        Fall = 2,
        /// <summary>
        /// 项目招采
        /// </summary>
        [Display(Name = "项目招采")]
        Recruit = 3,
        /// <summary>
        /// 项目实施
        /// </summary>
        [Display(Name = "项目实施")]
        CarryOut = 4,
        /// <summary>
        /// 项目运维
        /// </summary>
        [Display(Name = "项目运维")]
        Operation = 5,
        /// <summary>
        /// 项目结束
        /// </summary>
        [Display(Name = "项目结束")]
        End = 6,
    }
    /// <summary>
    /// 项目类型，需不需要做成那种配置型讷？~，还是后期需要在做
    /// </summary>
    public enum ProjectType
    {

        /// <summary>
        /// 集成项目
        /// </summary>
        [Display(Name = "集成项目")]
        Integration = 0,
        /// <summary>
        /// 软件项目
        /// </summary>
        [Display(Name = "软件项目")]
        software = 1,
        /// <summary>
        /// 校企益邦
        /// </summary>
        [Display(Name = "校企益邦")]
        SchoolBeneFit = 2,
    }
}
