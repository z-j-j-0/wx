
using Zlink.Model.Account;
using Zlink.Model.Company;


namespace Zlink.ViewModel.Company.IndustryOpportunityLogVMs
{
    public partial class IndustryOpportunityLogSearcher : BaseSearcher
    {
        /// <summary>
        /// 所属名称
        /// </summary>
        [Display(Name = "所属名称")]
        public Guid? IndustryOpportunityId { get; set; }
        public List<ComboSelectListItem> AllIndustryOpportunity { get; set; }

        /// <summary>
        /// 推进主题
        /// </summary>
        [Display(Name = "推进主题")]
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
        public Guid? UserId { get; set; }
        public List<ComboSelectListItem> AllUser { get; set; }
        protected override void InitVM()
        {
            AllIndustryOpportunity = DC.Set<IndustryOpportunity>().GetSelectListItems(Wtm, y => y.Name);
            AllUser = DC.Set<FrameworkUser>().GetSelectListItems(Wtm, y => y.Name);
        }

    }
}
