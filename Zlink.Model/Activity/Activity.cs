using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model.Activity
{
    /// <summary>
    /// 活动状态枚举
    /// </summary>
    public enum ActivityStatus
    {
        /// <summary>
        /// 未开始
        /// </summary>
        [Display(Name = "未开始")]
        Pending = 0,

        /// <summary>
        /// 进行中
        /// </summary>
        [Display(Name = "进行中")]
        Active = 1,

        /// <summary>
        /// 已结束
        /// </summary>
        [Display(Name = "已结束")]
        Ended = 2
    }

    /// <summary>
    /// 抢单状态枚举
    /// </summary>
    public enum GrabStatus
    {
        /// <summary>
        /// 成功
        /// </summary>
        [Display(Name = "成功")]
        Success = 0,

        /// <summary>
        /// 已取消
        /// </summary>
        [Display(Name = "已取消")]
        Cancelled = 1,

        /// <summary>
        /// 已完成
        /// </summary>
        [Display(Name = "已完成")]
        Completed = 2,
    }

    /// <summary>
    /// 活动信息表
    /// </summary>
    public class Activity : BasePoco, ITenant
    {
        /// <summary>
        /// 活动名称
        /// </summary>
        [Display(Name = "活动名称")]
        [Required(ErrorMessage = "活动名称不能为空")]
        [StringLength(200, ErrorMessage = "活动名称长度不超过200")]
        public string ActivityName { get; set; }

        /// <summary>
        /// 活动标题
        /// </summary>
        [Display(Name = "活动标题")]
        [StringLength(300, ErrorMessage = "活动标题长度不超过300")]
        public string ActivityTitle { get; set; }

        /// <summary>
        /// 活动内容
        /// </summary>
        [Display(Name = "活动内容")]
        public string ActivityContent { get; set; }

        /// <summary>
        /// 价格
        /// </summary>
        [Display(Name = "价格")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; } = 0;

        /// <summary>
        /// 原价
        /// </summary>
        [Display(Name = "原价")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? OriginalPrice { get; set; }

        /// <summary>
        /// 活动地点
        /// </summary>
        [Display(Name = "活动地点")]
        [StringLength(500, ErrorMessage = "活动地点长度不超过500")]
        public string Location { get; set; }

        /// <summary>
        /// 活动状态：0-未开始，1-进行中，2-已结束
        /// </summary>
        [Display(Name = "活动状态")]
        public ActivityStatus Status { get; set; } = ActivityStatus.Pending;

        /// <summary>
        /// 名额总数
        /// </summary>
        [Display(Name = "名额总数")]
        public int TotalCount { get; set; } = 100;

        /// <summary>
        /// 客服微信二维码图片ID
        /// </summary>
        [Display(Name = "客服二维码")]
        public Guid? CustomerServiceQrCodeId { get; set; }
        [JsonIgnore]
        public virtual FileAttachment CustomerServiceQrCode { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [Display(Name = "开始时间")]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [Display(Name = "结束时间")]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 是否置顶
        /// </summary>
        [Display(Name = "是否置顶")]
        public bool IsTop { get; set; } = false;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// 活动附件
        /// </summary>
        [Display(Name = "活动附件")]
        public List<ActivityFile> Files { get; set; }

        /// <summary>
        /// 抢单记录
        /// </summary>
        [Display(Name = "抢单记录")]
        public List<ActivityGrabRecord> GrabRecords { get; set; }

        /// <summary>
        /// 收藏记录
        /// </summary>
        [Display(Name = "收藏记录")]
        public List<ActivityFavorite> Favorites { get; set; }

        /// <summary>
        /// 租户代码
        /// </summary>
        [Display(Name = "租户")]
        [StringLength(1000)]
        public string TenantCode { get; set; } = "";
    }

    /// <summary>
    /// 活动附件表
    /// </summary>
    public class ActivityFile : SubFile
    {
        public Guid ActivityId { get; set; }
        [JsonIgnore]
        public virtual Activity Activity { get; set; }
    }

    /// <summary>
    /// 活动抢单记录表
    /// </summary>
    public class ActivityGrabRecord : BasePoco, ITenant
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        [Display(Name = "活动")]
        public Guid ActivityId { get; set; }
        [JsonIgnore]
        public virtual Activity Activity { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [Display(Name = "用户")]
        public Guid UserId { get; set; }
        [JsonIgnore]
        public virtual FrameworkUserBase User { get; set; }

        /// <summary>
        /// 抢单状态
        /// </summary>
        [Display(Name = "抢单状态")]
        public GrabStatus Status { get; set; } = GrabStatus.Success;

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        [StringLength(500)]
        public string Remark { get; set; }

        /// <summary>
        /// 租户代码
        /// </summary>
        [Display(Name = "租户")]
        [StringLength(1000)]
        public string TenantCode { get; set; } = "";
    }

    /// <summary>
    /// 活动收藏表
    /// </summary>
    public class ActivityFavorite : BasePoco, ITenant
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        [Display(Name = "活动")]
        public Guid ActivityId { get; set; }
        [JsonIgnore]
        public virtual Activity Activity { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [Display(Name = "用户")]
        public Guid UserId { get; set; }
        [JsonIgnore]
        public virtual FrameworkUserBase User { get; set; }

        /// <summary>
        /// 租户代码
        /// </summary>
        [Display(Name = "租户")]
        [StringLength(1000)]
        public string TenantCode { get; set; } = "";
    }
}
