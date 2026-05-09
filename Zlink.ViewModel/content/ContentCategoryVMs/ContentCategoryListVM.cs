
using Zlink.Model.Contents;
using System;
using WalkingTec.Mvvm.Core;


namespace Zlink.ViewModel.content.ContentCategoryVMs
{
    public partial class ContentCategoryListVM : BasePagedListVM<ContentCategory_View, ContentCategorySearcher>
    {
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                this.MakeStandardAction("ContentCategory", GridActionStandardTypesEnum.Create, Localizer["Sys.Create"],"content", dialogWidth: 800),
                this.MakeStandardAction("ContentCategory", GridActionStandardTypesEnum.Edit, Localizer["Sys.Edit"], "content", dialogWidth: 800),
                this.MakeStandardAction("ContentCategory", GridActionStandardTypesEnum.Delete, Localizer["Sys.Delete"], "content", dialogWidth: 800),

            };
        }


        protected override IEnumerable<IGridColumn<ContentCategory_View>> InitGridHeader()
        {
            return new List<GridColumn<ContentCategory_View>>{
                this.MakeGridHeader(x => x.Name),
                this.MakeGridHeader(x => x.SortOrder),
                //this.MakeGridHeader(x => x.Path),
                this.MakeGridHeader(x => x.PictureId).SetFormat(PictureIdFormat),
                //this.MakeGridHeader(x => x.TenantCode),
                //this.MakeGridHeader(x => x.Name_view),
                this.MakeGridHeaderAction(width: 200)
            };
        }
        private List<ColumnFormatInfo> PictureIdFormat(ContentCategory_View entity, object val)
        {
            return new List<ColumnFormatInfo>
            {
                ColumnFormatInfo.MakeDownloadButton(ButtonTypesEnum.Button,entity.PictureId),
                ColumnFormatInfo.MakeViewButton(ButtonTypesEnum.Button,entity.PictureId,640,480),
            };
        }


        public override IOrderedQueryable<ContentCategory_View> GetSearchQuery()
        {
            var query = DC.Set<ContentCategory>()
                .Select(x => new ContentCategory_View
                {
				    ID = x.ID,
                    Name = x.Name,
                    SortOrder = x.SortOrder,
                    Path = x.Path,
                    PictureId = x.PictureId,
                    TenantCode = x.TenantCode,
                    ParentId=x.ParentId,
                    //Name_view = x.Parent.Name,
                })
                .OrderBy(x => x.ID);
            return query;
        }
        public override void AfterDoSearcher()
        {
            var topdata = EntityList.MakeTree(x => x.ID).FlatTree(x => x.ID);
            if (ControllerName.Contains("/api") == false)
            {
                topdata.ForEach((x) => { int l = x.GetLevel(); for (int i = 0; i < l; i++) { x.Name = "&nbsp;&nbsp;&nbsp;&nbsp;" + x.Name; } });
            }
            EntityList = topdata;

        }

    }

    public class ContentCategory_View : TreePoco<ContentCategory_View>
    {
        public string ParentName { get; set; }
        [Required(ErrorMessage = "{0}必填")]
        [Display(Name = "类目名称")]
        public string Name { get; set; }
        [Display(Name = "排序")]
        public int SortOrder { get; set; }
        [Display(Name = "路径")]
        public string Path { get; set; }
        [Display(Name = "封面")]
        public Guid? PictureId { get; set; }
        public virtual FileAttachment Picture { get; set; }
        public string TenantCode { get; set; }

    }
}
