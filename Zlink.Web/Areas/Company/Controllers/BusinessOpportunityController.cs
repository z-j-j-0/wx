
using Microsoft.AspNetCore.Mvc.Rendering;
using Zlink.Model.Company;
using Zlink.Model.Configs;
using Zlink.ViewModel.Company.IndustryOpportunityVMs;

namespace Zlink.Web.Company.Controllers
{
    [Area("Company")]
    [ActionDescription("商务机会")]
    public partial class BusinessOpportunityController : BaseController
    {
        #region Search
        [ActionDescription("Sys.Search")]
        public ActionResult Index(ProjectStatic? Type,int? Flag)
        {
            var vm = Wtm.CreateVM<IndustryOpportunityListVM>();
            vm.Searcher.Types = ProjectTypes.Business;
            vm.List = 1;
            //vm.Searcher.ASCDESC = false;
            if (Type != null)
            {
                vm.Searcher.Type = Type;
            }
            ////在列表上做权限判断，就不用角色来了?，毕竟人少
            //if (Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "003" && Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "001")
            //{
            //    vm.Searcher.UserId = new Guid( Wtm.LoginUserInfo.UserId);
            //}
            if (Flag != null && Flag == 1 || Flag == 3 || Flag == 4)
            {
                vm.Searcher.Flag = Flag;
            }
            return PartialView(vm);
        }

        [ActionDescription("Sys.Search")]
        [HttpPost]
        public string Search(IndustryOpportunitySearcher searcher)
        {
            var vm = Wtm.CreateVM<IndustryOpportunityListVM>(passInit: true);
            if (ModelState.IsValid)
            {
                searcher.Types = ProjectTypes.Business;
                vm.Searcher = searcher;
                vm.List = 1;
                //vm.Searcher.ASCDESC = false;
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
            var vm = Wtm.CreateVM<IndustryOpportunityVM>();
            return PartialView(vm);
        }

        [HttpPost]
        [ActionDescription("Sys.Create")]
        public ActionResult Create(IndustryOpportunityVM vm)
        {
            if (!ModelState.IsValid)
            {
                return PartialView(vm);
            }
            else
            {
                vm.Entity.Types = ProjectTypes.Business;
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
            var vm = Wtm.CreateVM<IndustryOpportunityVM>(id);
            vm.Types = 1;
            vm.ParentId = id;
            vm.DoInit();
            return PartialView(vm);
        }

        [ActionDescription("Sys.Edit")]
        [HttpPost]
        [ValidateFormItemOnly]
        public ActionResult Edit(IndustryOpportunityVM vm)
        {
            if (!ModelState.IsValid)
            {
                return PartialView(vm);
            }
            else
            {
                vm.DoEdit();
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
            var vm = Wtm.CreateVM<IndustryOpportunityVM>(id);
            vm.Types = 1;
            vm.DoInit();
            return PartialView(vm);
        }

        [ActionDescription("Sys.Delete")]
        [HttpPost]
        public ActionResult Delete(string id, IFormCollection nouse)
        {
            var vm = Wtm.CreateVM<IndustryOpportunityVM>(id);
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
            var vm = Wtm.CreateVM<IndustryOpportunityVM>(id);
            vm.Types = 1;
            vm.DoInit();
            return PartialView(vm);
        }
        #endregion

        #region BatchEdit
        [HttpPost]
        [ActionDescription("Sys.BatchEdit")]
        public ActionResult BatchEdit(string[] IDs)
        {
            var vm = Wtm.CreateVM<IndustryOpportunityBatchVM>(Ids: IDs);
            vm.List = 0;
            return PartialView(vm);
        }

        [HttpPost]
        [ActionDescription("Sys.BatchEdit")]
        public ActionResult DoBatchEdit(IndustryOpportunityBatchVM vm, IFormCollection nouse)
        {
            if (!ModelState.IsValid || !vm.DoBatchEdit())
            {
                return PartialView("BatchEdit",vm);
            }
            else
            {
                return FFResult().CloseDialog().RefreshGrid().Alert(Localizer["Sys.BatchEditSuccess", vm.Ids.Length]);
            }
        }
        #endregion

        #region BatchDelete
        [HttpPost]
        [ActionDescription("Sys.BatchDelete")]
        public ActionResult BatchDelete(string[] IDs)
        {
            var vm = Wtm.CreateVM<IndustryOpportunityBatchVM>(Ids: IDs);
            return PartialView(vm);
        }

        [HttpPost]
        [ActionDescription("Sys.BatchDelete")]
        public ActionResult DoBatchDelete(IndustryOpportunityBatchVM vm, IFormCollection nouse)
        {
            if (!ModelState.IsValid || !vm.DoBatchDelete())
            {
                return PartialView("BatchDelete",vm);
            }
            else
            {
                return FFResult().CloseDialog().RefreshGrid().Alert(Localizer["Sys.BatchDeleteSuccess", vm.Ids.Length]);
            }
        }
        #endregion

        #region Import
		[ActionDescription("Sys.Import")]
        public ActionResult Import()
        {
            var vm = Wtm.CreateVM<IndustryOpportunityImportVM>();
            return PartialView(vm);
        }

        [HttpPost]
        [ActionDescription("Sys.Import")]
        public ActionResult Import(IndustryOpportunityImportVM vm, IFormCollection nouse)
        {
            vm.list = 2;
            if (vm.ErrorListVM.EntityList.Count > 0 || !vm.BatchSaveData())
            {
                return PartialView(vm);
            }
            else
            {
                return FFResult().CloseDialog().RefreshGrid().Alert(Localizer["Sys.ImportSuccess", vm.EntityList.Count.ToString()]);
            }
        }
        #endregion

        [ActionDescription("Sys.Export")]
        [HttpPost]
        public IActionResult ExportExcel(IndustryOpportunityListVM vm)
        {
            return vm.GetExportData();
        }

    }
}
