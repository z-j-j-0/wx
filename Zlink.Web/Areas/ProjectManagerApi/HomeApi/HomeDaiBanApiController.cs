using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Ocsp;
using Quartz;
using WalkingTec.Mvvm.Core;
using Zlink.Model.Company;
using Zlink.Model.Services;
using Zlink.ViewModel.Company.CustomerVisitsTableVMs;
using Zlink.ViewModel.Company.IndustryOpportunityVMs;
using Zlink.ViewModel.Message.Tasks;
using Zlink.ViewModel.ProjectManager.CustomerTableManage;
using Zlink.ViewModel.ProjectManager.HomeDaiBanManager;
using Zlink.Web.Filters;

namespace Zlink.Web.Areas.ProjectManagerApi.HomeApi
{
    /// <summary>
    /// 首页待办Api接口
    /// </summary>
    [Api]
    [ApiController]
    [Route("api/home/[controller]")]
    [ActionDescription("首页待办Api接口列表")]
    [AuthorizeJwt]
    [AllRights]
    public class HomeDaiBanApiController : BaseApiController
    {
        /// <summary>
        /// 首页拜访记录待办Api接口,今天跟未来一天
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result DoDaiBan()
        {
            Guid? uId = null;
            //在列表上做权限判断，就不用角色来了?，毕竟人少,领导和超级管理员角色看全部，不需要限制自己的数据
            if (Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "003" && Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "001")
            {
                uId = new Guid(Wtm.LoginUserInfo.UserId);
            }
            var vm = Wtm.CreateVM<CustomerVisitsTableListVM>();
            //在列表上做权限判断，就不用角色来了?，毕竟人少
            if (Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "003" && Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "001")
            {
                vm.Searcher.UserId = new Guid(Wtm.LoginUserInfo.UserId);
            }
            vm.Searcher.Today = true;
            vm.NeedPage = false;
            vm.DoSearch();
            //待推进
            var vm1 = Wtm.CreateVM<IndustryOpportunityListVM>();
            vm1.Searcher.Flag = 4;
            vm1.DoSearch();
            var count1 = vm1.GetSearchQuery().Count();
            //未来机会
            //预计开始时间（前三个月提醒）
            vm1.Searcher.Type = ProjectStatic.End;
            vm1.Searcher.Flag = 3;
            vm1.DoSearch();
            var count2 = vm1.GetSearchQuery().Count();
            //待调查
            vm1.Searcher.Type = ProjectStatic.Objective;
            vm1.Searcher.Flag = null;
            var count3 = vm1.GetSearchQuery().Count();

            //未计划
            //（可争取、可跟进、可落地这个三个类型的项目，没有做推进记录，或者推进记录已过期的）
            vm1.Searcher.Type = null;
            vm1.Searcher.Flag = 1;
            var count4 = vm1.GetSearchQuery().Count();
            var data = new
            {
                DaiBanNum = new { Text = "待拜访",Value = vm.EntityList.Count },
                PropelNum = new { Text = "待推进", Value = count1 },
                FutureNum = new { Text = "未来机会", Value = count2 },
                SurveyNum = new { Text = "待调查", Value = count3 },
                UnplannedNum = new { Text = "未计划", Value = count4 },
            };
            return  new Result<dynamic> { Data = data };
        }
        /// <summary>
        /// 首页拜访记录待办Api接口,今天跟未来一天
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result DoDaiBanList(HomeDaiBanSearcher searcher)
        {
            var vm = Wtm.CreateVM<HomeDaiBanListVM>();
            //在列表上做权限判断，就不用角色来了?，毕竟人少
            if (Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "003" && Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "001")
            {
                vm.Searcher.UserId = new Guid(Wtm.LoginUserInfo.UserId);
            }
            vm.DoSearch();
            return vm.GetApiResult();
        }
        [Public]
        [HttpPost("[action]")]
        public Result DoDai()
        {
            var schedulerFactory = Wtm.ServiceProvider.GetRequiredService<ISchedulerFactory>();
            var scheduler = schedulerFactory.GetScheduler().Result;
            if (scheduler != null)
            {
                var jsonOption = new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
                AutoDaiBanTiFyTask.ScheduleJob(scheduler,"");
            }
            return new Result();
        }
    }
}
