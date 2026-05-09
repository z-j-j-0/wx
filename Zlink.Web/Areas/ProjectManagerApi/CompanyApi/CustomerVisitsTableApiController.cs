using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using Zlink.Model.Company;
using Zlink.Model.Services;
using Zlink.ViewModel.Company.CustomerTableVMs;
using Zlink.ViewModel.Company.CustomerVisitsTableVMs;
using Zlink.ViewModel.Company.VisitsTableVMs;
using Zlink.ViewModel.ProjectManager.CustomerVisitsTableManager;
using Zlink.Web.Filters;

namespace Zlink.Web.Areas.ProjectManagerApi.CompanyApi
{
    /// <summary>
    /// 拜访记录Api接口
    /// </summary>
    [Api]
    [ApiController]
    [Route("api/Company/[controller]")]
    [ActionDescription("客户管理Api接口列表")]
    [AuthorizeJwt]
    [AllRights]
    public class CustomerVisitsTableApiController : BaseController
    {
        /// <summary>
        /// 拜访记录增加接口
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result DoAdd(CustomerVisitsTableVMs vm)
        {
            if (ModelState.IsValid)
            {
                //添加操作
                return vm.DoAdd();
            }
            return new Result(ResultCodes.ParameterErr, string.Join(",\n", ModelState.GetErrorString()));
        }
        /// <summary>
        /// 删除拜访记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result Delete(Guid id)
        {
            var item = DC.Set<VisitsTable>().FirstOrDefault(x => x.ID == id);
            if (item == null)
            {
                return new Result(ResultCodes.StateError, "数据不存在");
            }
            DC.DeleteEntity(item);
            DC.SaveChanges();
            return new Result();
        }
        /// <summary>
        /// 拜访管理详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result Details(Guid id)
        {
            var item = DC.Set<VisitsTable>().Include(x => x.CustomerTable).Include(x => x.User).Include(x => x.Actual_User)
                .Select(x => new {
                    ID = x.ID,
                    CustomerTableId = x.CustomerTableId,
                    CustomerTableName = x.CustomerTable.Name,
                    CustomerTablePhone = x.CustomerTable.Phone,
                    //CustomerTableType = x.CustomerTable.Type,
                    //CustomerTableTypeTxt = x.CustomerTable.Type.GetEnumDisplayName(),
                    CustomersType = x.CustomerTable.CustomersType,
                    CustomersTypeTxt = x.CustomerTable.CustomersType.GetEnumDisplayName(),
                    UserId = new
                    {
                        Value = x.UserId,
                        Text = x.User.Name,
                    },
                    Actual_UserId = new
                    {
                        Value = x.Actual_UserId,
                        Text = x.Actual_User.Name,
                    },
                    VisitDate = x.VisitDate,
                    Address = x.Address,
                    Visit_Theme = x.Visit_Theme,
                    Actual_VisitDate = x.Actual_VisitDate,
                    FeedBack = x.FeedBack,
                    Next_Visit = x.Next_Visit,
                    Flang = x.Flang,
                    Remark = x.Remark,
                    isFlag = x.isFlag,
                }).FirstOrDefault(x => x.ID == id);
            if (item == null)
            {
                return new Result(ResultCodes.StateError, "数据不存在");
            }
            return new Result<dynamic> { Data = item };
        }
        /// <summary>
        /// 获取拜访管理列表
        /// </summary>
        /// <param name="searcher"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public dynamic List(CustomerTableSearcher searcher)
        {
            var vm = Wtm.CreateVM<CustomerVisitsTableListVM>();
            if (ModelState.IsValid)
            {
                vm.Searcher = searcher;
                //在列表上做权限判断，就不用角色来了?，毕竟人少
                if (Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "003" && Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "001")
                {
                    vm.Searcher.UserId = new Guid(Wtm.LoginUserInfo.UserId);
                }
                vm.DoSearch();
                var Data = vm.EntityList.Select(x => new
                {
                    ID = x.ID,
                    CreateBy = x.CreateBy,
                    CreateTime = x.CreateTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    Name = x.Name,
                    Phone = x.Phone,
                    CustomersType = x.CustomersType,
                    CustomersTypeTxt = x.CustomersType.GetEnumDisplayName(),
                    Remark = string.IsNullOrEmpty(x.Remark) ? "" : x.Remark,
                    VisitsTableLog = DC.Set<VisitsTable>()
                    .Select(xc => new
                    {
                        ID = xc.ID,
                        CustomerTableId = xc.CustomerTableId,
                        VisitDate = xc.VisitDate,
                        Address = xc.Address,
                        Visit_Theme = xc.Visit_Theme,
                        UserId = new
                        {
                            Value = xc.UserId,
                            Text = xc.User.Name,
                        },
                        Actual_UserId = new
                        {
                            Value = xc.Actual_UserId,
                            Text = xc.Actual_User.Name,
                        },
                        Actual_VisitDate = xc.Actual_VisitDate,
                        FeedBack = xc.FeedBack,
                        Next_Visit = xc.Next_Visit,
                        Flang = xc.Flang,
                        Remark = xc.Remark,
                        isFlag = xc.isFlag,
                    }).Where(xc => xc.CustomerTableId == x.ID)
                    .OrderByDescending(xc => xc.VisitDate).ToList(),
                });
                return new
                {
                    Code = 0,
                    Msg = "成功",
                    Count = searcher.Count,
                    Page = searcher.Page,
                    PageCount = searcher.PageCount,
                    Data = Data,
                };
            }
            return new Result(ResultCodes.SystemErr, ModelState.GetErrorJson().GetFirstError());
        }
        [HttpPost("[action]")]
        public dynamic VisitsList(VisitsTableSearcher searcher)
        {
            var vm = Wtm.CreateVM<VisitsTableListVM>(passInit: true);
            if (ModelState.IsValid)
            {
                vm.Searcher = searcher;
                //在列表上做权限判断，就不用角色来了?，毕竟人少
                if (Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "003" && Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "001")
                {
                    vm.Searcher.Actual_UserId = new Guid(Wtm.LoginUserInfo.UserId);
                }
                vm.DoSearch();
                var Data = vm.EntityList.Select(xc => new
                {
                    ID = xc.ID,
                    CustomerTableId = xc.CustomerTableId,
                    CustomerTableName = xc.Name_view,
                    UserName = xc.Name_view2,
                    UserId = new
                    {
                        Text = xc.Name_view2,
                    },
                    VisitDate = xc.VisitDate,
                    Address = xc.Address,
                    Visit_Theme = xc.Visit_Theme,
                    isFlag = xc.isFlag,
                });
                return new
                {
                    Code = 0,
                    Msg = "成功",
                    Count = searcher.Count,
                    Page = searcher.Page,
                    PageCount = searcher.PageCount,
                    Data = Data,
                };
            }
            return new Result(ResultCodes.SystemErr, ModelState.GetErrorJson().GetFirstError());
        }
    }
}
