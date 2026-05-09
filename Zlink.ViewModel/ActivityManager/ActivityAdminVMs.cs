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
    /// 后台活动列表搜索条件
    /// </summary>
    public class ActivityAdminSearcher : BaseSearcher
    {
        /// <summary>
        /// 活动名称
        /// </summary>
        [Display(Name = "活动名称")]
        public string ActivityName { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool? IsEnabled { get; set; }
    }

    /// <summary>
    /// 后台活动视图模型
    /// </summary>
    public class ActivityAdminView : BasePoco
    {
        [Display(Name = "ID")]
        public new Guid ID { get; set; }

        [Display(Name = "活动名称")]
        public string ActivityName { get; set; }

        [Display(Name = "活动标题")]
        public string ActivityTitle { get; set; }

        [Display(Name = "活动内容")]
        public string ActivityContent { get; set; }

        [Display(Name = "开始时间")]
        public DateTime? StartTime { get; set; }

        [Display(Name = "结束时间")]
        public DateTime? EndTime { get; set; }

        [Display(Name = "价格")]
        public decimal Price { get; set; }

        [Display(Name = "原价")]
        public decimal? OriginalPrice { get; set; }

        [Display(Name = "活动地点")]
        public string Location { get; set; }

        [Display(Name = "活动状态")]
        public ActivityStatus Status { get; set; }

        [Display(Name = "名额总数")]
        public int TotalCount { get; set; }

        [Display(Name = "是否置顶")]
        public bool IsTop { get; set; }

        [Display(Name = "排序")]
        public int SortOrder { get; set; }

        [Display(Name = "是否启用")]
        public bool IsEnabled { get; set; }

        [Display(Name = "创建时间")]
        public new DateTime? CreateTime { get; set; }
    }

    /// <summary>
    /// 后台活动列表视图模型
    /// </summary>
    public class ActivityAdminListVM : BasePagedListVM<ActivityAdminView, ActivityAdminSearcher>
    {
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                this.MakeStandardAction("Activity", GridActionStandardTypesEnum.Create, "创建", "Company", dialogWidth: 800),
                this.MakeStandardAction("Activity", GridActionStandardTypesEnum.Edit, "编辑", "Company", dialogWidth: 800),
                this.MakeStandardAction("Activity", GridActionStandardTypesEnum.Delete, "删除", "Company"),
                this.MakeStandardAction("Activity", GridActionStandardTypesEnum.Details, "详情", "Company", dialogWidth: 800),
                this.MakeStandardAction("Activity", GridActionStandardTypesEnum.ExportExcel, "导出", "Company"),
            };
        }

        protected override IEnumerable<IGridColumn<ActivityAdminView>> InitGridHeader()
        {
            return new List<GridColumn<ActivityAdminView>>
            {
                this.MakeGridHeader(x => x.ActivityName),
                this.MakeGridHeader(x => x.ActivityTitle),
                this.MakeGridHeader(x => x.Price),
                this.MakeGridHeader(x => x.Location),
                this.MakeGridHeader(x => x.Status),
                this.MakeGridHeader(x => x.TotalCount),
                this.MakeGridHeader(x => x.StartTime),
                this.MakeGridHeader(x => x.EndTime),
                this.MakeGridHeader(x => x.IsTop),
                this.MakeGridHeader(x => x.IsEnabled),
                this.MakeGridHeaderAction(width: 200)
            };
        }

        public override IOrderedQueryable<ActivityAdminView> GetSearchQuery()
        {
            var query = DC.Set<Activity>()
                .CheckContain(Searcher.ActivityName, x => x.ActivityName)
                .CheckEqual(Searcher.IsEnabled, x => x.IsEnabled)
                .Select(x => new ActivityAdminView
                {
                    ID = x.ID,
                    ActivityName = x.ActivityName,
                    ActivityTitle = x.ActivityTitle,
                    ActivityContent = x.ActivityContent,
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    Price = x.Price,
                    OriginalPrice = x.OriginalPrice,
                    Location = x.Location,
                    Status = x.Status,
                    TotalCount = x.TotalCount,
                    IsTop = x.IsTop,
                    SortOrder = x.SortOrder,
                    IsEnabled = x.IsEnabled,
                    CreateTime = x.CreateTime
                })
                .OrderByDescending(x => x.IsTop)
                .ThenByDescending(x => x.SortOrder)
                .ThenByDescending(x => x.CreateTime);

            return query;
        }
    }

    /// <summary>
    /// 后台活动详情ViewModel
    /// </summary>
    public class ActivityAdminDetailVM : BaseCRUDVM<Activity>
    {
        public override void DoAdd()
        {
            // 设置创建信息
            Entity.CreateBy = Wtm.LoginUserInfo.ITCode;
            Entity.CreateTime = DateTime.Now;
            Entity.TenantCode = Wtm.LoginUserInfo.CurrentTenant;

            base.DoAdd();
        }

        public override void DoEdit(bool updateAllFields = false)
        {
            // 设置更新信息
            Entity.UpdateBy = Wtm.LoginUserInfo.ITCode;
            Entity.UpdateTime = DateTime.Now;

            base.DoEdit(updateAllFields);
        }

        public override void DoDelete()
        {
            // 删除关联的附件、抢单记录、收藏记录
            var activity = DC.Set<Activity>()
                .Include(x => x.Files)
                .Include(x => x.GrabRecords)
                .Include(x => x.Favorites)
                .FirstOrDefault(x => x.ID == Entity.ID);

            if (activity != null)
            {
                // EF会自动级联删除，但这里显式处理更安全
                DC.Set<ActivityFile>().RemoveRange(activity.Files);
                DC.Set<ActivityGrabRecord>().RemoveRange(activity.GrabRecords);
                DC.Set<ActivityFavorite>().RemoveRange(activity.Favorites);
            }

            base.DoDelete();
        }
    }
}
