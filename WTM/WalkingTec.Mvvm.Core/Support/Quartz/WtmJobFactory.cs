using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quartz;
using Quartz.Spi;

namespace WalkingTec.Mvvm.Core.Support.Quartz
{
    [Obsolete("定时任务已经自定义，请不要使用WTM自带的", error: true)]
    public class WtmJobFactory : IJobFactory
    {
        public IJob NewJob(TriggerFiredBundle bundle, IScheduler scheduler)
        {
            var rv = Activator.CreateInstance(bundle.JobDetail.GetType()) as IJob;
            return rv;
        }

        public void ReturnJob(IJob job)
        {
            throw new NotImplementedException();
        }
    }
}
