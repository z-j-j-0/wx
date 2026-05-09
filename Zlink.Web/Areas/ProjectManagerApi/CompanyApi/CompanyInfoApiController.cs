using Microsoft.AspNetCore.Mvc;
using Zlink.Model.Company;
using Zlink.Model.Services;
using Zlink.ViewModel.Company.CompanyInfoVMs;
using Zlink.ViewModel.Company.IndustryOpportunityVMs;
using Zlink.ViewModel.ProjectManager.CompanyInfoManager;
using Zlink.Web.Filters;

namespace Zlink.Web.Areas.ProjectManagerApi.CompanyApi
{
    /// <summary>
    /// 单位管理Api接口
    /// </summary>
    [Api]
    [ApiController]
    [Route("api/companyInfo")]
    [ActionDescription("单位管理Api接口列表")]
    [AuthorizeJwt]
    [AllRights]
    public class CompanyInfoApiController : BaseApiController
    {
        [HttpPost("[action]")]
        public Result DoAdd(CompanyInfoVMs vm)
        {
            if (ModelState.IsValid)
            {
                //添加修改操作
                return vm.DoAdd();
            }
            return new Result(ResultCodes.ParameterErr, string.Join(",\n", ModelState.GetErrorString()));
        }
        /// <summary>
        /// 删除单位管理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result DoDelete(Guid id)
        {
            var item = DC.Set<CompanyInfo>().FirstOrDefault(x => x.ID == id);
            if (item == null)
            {
                return new Result(ResultCodes.StateError, "数据不存在");
            }
            DC.DeleteEntity(item);
            DC.SaveChanges();
            return new Result();
        }
        /// <summary>
        /// 单位管理详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result DoDetails(Guid id)
        {
            var item = DC.Set<CompanyInfo>()
                .Select(x => new {
                    ID = x.ID,
                    Name = x.Name,
                    Type = x.Type,
                    TypeTxt = x.Type.GetEnumDisplayName(),
                    x.Address,
                }).FirstOrDefault(x => x.ID == id);
            if (item == null)
            {
                return new Result(ResultCodes.StateError, "数据不存在");
            }
            return new Result<dynamic> { Data = item };
        }
        /// <summary>
        /// 获取单位管理列表
        /// </summary>
        /// <param name="searcher"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public dynamic DoList(CompanyInfoSearcher searcher)
        {
            var vm = Wtm.CreateVM<CompanyInfoListVM>(passInit: true);
            if (ModelState.IsValid)
            {
                vm.Searcher = searcher;
                return vm.GetApiResult();
            }
            else
            {
                return vm.GetError();
            }
        }
    }
}
