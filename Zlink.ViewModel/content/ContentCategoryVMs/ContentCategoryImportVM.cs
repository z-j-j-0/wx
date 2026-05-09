
using Zlink.Model.Contents;
using System;


namespace Zlink.ViewModel.content.ContentCategoryVMs
{
    public partial class ContentCategoryTemplateVM : BaseTemplateVM
    {
        [Display(Name = "类目名称")]
        public ExcelPropety Name_Excel = ExcelPropety.CreateProperty<ContentCategory>(x => x.Name);
        [Display(Name = "排序")]
        public ExcelPropety SortOrder_Excel = ExcelPropety.CreateProperty<ContentCategory>(x => x.SortOrder);
        [Display(Name = "路径")]
        public ExcelPropety Path_Excel = ExcelPropety.CreateProperty<ContentCategory>(x => x.Path);
        public ExcelPropety TenantCode_Excel = ExcelPropety.CreateProperty<ContentCategory>(x => x.TenantCode);
        [Display(Name = "_Admin.Parent")]
        public ExcelPropety Parent_Excel = ExcelPropety.CreateProperty<ContentCategory>(x => x.ParentId);

	    protected override void InitVM()
        {
            Parent_Excel.DataType = ColumnDataType.ComboBox;
            Parent_Excel.ListItems = DC.Set<ContentCategory>().GetSelectListItems(Wtm, y => y.Name);
        }

    }

    public class ContentCategoryImportVM : BaseImportVM<ContentCategoryTemplateVM, ContentCategory>
    {

    }

}
