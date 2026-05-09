using DotLiquid;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;
using Quartz.Impl.Matchers;
using Senparc.Weixin;
using Senparc.Weixin.CommonAPIs;
using Senparc.Weixin.MP;
using Senparc.Weixin.MP.AdvancedAPIs;
using Senparc.Weixin.MP.AdvancedAPIs.TemplateMessage;
using Senparc.Weixin.MP.Containers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;
using Zlink.Model.Configs;
using Zlink.Model.Services;
using Zlink.ViewModel.Helpers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Zlink.ViewModel.Message.Tasks
{
    public class SendMpMessageTask : IJob
    {
        private readonly WTMContext Wtm;
        private readonly ILogger logger;

        public SendMpMessageTask(WTMContext wtm, IServiceProvider provider, ILogger<SendMpMessageTask> _logger)
        {
            Wtm = wtm;
            Wtm.SetServiceProvider(provider);
            logger = _logger;
        }
        public static void ScheduleJob(IScheduler scheduler, SendMpMessageArgs data)
        {
            scheduler.ScheduleJob(JobBuilder.Create<SendMpMessageTask>()
                .WithDescription($"发送公众号模板消息")
                .UsingJobData("arg", JsonSerializer.Serialize(data))
                .WithIdentity($"{data.OpenId}-{data.TempId}", "公众号模板消息")
                .Build(),TriggerBuilder.Create()
                .WithIdentity($"{data.OpenId}-{data.TempId}", "公众号模板消息")
                .StartAt(DateTimeOffset.Now.AddSeconds(1))
                .Build()
                );
        }
        private IDataContext DC { get => Wtm.DC; }
        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                var arg = context.JobDetail.JobDataMap.Get("arg");
                if (arg != null)
                {
                    var req = JsonSerializer.Deserialize<SendMpMessageArgs>(arg.ToString());
                    if (string.IsNullOrWhiteSpace(req.TempId))
                    {
                        return ;
                    }
                    var conf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<WechatMp>();
                    var accessToken = WxMpHelper.GetAccessToken(Wtm,conf.WxMpAppid,conf.WxMpSecret);
                    var rsp = await WxMpHelper.SendTemplateMessageAsync(accessToken.access_token, req.OpenId, req.TempId, req.Url, req.Params, req.WxApp);
                    //var rsp = await TemplateApi.SendTemplateMessageAsync(accessToken.access_token, req.OpenId, req.TempId, req.Url, req.Params, req.WxApp);
                    if (rsp.errcode != Helpers.ReturnCode.请求成功)
                    {
                        logger.LogError($"{rsp.errcode},{rsp.errmsg}");
                    }
                }
            }
            catch(Exception ex)
            {
                logger.LogError(ex,ex.Message);
                JobExecutionException jobExecution = new JobExecutionException(ex);
                //如果是发送微信的access_token失效了，清除缓存重新重启任务
                if (ex.Message.Contains("access_token"))
                {
                    var conf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<WechatMp>();
                    Wtm.ServiceProvider.GetService<IDistributedCache>().Delete("wxMp_" + conf.WxMpAppid);
                    jobExecution.RefireImmediately = true;//立即重新执行任务
                    throw jobExecution;
                }
                jobExecution.RefireImmediately = false;//立即重新执行任务
                throw jobExecution;
            }
            //Console.WriteLine($"{DateTime.Now} DemoTask  执行 {context.JobDetail.Key.Name},{context.NextFireTimeUtc}");
            //Console.WriteLine($"wtm.DC:{Wtm.DC.GetHashCode()}");
        }
        public class SendMpMessageArgs { 
            public string OpenId { get; set; }
            public string TempId { get; set; }
            public WxOpenTemplateMessage Params { get; set; }
            public string Url { get; set; }
            public TemplateModel_MiniProgram? WxApp { get; set; }
        }
        public class WxOpenTemplateMessage
        {
            public TemplateDataItem first { get; set; }
            public TemplateDataItem keyword1 { get; set; }
            public TemplateDataItem keyword2 { get; set; }
            public TemplateDataItem keyword3 { get; set; }
            public TemplateDataItem keyword4 { get; set; }
            public TemplateDataItem keyword5 { get; set; }

            public TemplateDataItem thing2 { get; set; }
            public TemplateDataItem thing10 { get; set; }
            public TemplateDataItem thing11 { get; set; }
            public TemplateDataItem time3 { get; set; }
            public TemplateDataItem time12 { get; set; }
            public TemplateDataItem phone_number8 { get; set; }
            public TemplateDataItem remark { get; set; }
            public TemplateDataItem const7 { get; set; }
        }
    }
}
