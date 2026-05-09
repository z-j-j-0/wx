using Esprima;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using Zlink.Model.Company;
using Zlink.Model.Services;
using Zlink.ViewModel.Company.CompanyInfoVMs;
using Zlink.ViewModel.Company.CustomerTableVMs;
using Zlink.ViewModel.Company.IndustryOpportunityVMs;
using Zlink.ViewModel.ProjectManager.CustomerTableManage;
using Zlink.ViewModel.ProjectManager.IndustryOpportunityManage;
using Zlink.Web.Filters;

namespace Zlink.Web.Areas.ProjectManagerApi.CompanyApi
{
    /// <summary>
    /// 客户管理Api接口
    /// </summary>
    [Api]
    [ApiController]
    [Route("api/Company/[controller]")]
    [ActionDescription("客户管理Api接口列表")]
    [AuthorizeJwt]
    [AllRights]
    public class CustomerTableApiController : BaseApiController
    {
        /// <summary>
        /// 客户管理增加接口
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result DoAdd(CustomerTableVMs vm)
        {
            if (ModelState.IsValid)
            {
                //添加操作
                return vm.DoAdd();
            }
            return new Result(ResultCodes.ParameterErr, string.Join(",\n", ModelState.GetErrorString()));
        }
        /// <summary>
        /// 删除客户管理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result Delete(Guid id)
        {
            var item = DC.Set<CustomerTable>().Include(x => x.CompanyInfo).FirstOrDefault(x => x.ID == id);
            if (item == null)
            {
                return new Result(ResultCodes.StateError, "数据不存在");
            }
            DC.DeleteEntity(item);
            DC.SaveChanges();
            return new Result();
        }
        /// <summary>
        /// 客户管理详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result Details(Guid id)
        {
            var item = DC.Set<CustomerTable>().Include(x => x.CompanyInfo)
                .Select(x => new {
                    ID = x.ID,
                    Name = x.Name,
                    Phone = x.Phone,
                    CustomersType = x.CustomersType,
                    CustomersTypeTxt = x.CustomersType.GetEnumDisplayName(),
                    CompanyInfoId =x.CompanyInfoId,
                    CompanyInfoName = x.CompanyInfo.Name,
                    Department = x.Department,
                    Position = x.Position,
                    Customer_level = x.Customer_level,
                    Remark = x.Remark,
                    VisitsTableLog = DC.Set<VisitsTable>()
                    .Select(xc => new
                    {
                        ID = xc.ID,
                        CustomerTableId = xc.CustomerTableId,
                        VisitDate = xc.VisitDate,
                        Address = xc.Address,
                        Visit_Theme = xc.Visit_Theme,
                        UserId =new {
                            Value = xc.UserId,
                            Text = xc.User.Name,
                        },
                        Actual_UserId = new {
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
                }).FirstOrDefault(x => x.ID == id);
            if (item == null)
            {
                return new Result(ResultCodes.StateError, "数据不存在");
            }
            return new Result<dynamic> { Data = item };
        }
        /// <summary>
        /// 获取客户管理列表
        /// </summary>
        /// <param name="searcher"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public dynamic List(CustomerTableSearcher searcher)
        {
            var vm = Wtm.CreateVM<CustomerTableListVM>();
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
                    Name = x.Name,
                    Phone = x.Phone,
                    CustomersType = x.CustomersType,
                    CustomersTypeTxt = x.CustomersType.GetEnumDisplayName(),
                    CompanyInfoId = x.CompanyInfoId,
                    CompanyInfoName = x.Name_view,
                    Department = x.Department,
                    Position = x.Position,
                    Customer_level = x.Customer_level,
                    Remark = string.IsNullOrEmpty(x.Remark) ? "" : x.Remark,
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
