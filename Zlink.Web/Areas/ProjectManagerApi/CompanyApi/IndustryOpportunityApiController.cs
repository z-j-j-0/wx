using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Zlink.Model.Company;
using Zlink.Model.Services;
using Zlink.ViewModel.Company.IndustryOpportunityVMs;
using Zlink.ViewModel.ProjectManager.IndustryOpportunityManage;
using Zlink.Web.Filters;

namespace Zlink.Web.Areas.ProjectManagerApi.CompanyApi
{
    /// <summary>
    /// 行业机会Api接口
    /// </summary>
    [Api]
    [ApiController]
    [Route("api/Company/[controller]")]
    [ActionDescription("行业机会Api接口列表")]
    [AuthorizeJwt]
    [AllRights]
    public class IndustryOpportunityController : BaseApiController
    {
        /// <summary>
        /// 行业机会增加接口
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result DoAdd(IndustryOpportunityVMs vm)
        {
            if (ModelState.IsValid)
            {
                //添加签到操作
                return vm.DoAdd();
            }
            return new Result(ResultCodes.ParameterErr, string.Join(",\n", ModelState.GetErrorString()));
        }
        /// <summary>
        /// 删除行业机会
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result Delete(Guid id)
        {
            var item = DC.Set<IndustryOpportunity>().Include(x => x.Log).FirstOrDefault(x => x.ID == id);
            if (item == null)
            {
                return new Result(ResultCodes.StateError, "数据不存在");
            }
            DC.DeleteEntity(item);
            DC.SaveChanges();
            return new Result();
        }
        /// <summary>
        /// 行业机会详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result Details(Guid id)
        {
            var item = DC.Set<IndustryOpportunity>().Include(x => x.Log).Include(x => x.Files)
                .Select(x => new {
                    ID = x.ID,
                    Log = DC.Set<IndustryOpportunityLog>().Include(xc => xc.LogFiles).Where(xc => xc.IndustryOpportunityId == x.ID).OrderByDescending(xc => xc.CreateTime).ToList(),
                    Name = x.Name,
                    Type = x.Type,
                    TypeTxt = x.Type.GetEnumDisplayName(),
                    Types = x.Types,
                    TypesTxt = x.Types.GetEnumDisplayName(),
                    Remark = x.Remark,
                    Files = x.Files,
                })
                .FirstOrDefault(x => x.ID == id);
            if (item == null)
            {
                return new Result(ResultCodes.StateError, "数据不存在");
            }
            return new Result<dynamic> { Data = item };
        }
        /// <summary>
        /// 获取行业机会列表
        /// </summary>
        /// <param name="searcher"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public dynamic List(IndustryOpportunitySearcher searcher)
        {
            var vm = Wtm.CreateVM<IndustryOpportunityListVM>();
            if (ModelState.IsValid)
            {
                vm.Searcher = searcher;
                vm.Searcher.Types = ProjectTypes.Industry;
                vm.DoSearch();
                //return vm.GetApiResult();
                return new
                {
                    Code = 0,
                    Msg = "成功",
                    Count = searcher.Count,
                    Page = searcher.Page,
                    PageCount = searcher.PageCount,
                    Data = vm.EntityList.Select(x => new
                    {
                        ID=x.ID,
                        CreateBy = x.CreateBy,
                        CreateTime = x.CreateTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                        Name = x.Name,
                        Type = x.Type,
                        TypeTxt = x.Type.GetEnumDisplayName(),
                        Remark = string.IsNullOrEmpty(x.Remark) ? "" : x.Remark,
                        Log = x.Log,
                    })
                };
            }
            return new Result(ResultCodes.SystemErr, ModelState.GetErrorJson().GetFirstError());
        }
        /// <summary>
        /// 类型列表
        /// </summary>
        /// <param name="searcher"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        [Public]
        public Result ProjectTypeList()
        {
            var AllAuditStatus = new List<ComboSelectListItem>();
            AllAuditStatus =  typeof(ProjectStatic).ToListItems();
            return new Result<dynamic> { Data = AllAuditStatus };
        }
        /// <summary>
        /// 日志修改，提交id和备注
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result UpdateLog(IndustryOpportunityLogVMs vm)
        {
            if (ModelState.IsValid)
            {
                //添加签到操作
                return vm.DoAdd();
            }
            return new Result(ResultCodes.ParameterErr, string.Join(",\n", ModelState.GetErrorString()));
        }
        /// <summary>
        /// 日志详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result UpdateLogDetails(Guid id)
        {
            var item = DC.Set<IndustryOpportunityLog>().Include(xc => xc.LogFiles).FirstOrDefault(xc => xc.ID == id);

            if (item == null)
            {
                return new Result(ResultCodes.StateError, "数据不存在");
            }
            return new Result<dynamic> { Data = item };
        }
        /// <summary>
        /// 删除日志
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result UpdateLogDelete(Guid id)
        {
            var item = DC.Set<IndustryOpportunityLog>().FirstOrDefault(xc => xc.ID == id);

            if (item == null)
            {
                return new Result(ResultCodes.StateError, "数据不存在");
            }
            DC.DeleteEntity(item);
            DC.SaveChanges();
            return new Result();
        }
    }
}
