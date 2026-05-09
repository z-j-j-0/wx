using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using WalkingTec.Mvvm.Core;
using Zlink.Model.Activity;
using Zlink.Model.Services;

namespace Zlink.ViewModel.ActivityManager
{
    /// <summary>
    /// 活动搜索条件
    /// </summary>
    public class ActivitySearcher : BaseSearcher
    {
        /// <summary>
        /// 关键词搜索
        /// </summary>
        [Display(Name = "关键词")]
        public string Keyword { get; set; }

        /// <summary>
        /// 是否只看我的收藏
        /// </summary>
        [Display(Name = "我的收藏")]
        public bool? OnlyFavorites { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// 每页数量
        /// </summary>
        public int Limit { get; set; } = 10;

        /// <summary>
        /// 总数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 总页数
        /// </summary>
        public int PageCount { get; set; }
    }

    /// <summary>
    /// 活动列表视图模型
    /// </summary>
    public class ActivityListVM : BaseVM
    {
        /// <summary>
        /// 搜索条件
        /// </summary>
        public ActivitySearcher Searcher { get; set; } = new ActivitySearcher();

        /// <summary>
        /// 实体列表
        /// </summary>
        public List<ViewActivity> EntityList { get; set; } = new List<ViewActivity>();

        /// <summary>
        /// 活动视图模型
        /// </summary>
        public class ViewActivity
        {
            public Guid ID { get; set; }
            public string ActivityName { get; set; }
            public string ActivityTitle { get; set; }
            public string ActivityContent { get; set; }
            public DateTime? StartTime { get; set; }
            public DateTime? EndTime { get; set; }
            public bool IsTop { get; set; }
            public int SortOrder { get; set; }
            public string CoverImage { get; set; }
            public bool IsGrabbed { get; set; }
            public bool IsFavorited { get; set; }
            public int GrabCount { get; set; }
            public DateTime CreateTime { get; set; }

            // 新增字段
            public decimal Price { get; set; }
            public decimal? OriginalPrice { get; set; }
            public string Location { get; set; }
            public ActivityStatus Status { get; set; }
            public int TotalCount { get; set; }

            // 前端兼容字段映射
            public string Name => ActivityName;
            public string Description => ActivityContent;
            public string CoverUrl => CoverImage;
            public bool UserGrabbed => IsGrabbed;
            public int GrabbedCount => GrabCount;
        }

        /// <summary>
        /// 执行搜索
        /// </summary>
        public void DoSearch()
        {
            var currentUserId = Guid.Parse(Wtm.LoginUserInfo.UserId);

            var query = DC.Set<Activity>()
                .Where(x => x.IsEnabled);

            // 关键词搜索
            if (!string.IsNullOrWhiteSpace(Searcher.Keyword))
            {
                query = query.Where(x =>
                    x.ActivityName.Contains(Searcher.Keyword) ||
                    x.ActivityTitle.Contains(Searcher.Keyword) ||
                    x.ActivityContent.Contains(Searcher.Keyword));
            }

            // 我的收藏
            if (Searcher.OnlyFavorites == true)
            {
                query = query.Where(x =>
                    x.Favorites.Any(f => f.UserId == currentUserId));
            }

            // 获取总数
            Searcher.Count = query.Count();

            // 计算总页数
            Searcher.PageCount = (int)Math.Ceiling((double)Searcher.Count / Searcher.Limit);

            // 分页查询
            var activities = query
                .OrderByDescending(x => x.IsTop)
                .ThenByDescending(x => x.SortOrder)
                .ThenByDescending(x => x.CreateTime)
                .Skip((Searcher.Page - 1) * Searcher.Limit)
                .Take(Searcher.Limit)
                .Select(x => new ViewActivity
                {
                    ID = x.ID,
                    ActivityName = x.ActivityName,
                    ActivityTitle = x.ActivityTitle,
                    ActivityContent = x.ActivityContent,
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    IsTop = x.IsTop,
                    SortOrder = x.SortOrder,
                    CoverImage = x.Files.FirstOrDefault() != null ?
                        "/api/common/GetFile?id=" + x.Files.First().FileId : "",
                    IsGrabbed = x.GrabRecords.Any(g => g.UserId == currentUserId),
                    IsFavorited = x.Favorites.Any(f => f.UserId == currentUserId),
                    GrabCount = x.GrabRecords.Count,
                    CreateTime = x.CreateTime.Value,
                    Price = x.Price,
                    OriginalPrice = x.OriginalPrice,
                    Location = x.Location,
                    Status = x.Status,
                    TotalCount = x.TotalCount
                })
                .ToList();

            EntityList = activities;
        }
    }

    /// <summary>
    /// 活动详情视图模型
    /// </summary>
    public class ActivityDetailVM : BaseVM
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public Guid ID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string ActivityName { get; set; }

        /// <summary>
        /// 活动标题
        /// </summary>
        public string ActivityTitle { get; set; }

        /// <summary>
        /// 活动内容
        /// </summary>
        public string ActivityContent { get; set; }

        /// <summary>
        /// 客服二维码
        /// </summary>
        public string CustomerServiceQrCode { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 价格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 原价
        /// </summary>
        public decimal? OriginalPrice { get; set; }

        /// <summary>
        /// 活动地点
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// 活动状态：0-未开始，1-进行中，2-已结束
        /// </summary>
        public ActivityStatus Status { get; set; }

        /// <summary>
        /// 名额总数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 附件列表
        /// </summary>
        public List<ViewFile> Files { get; set; } = new List<ViewFile>();

        /// <summary>
        /// 是否已抢单
        /// </summary>
        public bool IsGrabbed { get; set; }

        /// <summary>
        /// 是否已收藏
        /// </summary>
        public bool IsFavorited { get; set; }

        /// <summary>
        /// 抢单数量
        /// </summary>
        public int GrabCount { get; set; }

        // 前端兼容字段映射
        public string Name => ActivityName;
        public string Description => ActivityContent;
        public string CoverUrl => CustomerServiceQrCode;
        public bool UserGrabbed => IsGrabbed;
        public int GrabbedCount => GrabCount;

        public class ViewFile
        {
            public Guid ID { get; set; }
            public string FileName { get; set; }
            public string FileUrl { get; set; }
        }

        /// <summary>
        /// 获取详情
        /// </summary>
        public Result GetDetail()
        {
            var currentUserId = Guid.Parse(Wtm.LoginUserInfo.UserId);

            var activity = DC.Set<Activity>()
                .Include(x => x.Files)
                .Include(x => x.GrabRecords)
                .Include(x => x.Favorites)
                .FirstOrDefault(x => x.ID == ID);

            if (activity == null)
            {
                return new Result(ResultCodes.ObjectNotFound, "活动不存在");
            }

            ID = activity.ID;
            ActivityName = activity.ActivityName;
            ActivityTitle = activity.ActivityTitle;
            ActivityContent = activity.ActivityContent;
            CustomerServiceQrCode = activity.CustomerServiceQrCodeId.HasValue ?
                "/api/common/GetFile?id=" + activity.CustomerServiceQrCodeId.Value : "";
            StartTime = activity.StartTime;
            EndTime = activity.EndTime;
            Price = activity.Price;
            OriginalPrice = activity.OriginalPrice;
            Location = activity.Location;
            Status = activity.Status;
            TotalCount = activity.TotalCount;
            IsGrabbed = activity.GrabRecords.Any(g => g.UserId == currentUserId);
            IsFavorited = activity.Favorites.Any(f => f.UserId == currentUserId);
            GrabCount = activity.GrabRecords.Count;

            // 封面图（使用第一个附件）
            var coverImage = activity.Files.FirstOrDefault();
            var coverUrl = coverImage != null ? "/api/common/GetFile?id=" + coverImage.FileId : "";

            Files = activity.Files.Select(f => new ViewFile
            {
                ID = f.FileId,
                FileName = f.File?.FileName,
                FileUrl = "/api/common/GetFile?id=" + f.FileId
            }).ToList();

            return new Result<dynamic>
            {
                Data = new
                {
                    ID,
                    Name = ActivityName,
                    Description = ActivityContent,
                    CoverUrl = coverUrl,
                    CustomerServiceQrCode,
                    StartTime,
                    EndTime,
                    Price,
                    OriginalPrice,
                    Location,
                    Status,
                    TotalCount,
                    Images = Files.Select(f => f.FileUrl).ToList(),
                    UserGrabbed = IsGrabbed,
                    IsFavorited,
                    GrabbedCount = GrabCount
                }
            };
        }
    }

    /// <summary>
    /// 抢单视图模型
    /// </summary>
    public class ActivityGrabVM : BaseVM
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        [Required(ErrorMessage = "活动ID必填")]
        public Guid ActivityId { get; set; }

        /// <summary>
        /// 执行抢单
        /// </summary>
        public Result DoGrab()
        {
            var currentUserId = Guid.Parse(Wtm.LoginUserInfo.UserId);

            // 检查活动是否存在
            var activity = DC.Set<Activity>().FirstOrDefault(x => x.ID == ActivityId);
            if (activity == null)
            {
                return new Result(ResultCodes.ObjectNotFound, "活动不存在");
            }

            if (!activity.IsEnabled)
            {
                return new Result(ResultCodes.StateError, "活动已停用");
            }

            // 检查是否已抢单
            var existGrab = DC.Set<ActivityGrabRecord>()
                .FirstOrDefault(x => x.ActivityId == ActivityId && x.UserId == currentUserId && x.Status == GrabStatus.Success);

            if (existGrab != null)
            {
                return new Result(ResultCodes.DataExist, "您已抢单，请勿重复操作");
            }

            // 创建抢单记录
            var grabRecord = new ActivityGrabRecord
            {
                ActivityId = ActivityId,
                UserId = currentUserId,
                Status = GrabStatus.Success,
                CreateTime = DateTime.Now,
                CreateBy = Wtm.LoginUserInfo.ITCode,
                TenantCode = Wtm.LoginUserInfo.CurrentTenant
            };

            DC.Set<ActivityGrabRecord>().Add(grabRecord);
            DC.SaveChanges();

            return new Result<dynamic>
            {
                Data = new
                {
                    GrabId = grabRecord.ID,
                    GrabTime = grabRecord.CreateTime.Value.ToString("yyyy-MM-dd HH:mm:ss")
                },
                Msg = "抢单成功"
            };
        }
    }

    /// <summary>
    /// 收藏/取消收藏视图模型
    /// </summary>
    public class ActivityFavoriteVM : BaseVM
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        [Required(ErrorMessage = "活动ID必填")]
        public Guid ActivityId { get; set; }

        /// <summary>
        /// 切换收藏状态
        /// </summary>
        public Result DoToggle()
        {
            var currentUserId = Guid.Parse(Wtm.LoginUserInfo.UserId);

            // 检查活动是否存在
            var activity = DC.Set<Activity>().FirstOrDefault(x => x.ID == ActivityId);
            if (activity == null)
            {
                return new Result(ResultCodes.ObjectNotFound, "活动不存在");
            }

            // 查找是否已收藏
            var favorite = DC.Set<ActivityFavorite>()
                .FirstOrDefault(x => x.ActivityId == ActivityId && x.UserId == currentUserId);

            if (favorite != null)
            {
                // 取消收藏
                DC.Set<ActivityFavorite>().Remove(favorite);
                DC.SaveChanges();

                return new Result<dynamic>
                {
                    Data = new { IsFavorited = false },
                    Msg = "取消收藏成功"
                };
            }
            else
            {
                // 添加收藏
                favorite = new ActivityFavorite
                {
                    ActivityId = ActivityId,
                    UserId = currentUserId,
                    CreateTime = DateTime.Now,
                    CreateBy = Wtm.LoginUserInfo.ITCode,
                    TenantCode = Wtm.LoginUserInfo.CurrentTenant
                };

                DC.Set<ActivityFavorite>().Add(favorite);
                DC.SaveChanges();

                return new Result<dynamic>
                {
                    Data = new { IsFavorited = true },
                    Msg = "收藏成功"
                };
            }
        }
    }

    /// <summary>
    /// 我的收藏列表视图模型
    /// </summary>
    public class MyFavoritesVM : BaseVM
    {
        /// <summary>
        /// 页码
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// 每页数量
        /// </summary>
        public int Limit { get; set; } = 10;

        /// <summary>
        /// 总数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 获取我的收藏
        /// </summary>
        public Result GetMyFavorites()
        {
            var currentUserId = Guid.Parse(Wtm.LoginUserInfo.UserId);

            var query = DC.Set<ActivityFavorite>()
                .Include(x => x.Activity)
                .Where(x => x.UserId == currentUserId)
                .OrderByDescending(x => x.CreateTime);

            Count = query.Count();

            var favorites = query
                .Skip((Page - 1) * Limit)
                .Take(Limit)
                .Select(x => new
                {
                    ID = x.Activity.ID,
                    ActivityId = x.Activity.ID,
                    ActivityName = x.Activity.ActivityName,
                    Name = x.Activity.ActivityName,
                    Description = x.Activity.ActivityContent,
                    Price = x.Activity.Price,
                    StartTime = x.Activity.StartTime,
                    FavoriteTime = x.CreateTime.Value.ToString("yyyy-MM-dd HH:mm:ss")
                })
                .ToList();

            return new Result<dynamic>
            {
                Data = new
                {
                    Count,
                    Items = favorites
                }
            };
        }
    }

    /// <summary>
    /// 我的抢单记录视图模型
    /// </summary>
    public class MyGrabsVM : BaseVM
    {
        /// <summary>
        /// 页码
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// 每页数量
        /// </summary>
        public int Limit { get; set; } = 10;

        /// <summary>
        /// 状态筛选
        /// </summary>
        public GrabStatus? Status { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 获取我的抢单记录
        /// </summary>
        public Result GetMyGrabs()
        {
            var currentUserId = Guid.Parse(Wtm.LoginUserInfo.UserId);

            var query = DC.Set<ActivityGrabRecord>()
                .Include(x => x.Activity)
                .Where(x => x.UserId == currentUserId);

            if (Status.HasValue)
            {
                query = query.Where(x => x.Status == Status.Value);
            }

            Count = query.Count();

            var grabs = query
                .OrderByDescending(x => x.CreateTime)
                .Skip((Page - 1) * Limit)
                .Take(Limit)
                .Select(x => new
                {
                    ID = x.ID,
                    ActivityId = x.ActivityId,
                    ActivityName = x.Activity.ActivityName,
                    Name = x.Activity.ActivityName,
                    Description = x.Activity.ActivityContent,
                    Price = x.Activity.Price,
                    GrabTime = x.CreateTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    Status = x.Status,
                    StatusText = x.Status.GetEnumDisplayName()
                })
                .ToList();

            return new Result<dynamic>
            {
                Data = new
                {
                    Count,
                    Items = grabs
                }
            };
        }
    }
}
