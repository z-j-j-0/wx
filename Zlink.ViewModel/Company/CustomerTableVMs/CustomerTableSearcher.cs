
using Zlink.Model.Company;
using System;


namespace Zlink.ViewModel.Company.CustomerTableVMs
{
    public partial class CustomerTableSearcher : BaseSearcher
    {
        public List<ComboSelectListItem> AllCompanyInfos { get; set; }
        [Display(Name = "单位名称")]
        public Guid? CompanyInfoId { get; set; }
        [Display(Name = "联系人")]
        public String Name { get; set; }
        [Display(Name = "职位")]
        public String Position { get; set; }
        /// <summary>
        /// 首页待拜访的标志
        /// </summary>
        public bool? Today { get; set; }
        /// <summary>
        /// 客户来源
        /// </summary>
        [Display(Name = "客户来源")]
        public Guid? UserId { get; set; }

        protected override void InitVM()
        {
            AllCompanyInfos = DC.Set<CompanyInfo>().GetSelectListItems(Wtm, y => y.Name);
        }

    }
}
