
using Zlink.Model.Company;
using System;


namespace Zlink.ViewModel.Company.CompanyInfoVMs
{
    public partial class CompanyInfoBatchVM : BaseBatchVM<CompanyInfo, CompanyInfo_BatchEdit>
    {
        public CompanyInfoBatchVM()
        {
            ListVM = new CompanyInfoListVM();
            LinkedVM = new CompanyInfo_BatchEdit();
        }

    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class CompanyInfo_BatchEdit : BaseVM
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
