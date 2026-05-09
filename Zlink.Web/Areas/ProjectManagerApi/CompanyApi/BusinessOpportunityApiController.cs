using AutoMapper.Execution;
using Jint.Runtime;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Zlink.Model.Company;
using Zlink.Model.Services;
using Zlink.ViewModel.Company.CompanyInfoVMs;
using Zlink.ViewModel.Company.IndustryOpportunityLogVMs;
using Zlink.ViewModel.Company.IndustryOpportunityVMs;
using Zlink.ViewModel.ProjectManager.IndustryOpportunityManage;
using Zlink.Web.Filters;

namespace Zlink.Web.Areas.ProjectManagerApi.CompanyApi
{
    /// <summary>
    /// 商业机会Api接口
    /// </summary>
    [Api]
    [ApiController]
    [Route("api/Company/[controller]")]
    [ActionDescription("商业机会Api接口列表")]
    [AuthorizeJwt]
    [AllRights]
    public class BusinessOpportunityController : BaseApiController
    {
        /// <summary>
        /// 商业机会增加接口
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result DoAdd(BusinessOpportunityVMs vm)
        {
            if (ModelState.IsValid)
            {
                //添加签到操作
                return vm.DoAdd();
            }
            return new Result(ResultCodes.ParameterErr, string.Join(",\n", ModelState.GetErrorString()));
        }
        /// <summary>
        /// 删除商业机会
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
        /// 商业机会详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result Details(Guid id)
        {
            var item = DC.Set<IndustryOpportunity>().Include(x => x.Log).Include(x => x.User).Include(x => x.Actual_User).Include(x => x.Files)
                .Select(x => new {
                    ID = x.ID,
                    Log = DC.Set<IndustryOpportunityLog>().Include(xc => xc.LogFiles).Where(xc => xc.IndustryOpportunityId == x.ID).OrderByDescending(xc => xc.CreateTime).ToList(),
                    Name = x.Name,
                    IndustryType = x.IndustryType,
                    IndustryTypeTxt = x.IndustryType == null ? null : x.IndustryType.GetEnumDisplayName(),
                    Type = x.Type,
                    TypeTxt = x.Type == null ? null : x.Type.GetEnumDisplayName(),
                    Types = x.Types,
                    TypesTxt = x.Types == null ? null : x.Types.GetEnumDisplayName(),
                    Source = x.Source,
                    Remark = x.Remark,
                    CompanyInfoId = x.CompanyInfoId,
                    CompanyName = x.CompanyName,
                    Phone = x.Phone,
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
                    Members = x.Members,
                    Files = x.Files,
            }).FirstOrDefault(x => x.ID == id);
            if (item == null)
            {
                return new Result(ResultCodes.StateError, "数据不存在");
            }
            return new Result<dynamic> { Data = item };
        }
        /// <summary>
        /// 获取商业机会列表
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
                //vm.Searcher.Types = ProjectTypes.Business;
                vm.DoSearch();
                var Data = vm.EntityList.Select(x => new
                {
                    ID = x.ID,
                    CreateBy = x.CreateBy,
                    CreateTime = x.CreateTime == null? null:x.CreateTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    Name = x.Name,
                    IndustryType = x.IndustryType,
                    IndustryTypeTxt = x.IndustryType == null ? null : x.IndustryType.GetEnumDisplayName(),
                    Type = x.Type,
                    TypeTxt = x.Type == null ? null:x.Type.GetEnumDisplayName(),
                    Remark = string.IsNullOrEmpty(x.Remark) ? "" : x.Remark,
                    Log = x.Log.OrderByDescending(x => x.CreateTime),
                    Source = x.Source,
                    CompanyInfoName = x.CompanyInfoName,
                    CompanyName = x.CompanyName,
                    Phone = x.Phone,
                    Members = x.Members,
                    UserName = x.UserName,
                    Actual_UserName = x.Actual_UserName,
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
        /// <summary>
        /// 日志列表
        /// </summary>
        /// <param name="searcher"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result ListLog(IndustryOpportunityLogSearcher searcher)
        {
            var vm = Wtm.CreateVM<IndustryOpportunityLogListVM>(passInit: true);
            if (ModelState.IsValid)
            {
                vm.Searcher = searcher;
                vm.DoSearch();
                return vm.GetApiResult();
            }
            return new Result(ResultCodes.SystemErr, ModelState.GetErrorJson().GetFirstError());

        }

        /// <summary>
        /// 日志修改，提交id和备注
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result UpdateLog(BusinessOpportunityLogVMs vm)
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
            var item = DC.Set<IndustryOpportunityLog>().Include(x => x.IndustryOpportunity).Include(xc => xc.LogFiles).Include(x => x.User).FirstOrDefault(xc => xc.ID == id);

            if (item == null)
            {
                return new Result(ResultCodes.StateError, "数据不存在");
            }
            var data = new
            {
                ID = item.ID,
                IndustryOpportunityId = item.IndustryOpportunityId,
                IndustryOpportunity = new { Name = item.IndustryOpportunity.Name },
                RecordTheme = item.RecordTheme,
                RecordTime = item.RecordTime,
                UserId = item.UserId,
                User = new { Name = item.User.Name },
                Effect = item.Effect,
                FeedBack = item.FeedBack,
                Remark = item.Remark,
                LogFiles = item.LogFiles.Select(x => new { x.ID,x.FileId}),
                isFlag = item.isFlag,
                CreateTime = item.CreateTime,
                CreateBy = item.CreateBy,
                UpdateTime = item.UpdateTime,
                UpdateBy = item.UpdateBy
            };
            return new Result<dynamic> { Data = data };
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
