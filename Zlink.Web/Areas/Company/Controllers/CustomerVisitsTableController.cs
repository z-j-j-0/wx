using Microsoft.AspNetCore.Mvc;
using Zlink.ViewModel.Company.CustomerTableVMs;
using Zlink.ViewModel.Company.CustomerVisitsTableVMs;

namespace Zlink.Web.Areas.Company.Controllers
{
    [Area("Company")]
    [ActionDescription("拜访管理")]
    public class CustomerVisitsTableController : BaseController
    {
        #region Search
        [ActionDescription("Sys.Search")]
        public ActionResult Index(bool? Today)
        {
            var vm = Wtm.CreateVM<CustomerVisitsTableListVM>();
            vm.Searcher.Today = Today;
            //在列表上做权限判断，就不用角色来了?，毕竟人少
            if (Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "003" && Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "001")
            {
                vm.Searcher.UserId = new Guid(Wtm.LoginUserInfo.UserId);
            }
            return PartialView(vm);
        }

        [ActionDescription("Sys.Search")]
        [HttpPost]
        public string Search(CustomerTableSearcher searcher)
        {
            var vm = Wtm.CreateVM<CustomerVisitsTableListVM>(passInit: true);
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
        #region Edit
        [ActionDescription("Sys.Edit")]
        public ActionResult Edit(string id)
        {
            var vm = Wtm.CreateVM<CustomerTableVM>(id);
            return PartialView(vm);
        }

        [ActionDescription("Sys.Edit")]
        [HttpPost]
        [ValidateFormItemOnly]
        public ActionResult Edit(CustomerTableVM vm)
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
        #region Details
        [ActionDescription("Sys.Details")]
        public ActionResult Details(string id)
        {
            var vm = Wtm.CreateVM<CustomerTableVM>(id);
            return PartialView(vm);
        }
        #endregion
    }
}
