
using Zlink.Model.Company;
using System;
using System.Numerics;
using Zlink.Model.Account;


namespace Zlink.ViewModel.Company.IndustryOpportunityVMs
{
    public partial class IndustryOpportunitySearcher : BaseSearcher
    {
        [Display(Name = "机会名称")]
        public String Name { get; set; }
        [Display(Name = "机会阶段")]
        public ProjectStatic? Type { get; set; }
        [Display(Name = "项目类型")]
        public ProjectTypes? Types { get; set; }
        /// <summary>
        /// 是否排序.true升序，false降序
        /// </summary>
        public bool? ASCDESC { get; set; }
        /// <summary>
        /// 机会负责人
        /// </summary>
        [Display(Name = "机会负责人")]
        public Guid? UserId { get; set; }
        public List<ComboSelectListItem> AllUserName { get; set; }
        /// <summary>
        /// 首页的为计划机会：1标识未计划,3未来机会,4待推进
        /// </summaryFlag
        public int? Flag { get; set; }
        protected override void InitVM()
        {
            AllUserName = DC.Set<FrameworkUser>().AsNoTracking()
                    .Select(x => new ComboSelectListItem
                    {
                        Value = x.ID.ToString(),
                        Text = x.Name,
                    }).ToList();
        }

    }
}