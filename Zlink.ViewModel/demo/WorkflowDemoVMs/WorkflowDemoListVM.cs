
using Zlink.Model;
using WalkingTec.Mvvm.Core;
using System;
using WalkingTec.Mvvm.Mvc.Admin.ViewModels.FrameworkGroupVMs;
using Zlink.Extensions;
using WalkingTec.Mvvm.Core.Models;
using Elsa.Services;
using Microsoft.Extensions.DependencyInjection;
using Elsa.Persistence;
using Elsa;
using System.Security.Permissions;
using Elsa.Models;

namespace Zlink.ViewModel.demo.WorkflowDemoVMs
{
    public partial class WorkflowDemoListVM : BasePagedListVM<WorkflowDemo_View, WorkflowDemoSearcher>
    {
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                this.MakeAction("WorkflowDemo","DoApprove","审批","审批",GridActionParameterTypesEnum.SingleId,"demo")
                .SetHideOnToolBar(true).SetShowInRow(true).SetShowDialog(false).SetBindVisiableColName("ApproverBtn"),
                this.MakeAction("WorkflowDemo","SubmitApprove","提交","提交审批",GridActionParameterTypesEnum.SingleId,"demo")
                .SetHideOnToolBar(true).SetShowInRow(true).SetShowDialog(false).SetBindVisiableColName("SubmitApproveBtn"),
                this.MakeAction("WorkflowDemo","RollbackApprove","回撤","回撤",GridActionParameterTypesEnum.SingleId,"demo")
                .SetHideOnToolBar(true).SetShowInRow(true).SetShowDialog(false).SetBindVisiableColName("RollbackApproveBtn"),

                this.MakeStandardAction("WorkflowDemo", GridActionStandardTypesEnum.Create, Localizer["Sys.Create"],"demo", dialogWidth: 800),
                this.MakeStandardAction("WorkflowDemo", GridActionStandardTypesEnum.Edit, Localizer["Sys.Edit"], "demo", dialogWidth: 800),
                this.MakeStandardAction("WorkflowDemo", GridActionStandardTypesEnum.Delete, Localizer["Sys.Delete"], "demo", dialogWidth: 800),
                this.MakeStandardAction("WorkflowDemo", GridActionStandardTypesEnum.Details, Localizer["Sys.Details"], "demo", dialogWidth: 800),
                this.MakeStandardAction("WorkflowDemo", GridActionStandardTypesEnum.BatchEdit, Localizer["Sys.BatchEdit"], "demo", dialogWidth: 800),
                this.MakeStandardAction("WorkflowDemo", GridActionStandardTypesEnum.BatchDelete, Localizer["Sys.BatchDelete"], "demo", dialogWidth: 800),
                this.MakeStandardAction("WorkflowDemo", GridActionStandardTypesEnum.Import, Localizer["Sys.Import"], "demo", dialogWidth: 800),
                this.MakeStandardAction("WorkflowDemo", GridActionStandardTypesEnum.ExportExcel, Localizer["Sys.Export"], "demo"),
               
            };
        }


        protected override IEnumerable<IGridColumn<WorkflowDemo_View>> InitGridHeader()
        {
            return new List<GridColumn<WorkflowDemo_View>>{
                this.MakeGridHeader(x => x.GroupName_view),
                this.MakeGridHeader(x => x.UserName),
                this.MakeGridHeader(x => x.Phone),
                this.MakeGridHeader(x => x.Days),
                this.MakeGridHeader(x => x.Reason),
                this.MakeGridHeader(x => x.ApproveState),

                this.MakeGridHeader(x => x.ApproverBtn).SetHide(),
                this.MakeGridHeader(x => x.RollbackApproveBtn).SetHide(),
                this.MakeGridHeader(x => x.SubmitApproveBtn).SetHide(),

                this.MakeGridHeaderAction(width: 300)
            };
        }

        public override IOrderedQueryable<WorkflowDemo_View> GetSearchQuery()
        {
            var query = DC.Set<WorkflowDemo>()
                .CheckEqual(Searcher.UserGroupId, x=>x.UserGroupId)
                .CheckContain(Searcher.UserName, x=>x.UserName)
                .CheckContain(Searcher.Phone, x=>x.Phone)
                .DPWhereGroup(Wtm)
                .Select(x => new WorkflowDemo_View
                {
				    ID = x.ID,
                    GroupName_view = x.UserGroup.GroupName,
                    UserName = x.UserName,
                    Phone = x.Phone,
                    Days = x.Days,
                    Reason = x.Reason,
                    TenantCode = x.TenantCode,
                    CreateBy=x.CreateBy,
                    CreateTime=x.CreateTime
                })
                .OrderBy(x => x.ID);
            return query;
        }
        public override void AfterDoSearcher()
        {
            base.AfterDoSearcher();
            var approvers=GetMyApproves();
            var canRollback=GetCanRollbackApproves();
            var ids = EntityList.Select(x => x.ID.ToString()).ToList();
            var wf = DC.Set<Elsa_WorkflowInstance>().Where(x => ids.Contains(x.ContextId) && x.ContextType == typeof(WorkflowDemo).FullName && x.TenantId == LoginUserInfo.TenantCode)
                .Select(x => new WorkflowInfo { Id = x.ID, ActitivyId = x.LastExecutedActivityId, ContentId = x.ContextId, TenanCode = x.TenantId, Status = (WorkflowStatus)x.WorkflowStatus, DefinitionId = x.DefinitionId, DefinitionVersionId = x.DefinitionVersionId });
            //var lp = Wtm.ServiceProvider.GetRequiredService<IWorkflowDefinitionStore>();
            var flowLogs=DC.Set<Elsa_WorkflowExecutionLogRecord>()
                .Where(x=> DC.Set<Elsa_WorkflowInstance>().Where(x => ids.Contains(x.ContextId) && x.ContextType == typeof(WorkflowDemo).FullName && x.TenantId == LoginUserInfo.TenantCode).Select(x=>x.ID).Contains(x.WorkflowInstanceId))
                .GroupBy(x=>x.WorkflowInstanceId).Select(c=>new {c.Key,c.OrderBy(x => x.Timestamp).LastOrDefault().EventName,c.OrderBy(x => x.Timestamp).LastOrDefault().ActivityId}).ToList();
            var _workflowInstanceStore = Wtm.ServiceProvider.GetService<IWorkflowInstanceStore>();
            var _workflowRegistry = Wtm.ServiceProvider.GetService<IWorkflowRegistry>();
           
            foreach (var item in EntityList)
            {
                var flow = wf.FirstOrDefault(x=>x.ContentId==item.ID.ToString());
                if (flow != null)
                {
                    var workflowInstance = _workflowInstanceStore.FindAsync(new MyWorkflowInstanceIdSpecification(flow.Id)).Result;
                   
                  
                    if (workflowInstance != null)
                    {
                        var blueprint = _workflowRegistry.FindAsync(flow.DefinitionId, VersionOptions.All, flow.TenanCode).Result;
                        var activity = blueprint.Activities.FirstOrDefault(x => x.Id == flow.ActitivyId);
                        item.ApproveState = (activity.DisplayName ?? activity.Name)+flow.Status.GetEnumDisplayName();//审核的状态应该是加在数据库中，每次从工作流中读取会很慢，而且不利于查询

                    }
                }
                
                //var flow = wf.FirstOrDefault(x => x.ContentId == item.ID.ToString());
                var approve = approvers.Find(x => x.ModelID == item.ID.ToString());
                if (approve != null)
                {
                    item.ApproverBtn = "true";
                    //item.ApproveState = WorkflowStatus.Running.GetEnumDisplayName();
                    
                    //if (flow != null)
                    //{
                    //    var instance = lp.FindByDefinitionIdAsync(flow.DefinitionId, Elsa.Models.VersionOptions.All).Result;
                    //    var ac = instance.Activities.FirstOrDefault(x => x.ActivityId == approve.ActivityId);
                    //    item.ApproveState = ac.DisplayName ?? ac.Name;//审核的状态应该是加在数据库中，每次从工作流中读取会很慢，而且不利于查询
                    //}
                }
                else
                {
                   
                }
                var approveRollback = canRollback.Find(x => x.ContentId == item.ID.ToString());
                //当前账号操作的才能后回撤
                if (approveRollback != null && approveRollback.Submitter==LoginUserInfo.ITCode) { item.RollbackApproveBtn = "true"; }
                //还要判断流程的发起者是不是当前账号，是了才能提交
                if (approveRollback == null && item.CreateBy == LoginUserInfo.ITCode) { item.SubmitApproveBtn = "true"; item.ApproveState = "未提交"; }

                //canRollback.Find(x=>x.ContentId== item.ID.ToString()&& x.Submitter==LoginUserInfo.ITCode);
                //item.SubmitApproveBtn = canRollback.Find(x => x.ContentId == item.ID.ToString()) != null ? "false" : "true";
            }


        }

    }
    public class WorkflowInfo
    {
        public string DefinitionId { get; set; }
        public string DefinitionVersionId { get; set; }
        public string Id { get; set; }
        public string ActitivyId { get; set; }
        public string ContentId { get; set; }
        public WorkflowStatus Status { get; set; }
        public string TenanCode { get;  set; }
    }
    public enum WorkflowStatus
    {
        [Display(Name ="空闲")]
        Idle,
        [Display(Name ="审批中")]
        Running,
        [Display(Name ="已完成")]
        Finished,
        [Display(Name = "暂停")]
        Suspended,
        [Display(Name = "错误")]
        Faulted,
        [Display(Name = "取消")]
        Cancelled
    }
    public class WorkflowDemo_View : WorkflowDemo{
        [Display(Name = "_Admin.GroupName")]
        public String GroupName_view { get; set; }
        public string ApproverBtn { get; set; }
        [Display(Name = "审批状态")]
        public string ApproveState { get; set; } = "未提交";
        public string SubmitApproveBtn { get; set; }
        public string RollbackApproveBtn { get; set; }

    }
}
