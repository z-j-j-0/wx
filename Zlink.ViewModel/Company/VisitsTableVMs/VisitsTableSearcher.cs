
using Zlink.Model.Company;
using System;
using Zlink.Model.Account;


namespace Zlink.ViewModel.Company.VisitsTableVMs
{
    public partial class VisitsTableSearcher : BaseSearcher
    {
        public List<ComboSelectListItem> AllCustomerTables { get; set; }
        /// <summary>
        /// 客户
        /// </summary>
        [Display(Name = "客户")]
        public Guid? CustomerTableId { get; set; }
        [Display(Name = "拜访日期")]
        public DateRange VisitDate { get; set; }
        [Display(Name = "拜访主题")]
        public String Visit_Theme { get; set; }
        public List<ComboSelectListItem> AllActual_Users { get; set; }
        /// <summary>
        /// 拜访人
        /// </summary>
        [Display(Name = "拜访人")]
        public Guid? Actual_UserId { get; set; }
        [Display(Name = "实际拜访日期")]
        public DateRange Actual_VisitDate { get; set; }
        /// <summary>
        /// 首页待拜访的标志
        /// </summary>
        public bool? Today { get; set; }

        protected override void InitVM()
        {
            AllCustomerTables = DC.Set<CustomerTable>().GetSelectListItems(Wtm, y => y.Name);
            AllActual_Users = DC.Set<FrameworkUser>().GetSelectListItems(Wtm, y => y.Name);
        }

    }
}
