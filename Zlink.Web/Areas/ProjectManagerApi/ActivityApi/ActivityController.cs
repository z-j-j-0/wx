using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WalkingTec.Mvvm.Core;
using Zlink.Model.Activity;
using Zlink.Model.Services;
using Zlink.ViewModel.ActivityManager;
using Zlink.Web.Filters;

namespace Zlink.Web.Areas.ProjectManagerApi.ActivityApi
{
    /// <summary>
    /// 活动Api接口
    /// </summary>
    [Api]
    [ApiController]
    [Route("api/ProjectManagerApi/Activity")]
    [ActionDescription("活动Api接口")]
    [AuthorizeJwt]
    [AllRights]
    public class ActivityController : BaseApiController
    {
        /// <summary>
        /// 获取活动列表
        /// </summary>
        /// <param name="searcher">搜索条件</param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public dynamic List([FromBody] ActivitySearcher searcher)
        {
            var vm = Wtm.CreateVM<ActivityListVM>();
            vm.Searcher = searcher;
            vm.DoSearch();

            // 转换为前端兼容的字段名
            var items = vm.EntityList.Select(x => new
            {
                x.ID,
                Name = x.ActivityName,
                Description = x.ActivityContent,
                x.ActivityTitle,
                x.StartTime,
                x.EndTime,
                x.IsTop,
                x.SortOrder,
                CoverUrl = x.CoverImage,
                UserGrabbed = x.IsGrabbed,
                IsFavorited = x.IsFavorited,
                GrabbedCount = x.GrabCount,
                x.CreateTime,
                x.Price,
                x.OriginalPrice,
                x.Location,
                x.Status,
                x.TotalCount
            }).ToList();

            return new
            {
                Code = 0,
                Msg = "成功",
                Count = vm.Searcher.Count,
                Page = vm.Searcher.Page,
                PageCount = vm.Searcher.PageCount,
                Items = items
            };
        }

        /// <summary>
        /// 获取活动详情
        /// </summary>
        /// <param name="request">活动ID请求</param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result Detail([FromBody] ActivityIdRequest request)
        {
            if (request == null || request.ActivityId == Guid.Empty)
            {
                return new Result(ResultCodes.ParameterErr, "活动ID不能为空");
            }

            var vm = Wtm.CreateVM<ActivityDetailVM>();
            vm.ID = request.ActivityId;
            return vm.GetDetail();
        }

        /// <summary>
        /// 抢单
        /// </summary>
        /// <param name="request">抢单请求</param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result Grab([FromBody] ActivityIdRequest request)
        {
            if (ModelState.IsValid)
            {
                var vm = Wtm.CreateVM<ActivityGrabVM>();
                vm.ActivityId = request.ActivityId;
                return vm.DoGrab();
            }
            return new Result(ResultCodes.ParameterErr, string.Join(",\n", ModelState.GetErrorString()));
        }

        /// <summary>
        /// 收藏/取消收藏
        /// </summary>
        /// <param name="request">收藏请求</param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result Favorite([FromBody] ActivityIdRequest request)
        {
            if (ModelState.IsValid)
            {
                var vm = Wtm.CreateVM<ActivityFavoriteVM>();
                vm.ActivityId = request.ActivityId;
                return vm.DoToggle();
            }
            return new Result(ResultCodes.ParameterErr, string.Join(",\n", ModelState.GetErrorString()));
        }

        /// <summary>
        /// 获取我的收藏列表
        /// </summary>
        /// <param name="request">分页请求</param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result MyFavorites([FromBody] PageRequest request)
        {
            var vm = Wtm.CreateVM<MyFavoritesVM>();
            vm.Page = request?.Page ?? 1;
            vm.Limit = request?.Limit ?? 10;
            return vm.GetMyFavorites();
        }

        /// <summary>
        /// 获取我的抢单记录
        /// </summary>
        /// <param name="request">分页请求</param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result MyGrabs([FromBody] MyGrabsRequest request)
        {
            var vm = Wtm.CreateVM<MyGrabsVM>();
            vm.Page = request?.Page ?? 1;
            vm.Limit = request?.Limit ?? 10;
            vm.Status = request?.Status;
            return vm.GetMyGrabs();
        }

        /// <summary>
        /// ID请求基类
        /// </summary>
        public class IdRequest
        {
            public Guid ID { get; set; }
        }

        /// <summary>
        /// 活动ID请求
        /// </summary>
        public class ActivityIdRequest
        {
            public Guid ActivityId { get; set; }
        }

        /// <summary>
        /// 分页请求
        /// </summary>
        public class PageRequest
        {
            public int Page { get; set; } = 1;
            public int Limit { get; set; } = 10;
        }

        /// <summary>
        /// 我的抢单记录请求
        /// </summary>
        public class MyGrabsRequest : PageRequest
        {
            public GrabStatus? Status { get; set; }
        }
    }
}
