namespace Zlink.Extensions
{
    /// <summary>
    /// 登录锁检测
    /// </summary>
    public static class LoginLimitCheckExtension
    {
        private static string GetRemoteIpAddressFull(HttpContext self)
        {
            string ip = self.Connection.RemoteIpAddress.MapToIPv4().ToString();
            if (self.Request.Headers.ContainsKey("X-Real-IP"))
            {
                ip = self.Request.Headers["X-Real-IP"].ToString();
            }
            else if (self.Request.Headers.ContainsKey("X-Forwarded-For"))
            {
                ip = self.Request.Headers["X-Forwarded-For"].ToString();
            }
            return ip;
        }
        private static string GetIp(HttpContext context)
        {
            var ip = GetRemoteIpAddressFull(context).Replace(".", "_").Replace(":", "");
            return ip;
        }
        /// <summary>
        /// 检测IP是不是被锁定返回true表示错误太多了。ip
        /// ip 锁定后必须等待到时间才会解锁
        /// </summary>
        /// <param name="context"></param>
        /// <param name="maxTimes"></param>
        /// <returns></returns>
        public static bool IpLocked(this BaseController context, int maxTimes = 50)
        {
            int errorCount = context.Cache.Get<int>($"IPLock_{GetIp(context.HttpContext)}");
            return errorCount > maxTimes;
        }
        /// <summary>
        /// 添加ip的错误次数
        /// </summary>
        /// <param name="context"></param>
        /// <param name="lockSec">锁定的时间</param>
        public static void AddIpLock(this BaseController context, int lockSec = 600)
        {
            int errorCount = context.Cache.Get<int>($"IPLock_{GetIp(context.HttpContext)}");
            context.Cache.Add($"IPLock_{GetIp(context.HttpContext)}", errorCount + 1, new DistributedCacheEntryOptions { AbsoluteExpiration = DateTimeOffset.Now.AddSeconds(lockSec) });

        }
        /// <summary>
        /// 判断账号是否因为错误次数太多而被锁定
        /// </summary>
        /// <param name="context"></param>
        /// <param name="userName"></param>
        /// <param name="maxTimes"></param>
        /// <returns></returns>
        public static bool AccountLocked(this BaseController context, string userName, int maxTimes = 5)
        {
            int errorCount = context.Cache.Get<int>($"AccountLocked_{userName}");
            return errorCount > maxTimes;
        }
        /// <summary>
        /// 添加账号的错误次数
        /// </summary>
        /// <param name="context"></param>
        /// <param name="lockSec"></param>
        public static void AddAccountLocke(this BaseController context, string userName, int lockSec = 360)
        {
            int errorCount = context.Cache.Get<int>($"AccountLocked_{userName}");
            context.Cache.Add($"AccountLocked_{userName}", errorCount + 1, new DistributedCacheEntryOptions { AbsoluteExpiration = DateTimeOffset.Now.AddSeconds(lockSec) });

        }
        /// <summary>
        /// 清除账号的锁定
        /// </summary>
        /// <param name="context"></param>
        /// <param name="userName"></param>
        public static void CleanAccountLock(this BaseController context, string userName)
        {
            context.Cache.Delete($"AccountLocked_{userName}");
        }

        //baseapicontroller

        /// <summary>
        /// 检测IP是不是被锁定返回true表示错误太多了。ip
        /// ip 锁定后必须等待到时间才会解锁
        /// </summary>
        /// <param name="context"></param>
        /// <param name="maxTimes"></param>
        /// <returns></returns>
        public static bool IpLocked(this BaseApiController context, int maxTimes = 50)
        {
            int errorCount = context.Cache.Get<int>($"IPLock_{GetIp(context.HttpContext)}");
            return errorCount > maxTimes;
        }
        /// <summary>
        /// 添加ip的错误次数
        /// </summary>
        /// <param name="context"></param>
        /// <param name="lockSec">锁定的时间</param>
        public static void AddIpLock(this BaseApiController context, int lockSec = 600)
        {
            int errorCount = context.Cache.Get<int>($"IPLock_{GetIp(context.HttpContext)}");
            context.Cache.Add($"IPLock_{GetIp(context.HttpContext)}", errorCount + 1, new DistributedCacheEntryOptions { AbsoluteExpiration = DateTimeOffset.Now.AddSeconds(lockSec) });

        }
        /// <summary>
        /// 判断账号是否因为错误次数太多而被锁定
        /// </summary>
        /// <param name="context"></param>
        /// <param name="userName"></param>
        /// <param name="maxTimes"></param>
        /// <returns></returns>
        public static bool AccountLocked(this BaseApiController context, string userName, int maxTimes = 5)
        {
            int errorCount = context.Cache.Get<int>($"AccountLocked_{userName}");
            return errorCount > maxTimes;
        }
        /// <summary>
        /// 添加账号的错误次数
        /// </summary>
        /// <param name="context"></param>
        /// <param name="lockSec"></param>
        public static void AddAccountLocke(this BaseApiController context, string userName, int lockSec = 360)
        {
            int errorCount = context.Cache.Get<int>($"AccountLocked_{userName}");
            context.Cache.Add($"AccountLocked_{userName}", errorCount + 1, new DistributedCacheEntryOptions { AbsoluteExpiration = DateTimeOffset.Now.AddSeconds(lockSec) });

        }
        /// <summary>
        /// 清除账号的锁定
        /// </summary>
        /// <param name="context"></param>
        /// <param name="userName"></param>
        public static void CleanAccountLock(this BaseApiController context, string userName)
        {
            context.Cache.Delete($"AccountLocked_{userName}");
        }
    }
}
