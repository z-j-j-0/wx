using Zlink.Model.Contents;

namespace Zlink.ViewModel.content.CommentsVMs
{
    public partial class CommentsListVM : BasePagedListVM<Comments_View, CommentsSearcher>
    {
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                this.MakeStandardAction("Comments", GridActionStandardTypesEnum.Edit, Localizer["Sys.Edit"], "content", dialogWidth: 800),
                this.MakeStandardAction("Comments", GridActionStandardTypesEnum.Delete, Localizer["Sys.Delete"], "content", dialogWidth: 800),
                this.MakeStandardAction("Comments", GridActionStandardTypesEnum.BatchEdit, Localizer["Sys.BatchEdit"], "content", dialogWidth: 800),
                this.MakeStandardAction("Comments", GridActionStandardTypesEnum.BatchDelete, Localizer["Sys.BatchDelete"], "content", dialogWidth: 800),

            };
        }


        protected override IEnumerable<IGridColumn<Comments_View>> InitGridHeader()
        {
            return new List<GridColumn<Comments_View>>{
                //this.MakeGridHeader(x => x.TargetId),
                this.MakeGridHeader(x => x.TargetTypeTxt),
                this.MakeGridHeader(x => x.Title),

                this.MakeGridHeader(x => x.NickName),
                this.MakeGridHeader(x => x.AvatarId).SetFormat((o,v)=>{return $"<img src='/_Framework/getfile?id={o.AvatarId}'/>"; }),
                this.MakeGridHeader(x => x.Content),
                this.MakeGridHeader(x => x.IsShow),
                this.MakeGridHeaderAction(width: 200)
            };
        }

        public override IOrderedQueryable<Comments_View> GetSearchQuery()
        {
            var query = DC.Set<Comments>()
                .CheckEqual(Searcher.IsShow, x => x.IsShow)
                .CheckEqual(Searcher.TargetType, x => x.TargetType)
                 .CheckBetween(Searcher.CreateTime?.GetStartTime(), Searcher.CreateTime?.GetEndTime(), x => x.CreateTime, includeMax: false)
                .Select(x => new Comments_View
                {
				    ID = x.ID,
                    TargetId = x.TargetId,
                    TargetType = x.TargetType,
                    NickName_view = x.Parent.NickName,
                    NickName = x.NickName,
                    AvatarId = x.AvatarId,
                    Content = x.Content,
                    IsShow = x.IsShow,
                })
                .OrderBy(x => x.ID);
            return query;
        }
        public override void AfterDoSearcher()
        {
            base.AfterDoSearcher();
            foreach (var item in EntityList)
            {
                if(item.TargetType== typeof(Content).FullName)
                {
                    item.Title = DC.Set<Content>().FirstOrDefault(x => x.ID == item.TargetId)?.Title;
                }
            }
        }
        public IQueryable<Comments> GetForQuery()
        {
            return DC.Set<Comments>().AsNoTracking()
               .CheckContain(Searcher.NickName, x => x.NickName)
               .CheckEqual(Searcher.IsShow, x => x.IsShow)
               .CheckEqual(Searcher.TargetType, x => x.TargetType)
               .CheckEqual(Searcher.TargetId, x => x.TargetId)
               .CheckEqual(Searcher.UserId, x => x.UserId)
               .OrderByDescending(x => x.ID);
        }
        /// <summary>
        /// 评论列表的形式
        /// </summary>
        /// <returns></returns>
        public IEnumerable<CommentsView> GetFor()
        {
            var all = GetForQuery().Select(x => new CommentsView
            {
                TargetId = x.TargetId,
                TargetType = x.TargetType,
                ParentId = x.ParentId,
                UserId = x.UserId,
                NickName = x.NickName,
                AvatarId = x.AvatarId,
                Content = x.Content,
                ID = x.ID,
                CreateTime = x.CreateTime.Value.ToString("yyyy-MM-dd HH:mm"),
                IsShow = x.IsShow,
            }).ToList();
            if (all == null || all.Count == 0)
                return new List<CommentsView>();

            all.ForEach(c =>
            {
                if (c.ParentId.HasValue)
                {
                    var p = all.Find(x => x.ID == c.ParentId);
                    p.Children.Add(c);
                }
            });
            return all.Where(x => !x.ParentId.HasValue).ToList();
        }

    }

    public class Comments_View : Comments{
        public String NickName_view { get; set; }
        [Display(Name ="名称/标题")]
        public string Title { get; set; }

    }
    public class CommentsView
    {
        public CommentsView()
        {
            Children = new List<CommentsView>();
        }
        public Guid ID { get; set; }
        public string CreateTime { get; set; }
        /// <summary>
        /// 评论对象
        /// </summary>
        public Guid TargetId { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public string TargetType { get; set; }
        public Guid? ParentId { get; set; }
        public Guid? UserId { get; set; }
        public string NickName { get; set; }
        public string AvatarId { get; set; }
        /// <summary>
        /// 评论内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 后台审核控制
        /// </summary>
        public bool IsShow { get; set; }
        public List<CommentsView> Children { get; set; }
    }
}
