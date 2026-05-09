using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using Zlink.Model.Account;
using Zlink.Model.Company;
using Zlink.Model.Services;
using Zlink.Web.Filters;

namespace Zlink.Web.Areas.ProjectManagerApi.SettingApi
{
    /// <summary>
    /// 选项下拉Api接口
    /// </summary>
    [Api]
    [ApiController]
    [Route("api/setting")]
    [ActionDescription("用户AppApi登录")]
    [AuthorizeJwt]
    [AllRights]
    public class SettingTabApiController : BaseApiController
    {
        /// <summary>
        /// 选项下拉
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        [Public]
        [AllowAnonymous]
        public Result SettingTabList()
        {
            var customerType = typeof(CustomerType).ToListItems();
            var customerRankType = typeof(CustomerRankType).ToListItems();
            var userList = DC.Set<FrameworkUser>().AsNoTracking().Select(x => new { Text = x.Name,Value = x.ID }).ToList();
            var CompanyList = DC.Set<CompanyInfo>().AsNoTracking().Select(x => new { Text = x.Name, Value = x.ID }).ToList();
            var customerTableList = DC.Set<CustomerTable>().AsNoTracking().Select(x => new { Text = x.Name, Value = x.ID }).ToList();
            var projectStatic = typeof(ProjectStatic).ToListItems();
            return new Result<dynamic>() { Data = new { customerType, customerRankType, userList, CompanyList, projectStatic, customerTableList } };
        }
    }
}
