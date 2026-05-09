
using Zlink.Model.Company;
using System;


namespace Zlink.ViewModel.Company.IndustryOpportunityLogVMs
{
    public partial class IndustryOpportunityLogTemplateVM : BaseTemplateVM
    {
        public ExcelPropety IndustryOpportunity_Excel = ExcelPropety.CreateProperty<IndustryOpportunityLog>(x => x.IndustryOpportunityId);
        [Display(Name = "备注")]
        public ExcelPropety Remark_Excel = ExcelPropety.CreateProperty<IndustryOpportunityLog>(x => x.Remark);

	    protected override void InitVM()
        {
            IndustryOpportunity_Excel.DataType = ColumnDataType.ComboBox;
            IndustryOpportunity_Excel.ListItems = DC.Set<IndustryOpportunity>().GetSelectListItems(Wtm, y => y.Name);
        }

    }

    public class IndustryOpportunityLogImportVM : BaseImportVM<IndustryOpportunityLogTemplateVM, IndustryOpportunityLog>
    {

    }

}
