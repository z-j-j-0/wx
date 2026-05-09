
using Zlink.Model.Company;
using System;


namespace Zlink.ViewModel.Company.CustomerTableVMs
{
    public partial class CustomerTableTemplateVM : BaseTemplateVM
    {
        public ExcelPropety CompanyInfo_Excel = ExcelPropety.CreateProperty<CustomerTable>(x => x.CompanyInfoId);
        [Display(Name = "联系人")]
        public ExcelPropety Name_Excel = ExcelPropety.CreateProperty<CustomerTable>(x => x.Name);
        [Display(Name = "联系方式")]
        public ExcelPropety Phone_Excel = ExcelPropety.CreateProperty<CustomerTable>(x => x.Phone);
        [Display(Name = "所在部门")]
        public ExcelPropety Department_Excel = ExcelPropety.CreateProperty<CustomerTable>(x => x.Department);
        [Display(Name = "职位")]
        public ExcelPropety Position_Excel = ExcelPropety.CreateProperty<CustomerTable>(x => x.Position);
        [Display(Name = "客户档案")]
        public ExcelPropety Customer_level_Excel = ExcelPropety.CreateProperty<CustomerTable>(x => x.Customer_level);
        [Display(Name = "客户档级")]
        public ExcelPropety CustomersType_Excel = ExcelPropety.CreateProperty<CustomerTable>(x => x.CustomersType);
        [Display(Name = "备注")]
        public ExcelPropety Remark_Excel = ExcelPropety.CreateProperty<CustomerTable>(x => x.Remark);

	    protected override void InitVM()
        {
            CompanyInfo_Excel.DataType = ColumnDataType.ComboBox;
            CompanyInfo_Excel.ListItems = DC.Set<CompanyInfo>().GetSelectListItems(Wtm, y => y.Name);
        }

    }

    public class CustomerTableImportVM : BaseImportVM<CustomerTableTemplateVM, CustomerTable>
    {

    }

}
