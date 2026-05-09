
using Zlink.Model;
using WalkingTec.Mvvm.Core;
using System;


namespace Zlink.ViewModel.demo.WorkflowDemoVMs
{
    public partial class WorkflowDemoTemplateVM : BaseTemplateVM
    {
        public ExcelPropety UserGroup_Excel = ExcelPropety.CreateProperty<WorkflowDemo>(x => x.UserGroupId);
        [Display(Name = "姓名")]
        public ExcelPropety UserName_Excel = ExcelPropety.CreateProperty<WorkflowDemo>(x => x.UserName);
        [Display(Name = "手机号码")]
        public ExcelPropety Phone_Excel = ExcelPropety.CreateProperty<WorkflowDemo>(x => x.Phone);
        [Display(Name = "请假天数")]
        public ExcelPropety Days_Excel = ExcelPropety.CreateProperty<WorkflowDemo>(x => x.Days);
        [Display(Name = "原因")]
        public ExcelPropety Reason_Excel = ExcelPropety.CreateProperty<WorkflowDemo>(x => x.Reason);
        [Display(Name = "租户")]
        public ExcelPropety TenantCode_Excel = ExcelPropety.CreateProperty<WorkflowDemo>(x => x.TenantCode);

	    protected override void InitVM()
        {
            UserGroup_Excel.DataType = ColumnDataType.ComboBox;
            UserGroup_Excel.ListItems = DC.Set<FrameworkGroup>().GetSelectListItems(Wtm, y => y.GroupName);
        }

    }

    public class WorkflowDemoImportVM : BaseImportVM<WorkflowDemoTemplateVM, WorkflowDemo>
    {

    }

}
