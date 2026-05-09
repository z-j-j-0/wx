using Elsa.Activities.Signaling.Services;
using Zlink.ViewModel.demo.WorkflowDemoVMs;

namespace Zlink.Web.demo.Controllers
{
    [Area("demo")]
    [ActionDescription("演示流程")]
    public partial class WorkflowDemoController : BaseController
    {
        #region Search
        [ActionDescription("Sys.Search")]
        public ActionResult Index()
        {
            var vm = Wtm.CreateVM<WorkflowDemoListVM>();
            return PartialView(vm);
        }

        [ActionDescription("Sys.Search")]
        [HttpPost]
        public string Search(WorkflowDemoSearcher searcher)
        {
            var vm = Wtm.CreateVM<WorkflowDemoListVM>(passInit: true);
            if (ModelState.IsValid)
            {
                vm.Searcher = searcher;
                return vm.GetJson(false);
            }
            else
            {
                return vm.GetError();
            }
        }

        #endregion

        #region Create
        [ActionDescription("Sys.Create")]
        public ActionResult Create()
        {
            var vm = Wtm.CreateVM<WorkflowDemoVM>();
            return PartialView(vm);
        }

        [HttpPost]
        [ActionDescription("Sys.Create")]
        public ActionResult Create(WorkflowDemoVM vm)
        {
            if (!ModelState.IsValid)
            {
                return PartialView(vm);
            }
            else
            {
                vm.DoAdd();
                
                if (!ModelState.IsValid)
                {
                    vm.DoReInit();
                    return PartialView(vm);
                }
                else
                {
                    return FFResult().CloseDialog().RefreshGrid();
                }
            }
        }
        #endregion

        #region Edit
        [ActionDescription("Sys.Edit")]
        public ActionResult Edit(string id)
        {
            var vm = Wtm.CreateVM<WorkflowDemoVM>(id);
            return PartialView(vm);
        }

        [ActionDescription("Sys.Edit")]
        [HttpPost]
        [ValidateFormItemOnly]
        public ActionResult Edit(WorkflowDemoVM vm)
        {
            if (!ModelState.IsValid)
            {
                return PartialView(vm);
            }
            else
            {
                vm.DoEdit();
               
                 vm.ContinueWorkflowAsync(vm.ActionName, "很好").Wait();
                if (!ModelState.IsValid)
                {
                    vm.DoReInit();
                    return PartialView(vm);
                }
                else
                {
                    return FFResult().CloseDialog().RefreshGridRow(vm.Entity.ID);
                }
            }
        }
        #endregion

        #region Delete
        [ActionDescription("Sys.Delete")]
        public ActionResult Delete(string id)
        {
            var vm = Wtm.CreateVM<WorkflowDemoVM>(id);
            return PartialView(vm);
        }

        [ActionDescription("Sys.Delete")]
        [HttpPost]
        public ActionResult Delete(string id, IFormCollection nouse)
        {
            var vm = Wtm.CreateVM<WorkflowDemoVM>(id);
            vm.DoDelete();
            if (!ModelState.IsValid)
            {
                return PartialView(vm);
            }
            else
            {
                return FFResult().CloseDialog().RefreshGrid();
            }
        }
        #endregion

        #region Details
        [ActionDescription("Sys.Details")]
        public ActionResult Details(string id)
        {
            var vm = Wtm.CreateVM<WorkflowDemoVM>(id);
            return PartialView(vm);
        }
        #endregion

        [ActionDescription("Sys.Export")]
        [HttpPost]
        public IActionResult ExportExcel(WorkflowDemoListVM vm)
        {
            return vm.GetExportData();
        }
        [ActionDescription("提交审批")]
        public async Task<IActionResult> SubmitApprove([FromServices] ISignaler signaler,string id)
        {
            var vm = Wtm.CreateVM<WorkflowDemoVM>(id);
            var s = await vm.StartWorkflowAsync();
            if (s != null)
            {
                return FFResult().Alert("提交成功").RefreshGrid();
            }
            else
            {
                return FFResult().Alert("提交失败").RefreshGrid();
            }
        }
        [ActionDescription("回撤")]
        public async Task<IActionResult> RollbackApprove([FromServices] ISignaler signaler, string id)
        {
            var vm = Wtm.CreateVM<WorkflowDemoVM>(id);
            var s = await vm.WorkflowRollBack("操作回撤");
            if (s)
            {
                return FFResult().Alert("操作成功").RefreshGrid();
            }
            else
            {
                return FFResult().Alert("操作失败").RefreshGrid();
            }
        }
        [ActionDescription("审批")]
        public async Task<IActionResult> DoApprove(string id)
        {
            var vm = Wtm.CreateVM<WorkflowDemoVM>(id);
            vm.ActionName = "同意";
            var s = await vm.ContinueWorkflowAsync(vm.ActionName,"同意了");
            if (s?.Executed == true)
            {
                return FFResult().Alert("审批成功").RefreshGrid();
               
            }
            return FFResult().Alert($"失败：{s?.Exception?.Message?? "数据不存在呢"}").RefreshGrid();
        }
    }
}
