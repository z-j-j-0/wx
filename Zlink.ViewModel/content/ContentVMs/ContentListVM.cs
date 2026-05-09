
using Zlink.Model.Contents;
using System;
using WalkingTec.Mvvm.Core;


namespace Zlink.ViewModel.content.ContentVMs
{
    public partial class ContentListVM : BasePagedListVM<Content_View, ContentSearcher>
    {
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                this.MakeStandardAction("Content", GridActionStandardTypesEnum.Create, Localizer["Sys.Create"],"content", dialogWidth: 800),
                this.MakeStandardAction("Content", GridActionStandardTypesEnum.Edit, Localizer["Sys.Edit"], "content", dialogWidth: 800),
                this.MakeStandardAction("Content", GridActionStandardTypesEnum.Delete, Localizer["Sys.Delete"], "content", dialogWidth: 800),
                this.MakeStandardAction("Content", GridActionStandardTypesEnum.Details, Localizer["Sys.Details"], "content", dialogWidth: 800),
                this.MakeStandardAction("Content", GridActionStandardTypesEnum.BatchEdit, Localizer["Sys.BatchEdit"], "content", dialogWidth: 800),
                this.MakeStandardAction("Content", GridActionStandardTypesEnum.BatchDelete, Localizer["Sys.BatchDelete"], "content", dialogWidth: 800),
                this.MakeStandardAction("Content", GridActionStandardTypesEnum.Import, Localizer["Sys.Import"], "content", dialogWidth: 800),
                this.MakeStandardAction("Content", GridActionStandardTypesEnum.ExportExcel, Localizer["Sys.Export"], "content"),
            };
        }


        protected override IEnumerable<IGridColumn<Content_View>> InitGridHeader()
        {
            return new List<GridColumn<Content_View>>{
                this.MakeGridHeader(x => x.Title),
                this.MakeGridHeader(x => x.SubTitle),
                this.MakeGridHeader(x => x.Intro),
                this.MakeGridHeader(x => x.Contents),
                this.MakeGridHeader(x => x.CatName),
                this.MakeGridHeader(x => x.Published),
                this.MakeGridHeader(x => x.SortOrder),
                this.MakeGridHeader(x => x.OnTop),
                this.MakeGridHeader(x => x.OnHoePage),
                this.MakeGridHeader(x => x.PictureId).SetFormat(PictureIdFormat),
                this.MakeGridHeader(x => x.View),
                this.MakeGridHeader(x => x.ContentFrom),
                this.MakeGridHeader(x => x.Editor),
                this.MakeGridHeader(x => x.PublishedTime),
                this.MakeGridHeader(x => x.TenantCode),
                this.MakeGridHeaderAction(width: 200)
            };
        }
        private List<ColumnFormatInfo> PictureIdFormat(Content_View entity, object val)
        {
            return new List<ColumnFormatInfo>
            {
                ColumnFormatInfo.MakeDownloadButton(ButtonTypesEnum.Button,entity.PictureId),
                ColumnFormatInfo.MakeViewButton(ButtonTypesEnum.Button,entity.PictureId,640,480),
            };
        }


        public override IOrderedQueryable<Content_View> GetSearchQuery()
        {
            var query = DC.Set<Content>()
                .CheckContain(Searcher.Title, x=>x.Title)
                .CheckEqual(Searcher.OnTop, x=>x.OnTop)
                .CheckEqual(Searcher.OnHoePage, x=>x.OnHoePage)
                .CheckBetween(Searcher.PublishedTime?.GetStartTime(), Searcher.PublishedTime?.GetEndTime(), x => x.PublishedTime, includeMax: false)
                .Select(x => new Content_View
                {
				    ID = x.ID,
                    Title = x.Title,
                    SubTitle = x.SubTitle,
                    Intro = x.Intro,
                    Contents = x.Contents,
                    CatName = x.Cat.Name,
                    Published = x.Published,
                    SortOrder = x.SortOrder,
                    OnTop = x.OnTop,
                    OnHoePage = x.OnHoePage,
                    PictureId = x.PictureId,
                    View = x.View,
                    ContentFrom = x.ContentFrom,
                    Editor = x.Editor,
                    PublishedTime = x.PublishedTime,
                    TenantCode = x.TenantCode,
                })
                .OrderBy(x => x.ID);
            return query;
        }
        public override void AfterDoSearcher()
        {
            base.AfterDoSearcher();
            var t = typeof(Content).FullName;
            foreach (var item in EntityList)
            {
                //点赞数量，
                item.LikeCount = DC.Set<Likes>().AsNoTracking().Count(x => x.TargetId == item.ID && x.TargetType == t);
                item.CommentCount = DC.Set<Comments>().AsNoTracking().Count(x => x.TargetId == item.ID && x.TargetType == t && x.IsShow);
            }
        }

    }

    public class Content_View : Content{
        [Display(Name = "类目名称")]
        public String CatName { get; set; }
        [Display(Name = "点赞数量")]
        public int LikeCount { get; set; }
        [Display(Name = "评论数量")]
        public int CommentCount { get; set; }

    }
}
