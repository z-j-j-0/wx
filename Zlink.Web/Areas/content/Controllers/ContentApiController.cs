using Zlink.Model.Configs;
using Zlink.Model.Contents;
using Zlink.Model.Services;
using Zlink.ViewModel.content.CommentsVMs;
using Zlink.ViewModel.content.ContentVMs;
using Zlink.ViewModel.content.LikesVMs;
using Zlink.Web.Filters;



namespace Zlink.Web.Areas.content.Controllers.Api
{
    [Api]
    [Route("content/api")]
    [AllowAnonymous]
    [AuthorizeJwtWithCookie]
    [Public]
    [ApiController]
    [ActionDescription("资讯文章接口")]
    public class ContentApiController : BaseApiController
    {
        private readonly IKVConfService confService;
        public ContentApiController(IKVConfService service)
        {
            confService = service;
        }
        [HttpGet("[action]")]
        public Result SubCat(Guid? id)
        {
            var list = DC.Set<ContentCategory>().Where(x => x.ParentId == id);
            return new Result<dynamic>
            {
                Data = list.Select(x => new
                {
                    x.Name,
                    x.ParentId,
                    x.ID,
                    x.PictureId
                })
            };
        }

        [HttpPost("[action]")]
        public ResultPaged2 Index(ContentSearcher searcher)
        {
            searcher.Published = true;
            var vm = Wtm.CreateVM<ContentListVM>();
            vm.Searcher = searcher;
            vm.SearcherMode = ListVMSearchModeEnum.Custom1;
            vm.DoSearch();
            return new ResultPaged2
            {
                Count = searcher.Count,
                Page = searcher.Page,
                PageCount = searcher.PageCount,
                Data = vm.EntityList.Select(x => new
                {
                    x.ID,
                    x.PictureId,
                    x.Title,
                    x.Intro,
                    x.SubTitle,
                    x.View,
                    x.LikeCount,
                    x.CommentCount,
                    CreateTime = x.CreateTime?.ToString("yyyy-MM-dd HH:mm")
                })
            };

        }
        [HttpPost("[action]")]
        public Result<dynamic> Info(Guid id)
        {
            var info = DC.Set<Content>().Include(x => x.Cat).FirstOrDefault(x => x.ID == id);
            if (info == null)
            {
                return new Result<dynamic>(ResultCodes.ObjectNotFound, "无效请求");
            }
            info.View++;
            DC.UpdateProperty(info, x => x.View);
            DC.SaveChanges();
            var fileUrl = $"{Request.Scheme}://{Request.Host}/api/common/getfile/";
            var Liked = false;
            if (Wtm.LoginUserInfo != null)
                Liked = DC.Set<Likes>().AsNoTracking().Count(x => x.TargetId == info.ID && x.TargetType == typeof(Content).FullName && x.UserId == new System.Guid(Wtm.LoginUserInfo.UserId)) > 0;
            var LikeCount = DC.Set<Likes>().AsNoTracking().Count(x => x.TargetId == info.ID && x.TargetType == typeof(Content).FullName);
            var CommentsCount = DC.Set<Comments>().AsNoTracking().Count(x => x.TargetId == info.ID && x.TargetType == typeof(Content).FullName&& x.IsShow);

            //List<Ticket> Tickets = new List<Ticket>();
            Guid? saler = null;
            if (this.GetPlatform() == "weapp")
            {
                var conf = confService.Get<WechatApp>();
                saler = conf?.WxappSaler;
            }
            //if (this.GetPlatform() == "tt")
            //{
            //    var conf = confService.Get<TTApp>();
            //    saler = conf?.AppSaler;
            //}
            //if (this.GetPlatform() == "h5")
            //{
            //    var conf = confService.Get<WechatMp>();
            //    //saler = conf?.WxappSaler;
            //}
            //if (saler != null)
            //{
            //    var u = DC.Set<UserTicketSale>().AsNoTracking().FirstOrDefault(x => x.UserId == saler);
            //    if (u != null)
            //    {
            //        Tickets = DC.Set<Ticket>().AsNoTracking().Where(x => info.Tickets.Contains(x.ID) && x.OnSale && u.Tickets.Contains(x.ID)).ToList();
            //    }
            //}
            return new Result<dynamic>
            {
                Data = new
                {
                    info.ID,
                    info.Intro,
                    info.PictureId,
                    info.SubTitle,
                    info.Title,
                    info.Cat.Name,
                    Contents = info.Contents.Replace("/_Framework/GetFile", fileUrl).Replace("<img", "<img  style='max-width:100%'"),
                    Liked,
                    CommentsCount,
                    LikeCount,
                    //Tickets = Tickets.Select(x => new
                    //{
                    //    x.ID,
                    //    x.ImageIds,
                    //    x.Intro,
                    //    x.Name,
                    //    x.Price,
                    //    x.PriceOrigin,
                    //}).ToList()
                }
            };
        }
        /// <summary>
        /// 文章点赞
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        [AllRights]
        public Result LikeToggle(Guid id)
        {
            var content = DC.Set<Content>().AsNoTracking().FirstOrDefault(x => x.ID == id);
            if (content == null)
            {
                return new Result(ResultCodes.ObjectNotFound, "找不到文章");
            }
            var vm = Wtm.CreateVM<LikesVM>();
            var like = DC.Set<Likes>().FirstOrDefault(x => x.TargetId == id && x.TargetType == typeof(Content).FullName);
            if (like != null)
            {
                vm.SetEntity(like);
                vm.DoDelete();
            }
            else
            {
                like = new Likes
                {
                    TargetId = id,
                    TargetType = typeof(Content).FullName
                };
                vm.SetEntity(like);
                vm.DoAdd();
            }
            return new Result();

        }
        [HttpPost("[action]")]
        [AllRights]
        [ValidateFormItemOnly]
        public Result<dynamic> Comments(CommentsSearcher searcher)
        {
            var vm = Wtm.CreateVM<CommentsListVM>();
            searcher.IsShow = true;
            searcher.TargetType = typeof(Content).FullName;
            vm.Searcher = searcher;
            return new Result<dynamic> { Data = vm.GetFor() };

        }
        [HttpPost("[action]")]
        [AllRights]
        [ValidateFormItemOnly]
        public Result<dynamic> AddComment(CommentsVM vm)
        {
            if (ModelState.IsValid)
            {
                vm.Entity.TargetType = typeof(Content).FullName;
                vm.Entity.UserId =new System.Guid(Wtm.LoginUserInfo.UserId);
                vm.Entity.NickName = Wtm.LoginUserInfo.Name;
                vm.Entity.AvatarId = Wtm.LoginUserInfo.PhotoId?.ToString();
                vm.DoAdd();
                if (ModelState.IsValid)
                {
                    return new Result<dynamic>()
                    {
                        Data = new
                        {
                            vm.Entity.TargetId,
                            vm.Entity.TargetType,
                            vm.Entity.ParentId,
                            vm.Entity.UserId,
                            vm.Entity.NickName,
                            vm.Entity.AvatarId,
                            vm.Entity.Content,
                            vm.Entity.ID,
                            vm.Entity.CreateTime,
                            vm.Entity.IsShow
                        }
                    };
                }
            }
            return new Result<dynamic>(ResultCodes.ParameterErr, string.Join(',', ModelState.GetErrorString()));
        }
    }
}
