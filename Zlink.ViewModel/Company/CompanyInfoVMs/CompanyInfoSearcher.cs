
using Zlink.Model.Company;
using System;


namespace Zlink.ViewModel.Company.CompanyInfoVMs
{
    public partial class CompanyInfoSearcher : BaseSearcher
    {
        [Display(Name = "名称")]
        public String Name { get; set; }
        [Display(Name = "地址")]
        public String Address { get; set; }
        [Display(Name = "类型")]
        public CustomerType? Type { get; set; }

        protected override void InitVM()
        {
        }

    }
}
