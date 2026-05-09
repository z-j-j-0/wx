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
    /// 行业机会
    /// </summary>
    public class IndustryOpportunity : BasePoco, IWorkflow
    {
        /// <summary>
        /// 机会名称
        /// </summary>
        [Display(Name = "机会名称")]
        [StringLength(255, ErrorMessage = "{0}长度不超过255")]
        public string Name { get; set; }
        /// <summary>
        /// 来源 （可下拉客户选择，可手填）
        /// </summary>
        [Display(Name = "来源")]
        [StringLength(255, ErrorMessage = "{0}长度不超过255")]
        public string Source { get; set; }
        /// <summary>
        /// 机会阶段
        /// </summary>
        [Display(Name = "机会阶段")]
        public ProjectStatic? Type { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        [Display(Name = "类型")]
        public ProjectTypes? Types { get; set; }
        /// <summary>
        /// 单位管理表
        /// </summary>
        [Display(Name = "单位名称")]
        public Guid? CompanyInfoId { get; set; }
        public CompanyInfo CompanyInfo { get; set; }
        /// <summary>
        /// 联系人
        /// </summary>
        [Display(Name = "联系人")]
        [StringLength(50, ErrorMessage = "{0}长度不超过50")]
        public string CompanyName { get; set; }
        /// <summary>
        /// 联系方式
        /// </summary>
        [Display(Name = "联系方式")]
        [StringLength(100, ErrorMessage = "{0}长度不超过100")]
        public string Phone { get; set; }

        /// <summary>
        /// 机会负责人
        /// </summary>
        [Display(Name = "机会负责人")]
        public Guid? UserId { get; set; }
        public FrameworkUser User { get; set; }

        /// <summary>
        /// 实际负责人
        /// </summary>
        [Display(Name = "实际负责人")]
        public Guid? Actual_UserId { get; set; }
        public FrameworkUser Actual_User { get; set; }

        /// <summary>
        /// 项目成员
        /// </summary>
        [Display(Name = "项目成员")]
        public string Members { get; set; }
        /// <summary>
        /// 预计开始时间,未来机会必填
        /// </summary>
        [Display(Name = "预计开始时间")]
        public DateTime? LastUpdated { get; set; }
        /// <summary>
        /// 概要
        /// </summary>
        [Display(Name = "概要")]
        public string Remark { get; set; }

        [Display(Name = "附件")]
        public List<IndustryOpportunityFile> Files { get; set; }
        /// <summary>
        /// 推进记录表
        /// </summary>
        [Display(Name = "推进记录表")]
        public List<IndustryOpportunityLog> Log { get; set; }

        /// <summary>
        /// 机会档级
        /// </summary>
        [Display(Name = "机会档级")]
        public CustomerRankType? IndustryType { get; set; }
    }
    /// <summary>
    /// 推进记录表
    /// </summary>
    public class IndustryOpportunityLog : BasePoco, IWorkflow
    {
        /// <summary>
        /// 所属名称
        /// </summary>
        [Display(Name = "所属名称")]
        public Guid IndustryOpportunityId { get; set; }
        public IndustryOpportunity IndustryOpportunity { get; set; }

        /// <summary>
        /// 推进主题
        /// </summary>
        [Display(Name = "推进主题")]
        [StringLength(100, ErrorMessage = "{0}长度不超过100")]
        public string RecordTheme { get; set; }
        /// <summary>
        /// 推进时间
        /// </summary>
        [Display(Name = "推进时间")]
        public DateTime? RecordTime { get; set; }
        /// <summary>
        /// 推进人
        /// </summary>
        [Display(Name = "推进人")]
        public Guid UserId { get; set; }
        public FrameworkUser User { get; set; }
        /// <summary>
        /// 达成效果
        /// </summary>
        [Display(Name = "达成效果")]
        public string Effect { get; set; }
        /// <summary>
        /// 完成反馈
        /// </summary>
        [Display(Name = "完成反馈")]
        public string FeedBack { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "概要")]
        public string Remark { get; set; }
        [Display(Name = "附件")]
        public List<IndustryOpportunityLogFile> LogFiles { get; set; }
        /// <summary>
        /// 是否已完成
        /// </summary>
        [Display(Name = "是否已完成")]
        public bool? isFlag { get; set; } = false;
    }
    public enum ProjectTypes
    {
        /// <summary>
        /// 商务机会
        /// </summary>
        [Display(Name = "商务机会")]
        Business = 0,
        /// <summary>
        /// 行业机会
        /// </summary>
        [Display(Name = "行业机会")]
        Industry = 1,
    }
    public enum ProjectStatic
    {
        /// <summary>
        /// 待调查：刚刚获得机会，需要进一步了解
        /// </summary>
        [Display(Name = "待调查")]
        Objective = 0,
        /// <summary>
        /// 可争取：项目在方案阶段
        /// </summary>
        [Display(Name = "可争取")]
        FollowUp = 1,
        /// <summary>
        /// 可跟进：方案递交成功，有机会
        /// </summary>
        [Display(Name = "可跟进")]
        Landing = 2,
        /// <summary>
        /// 可落地：机会比较大，方案已选我们的
        /// </summary>
        [Display(Name = "可落地")]
        Execute = 3,
        /// <summary>
        /// 无效机会：不适合我们、或我们无机会
        /// </summary>
        [Display(Name = "无效机会")]
        Operation = 4,
        /// <summary>
        /// 未来机会：暂时没有预算，未来可能会做（有个必填字段，预计开始时间（前三个月提醒）））
        /// </summary>
        [Display(Name = "未来机会")]
        End = 5,
        /// <summary>
        /// 已落地
        /// </summary>
        [Display(Name = "已落地")]
        Landed = 6,
    }

    public class IndustryOpportunityFile : SubFile
    {
        public Guid IndustryOpportunityId { get; set; }
        public IndustryOpportunity IndustryOpportunity { get; set; }
    }
    public class IndustryOpportunityLogFile : SubFile
    {
        public Guid IndustryOpportunityLogId { get; set; }
        public IndustryOpportunityLog IndustryOpportunityLog { get; set; }
    }
}
