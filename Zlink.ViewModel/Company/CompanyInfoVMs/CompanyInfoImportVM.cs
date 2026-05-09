
using Zlink.Model.Company;
using System;


namespace Zlink.ViewModel.Company.CompanyInfoVMs
{
    public partial class CompanyInfoTemplateVM : BaseTemplateVM
    {
        [Display(Name = "名称")]
        public ExcelPropety Name_Excel = ExcelPropety.CreateProperty<CompanyInfo>(x => x.Name);
        [Display(Name = "地址")]
        public ExcelPropety Address_Excel = ExcelPropety.CreateProperty<CompanyInfo>(x => x.Address);
        [Display(Name = "类型")]
        public ExcelPropety Type_Excel = ExcelPropety.CreateProperty<CompanyInfo>(x => x.Type);

	    protected override void InitVM()
        {
        }

    }

    public class CompanyInfoImportVM : BaseImportVM<CompanyInfoTemplateVM, CompanyInfo>
    {

    }

}
