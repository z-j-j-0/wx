
using Zlink.Model.Company;
using Zlink.Model.Account;
using System;


namespace Zlink.ViewModel.Company.VisitsTableVMs
{
    public partial class VisitsTableTemplateVM : BaseTemplateVM
    {
        public ExcelPropety CustomerTable_Excel = ExcelPropety.CreateProperty<VisitsTable>(x => x.CustomerTableId);
        public ExcelPropety User_Excel = ExcelPropety.CreateProperty<VisitsTable>(x => x.UserId);
        [Display(Name = "拜访日期")]
        public ExcelPropety VisitDate_Excel = ExcelPropety.CreateProperty<VisitsTable>(x => x.VisitDate);
        [Display(Name = "拜访地址")]
        public ExcelPropety Address_Excel = ExcelPropety.CreateProperty<VisitsTable>(x => x.Address);
        [Display(Name = "拜访主题")]
        public ExcelPropety Visit_Theme_Excel = ExcelPropety.CreateProperty<VisitsTable>(x => x.Visit_Theme);
        public ExcelPropety Actual_User_Excel = ExcelPropety.CreateProperty<VisitsTable>(x => x.Actual_UserId);
        [Display(Name = "实际拜访日期")]
        public ExcelPropety Actual_VisitDate_Excel = ExcelPropety.CreateProperty<VisitsTable>(x => x.Actual_VisitDate);
        [Display(Name = "拜访反馈")]
        public ExcelPropety FeedBack_Excel = ExcelPropety.CreateProperty<VisitsTable>(x => x.FeedBack);
        [Display(Name = "下次拜访日期")]
        public ExcelPropety Next_Visit_Excel = ExcelPropety.CreateProperty<VisitsTable>(x => x.Next_Visit);
        [Display(Name = "拜访备注")]
        public ExcelPropety Remark_Excel = ExcelPropety.CreateProperty<VisitsTable>(x => x.Remark);
        [Display(Name = "拜访已提醒")]
        public ExcelPropety Flang_Excel = ExcelPropety.CreateProperty<VisitsTable>(x => x.Flang);

	    protected override void InitVM()
        {
            CustomerTable_Excel.DataType = ColumnDataType.ComboBox;
            CustomerTable_Excel.ListItems = DC.Set<CustomerTable>().GetSelectListItems(Wtm, y => y.Name);
            User_Excel.DataType = ColumnDataType.ComboBox;
            User_Excel.ListItems = DC.Set<FrameworkUser>().GetSelectListItems(Wtm, y => y.Name);
            Actual_User_Excel.DataType = ColumnDataType.ComboBox;
            Actual_User_Excel.ListItems = DC.Set<FrameworkUser>().GetSelectListItems(Wtm, y => y.Name);
        }

    }

    public class VisitsTableImportVM : BaseImportVM<VisitsTableTemplateVM, VisitsTable>
    {

    }

}
