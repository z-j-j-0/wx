using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;
using Senparc.Weixin.MP.AdvancedAPIs.TemplateMessage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zlink.Model.Accounts;
using Zlink.Model.Company;
using Zlink.Model.Configs;
using Zlink.Model.Services;
using Zlink.ViewModel.ProjectManager.HomeDaiBanManager;
using static Zlink.ViewModel.Message.Tasks.SendMpMessageTask;

namespace Zlink.ViewModel.Message.Tasks
{
    /// <summary>
    /// 定时任务提醒明天待拜访的（满足当日需要拜访+还未拜访的，每天9:00提醒）
    /// </summary>
    public class AutoDaiBanTiFyTask : IJob
    {
        private readonly WTMContext Wtm;
        private readonly ILogger logger;
        private Configs ConfigInfo { get => Wtm?.ConfigInfo; }
        public AutoDaiBanTiFyTask(WTMContext wtm, IServiceProvider provider, ILogger<AutoDaiBanTiFyTask> _logger)
        {
            Wtm = wtm;
            Wtm.SetServiceProvider(provider);
            logger = _logger;
        }
        public static void ScheduleJob(IScheduler scheduler, string leaveId)
        {
            scheduler.ScheduleJob(JobBuilder.Create<AutoDaiBanTiFyTask>()
                    .WithDescription($"提醒明天待拜访自动提醒处理")
                    .UsingJobData("arg", leaveId)
                    .WithIdentity($"AutoDaiBanTiFyTask-{DateTime.Now.Ticks}", "提醒明天待拜访")
                    .Build(), TriggerBuilder.Create()
                    .WithIdentity($"AutoDaiBanTiFyTask-{DateTime.Now.Ticks}", "提醒明天待拜访")
                    .StartAt(DateTimeOffset.Now.AddSeconds(1))
                    .Build()
                    );
        }
        public Task Execute(IJobExecutionContext context)
        {
            var arg = context.JobDetail.JobDataMap.Get("arg");
            var query = Wtm.DC.Set<VisitsTable>()
                .Include(x => x.CustomerTable)
                .Include(x => x.User)
                .Where(x => DateTime.Now.AddDays(1).Date >= x.VisitDate.Date && DateTime.Now.Date <= x.VisitDate.Date).ToList();
            foreach (var item in query)
            {
                var schedulerFactory = Wtm.ServiceProvider.GetRequiredService<ISchedulerFactory>();
                var scheduler = schedulerFactory.GetScheduler().Result;
                if (scheduler != null)
                {
                    var oauth = Wtm.DC.Set<Oauth>().AsNoTracking().FirstOrDefault(x => x.TargetUserId == item.UserId && x.Source == Oauth.WxMp);
                    var confMP = Wtm.ServiceProvider.GetService<IKVConfService>().Get<WechatMp>();
                    if (oauth != null)
                    {
                        var mreq = new SendMpMessageArgs
                        {
                            OpenId = oauth.OpenId,
                            TempId = confMP.MpPending,
                            //Url = $"{ConfigInfo.AppSettings["H5Url"]}/pages/mpredirect?url=/pages/index/index?status=Created",
                            Url = $"{ConfigInfo.AppSettings["H5Url"]}/pages/index/index?status=Created",
                            Params = new WxOpenTemplateMessage
                            {
                                thing10 = new TemplateDataItem($"{item.User.Name}"),
                                thing2 = new TemplateDataItem($"{item.CustomerTable.Name}"),
                                phone_number8 = new TemplateDataItem($"{item.CustomerTable.Phone}"),
                                time3 = new TemplateDataItem(item.VisitDate.ToString("yyyy年MM月dd日 HH:mm:ss")),
                                const7 = new TemplateDataItem($"{item.Remark}"),
                                remark = new TemplateDataItem("请您尽快提交！可以点击进入"),
                            }
                        };
                        SendMpMessageTask.ScheduleJob(scheduler, mreq);
                    }
                }
            }
                return Task.CompletedTask;
        }
    }
}
