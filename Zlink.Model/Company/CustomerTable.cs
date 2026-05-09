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
    /// 客户管理表
    /// </summary>
    public class CustomerTable : BasePoco,IWorkflow
    {
        /// <summary>
        /// 单位管理表
        /// </summary>
        [Display(Name = "单位名称")]
        public Guid CompanyInfoId { get; set; }
        public CompanyInfo CompanyInfo { get; set; }
        /// <summary>
        /// 联系人
        /// </summary>
        [Display(Name = "联系人")]
        [StringLength(50, ErrorMessage = "{0}长度不超过50")]
        public string Name { get; set; }
        /// <summary>
        /// 联系方式
        /// </summary>
        [Display(Name = "联系方式")]
        [StringLength(100, ErrorMessage = "{0}长度不超过100")]
        public string Phone { get; set; }
        /// <summary>
        /// 所在部门
        /// </summary>
        [Display(Name = "所在部门")]
        [StringLength(100, ErrorMessage = "{0}长度不超过100")]
        public string Department { get; set; }
        /// <summary>
        /// 职位
        /// </summary>
        [Display(Name = "职位")]
        [StringLength(200, ErrorMessage = "{0}长度不超过200")]
        public string Position { get; set; }
        /// <summary>
        /// 客户档案
        /// </summary>
        [Display(Name = "客户档案")]
        public string Customer_level { get; set; }
        /// <summary>
        /// 客户档级
        /// </summary>
        [Display(Name = "客户档级")]
        public CustomerRankType CustomersType { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remark { get; set; }
        ///// <summary>
        ///// 附件
        ///// </summary>
        //[Display(Name = "附件")]
        //public List<CustomerTableFile> Files { get; set; }
        /// <summary>
        /// 拜访记录表
        /// </summary>
        [Display(Name = "拜访记录表")]
        public List<VisitsTable> VisitsTableLog { get; set; }
        /// <summary>
        /// 客户来源
        /// </summary>
        [Display(Name = "客户来源")]
        public Guid? UserId { get; set; }
        public FrameworkUser User { get; set; }
    }
    //public class CustomerTableFile : SubFile
    //{
    //    public Guid CustomerTableId { get; set; }
    //    public CustomerTable CustomerTable { get; set; }
    //}
    public enum CustomerType
    {
        /// <summary>
        /// 个人
        /// </summary>
        [Display(Name = "个人")]
        Personage = 0,
        /// <summary>
        /// 企业
        /// </summary>
        [Display(Name = "企业")]
        Company = 1,
        /// <summary>
        /// 银行
        /// </summary>
        [Display(Name = "银行")]
        Bank = 2,
        /// <summary>
        /// 国有企业
        /// </summary>
        [Display(Name = "国有企业")]
        State = 3,
        /// <summary>
        /// 政府
        /// </summary>
        [Display(Name = "政府")]
        Government = 4,
        /// <summary>
        /// 学校
        /// </summary>
        [Display(Name = "学校")]
        School = 5,
    }
    public enum CustomerRankType
    {
        /// <summary>
        /// A档
        /// </summary>
        [Display(Name = "1档")]
        One = 0,
        /// <summary>
        /// B档
        /// </summary>
        [Display(Name = "2档")]
        Two = 1,
        /// <summary>
        /// C档
        /// </summary>
        [Display(Name = "3档")]
        Three = 2,
        /// <summary>
        /// D档
        /// </summary>
        [Display(Name = "4档")]
        Four = 3,
    }
}
