
using Zlink.Model.Contents;
using System;


namespace Zlink.ViewModel.content.ContentVMs
{
    public partial class ContentTemplateVM : BaseTemplateVM
    {
        [Display(Name = "标题")]
        public ExcelPropety Title_Excel = ExcelPropety.CreateProperty<Content>(x => x.Title);
        [Display(Name = "副标题")]
        public ExcelPropety SubTitle_Excel = ExcelPropety.CreateProperty<Content>(x => x.SubTitle);
        [Display(Name = "简述")]
        public ExcelPropety Intro_Excel = ExcelPropety.CreateProperty<Content>(x => x.Intro);
        [Display(Name = "内容")]
        public ExcelPropety Contents_Excel = ExcelPropety.CreateProperty<Content>(x => x.Contents);
        [Display(Name = "类别")]
        public ExcelPropety Cat_Excel = ExcelPropety.CreateProperty<Content>(x => x.CatId);
        [Display(Name = "已发布")]
        public ExcelPropety Published_Excel = ExcelPropety.CreateProperty<Content>(x => x.Published);
        [Display(Name = "排序")]
        public ExcelPropety SortOrder_Excel = ExcelPropety.CreateProperty<Content>(x => x.SortOrder);
        [Display(Name = "置顶")]
        public ExcelPropety OnTop_Excel = ExcelPropety.CreateProperty<Content>(x => x.OnTop);
        [Display(Name = "首页展示")]
        public ExcelPropety OnHoePage_Excel = ExcelPropety.CreateProperty<Content>(x => x.OnHoePage);
        [Display(Name = "浏览量")]
        public ExcelPropety View_Excel = ExcelPropety.CreateProperty<Content>(x => x.View);
        [Display(Name = "来源")]
        public ExcelPropety ContentFrom_Excel = ExcelPropety.CreateProperty<Content>(x => x.ContentFrom);
        [Display(Name = "编辑人")]
        public ExcelPropety Editor_Excel = ExcelPropety.CreateProperty<Content>(x => x.Editor);
        [Display(Name = "发布时间")]
        public ExcelPropety PublishedTime_Excel = ExcelPropety.CreateProperty<Content>(x => x.PublishedTime);
        [Display(Name = "租户")]
        public ExcelPropety TenantCode_Excel = ExcelPropety.CreateProperty<Content>(x => x.TenantCode);

	    protected override void InitVM()
        {
            Cat_Excel.DataType = ColumnDataType.ComboBox;
            Cat_Excel.ListItems = DC.Set<ContentCategory>().GetSelectListItems(Wtm, y => y.Name);
        }

    }

    public class ContentImportVM : BaseImportVM<ContentTemplateVM, Content>
    {

    }

}
