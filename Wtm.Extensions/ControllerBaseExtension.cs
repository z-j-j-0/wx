using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using WalkingTec.Mvvm.Core;
using Zlink.Model.Utils;
using WalkingTec.Mvvm.Core.Extensions;
namespace Wtm.Extensions
{
    public static class ControllerBaseExtension
    {
        private static string  _sexWxSsion(IDistributedCache cache, IDictionary<string, string> session)
        {
            if (!session.ContainsKey("openid"))
            {
                throw new ArgumentOutOfRangeException("session", "必须包含openid");
            }
            var key = Utils.GetMD5String(session["openid"]);
            cache.Add(key, session, new DistributedCacheEntryOptions { AbsoluteExpiration = DateTime.Now.AddDays(3) });
            int retry = 5;
            while (retry-->0)
            {
                var exist=cache.Get<IDictionary<string, string>>(key);
                if (exist != null)
                {
                    break;
                }
                else
                {
                    cache.Add(key, session, new DistributedCacheEntryOptions { AbsoluteExpiration = DateTime.Now.AddDays(3) });
                }
            }
            return key;
        }
        /// <summary>
        /// 存储微信小程序登录得到的session,有效期3天
        /// </summary>
        /// <param name="self"></param>
        /// <param name="session"></param>
        /// <returns></returns>
        public static string SetWxSession(this WTMContext self, IDictionary<string, string> session)
        {
            var Cache = (IDistributedCache)self.ServiceProvider.GetService(typeof(IDistributedCache));
            return _sexWxSsion(Cache, session);
        }
        private static IDictionary<string, string> _getWxSession(string key, IDistributedCache cache)
        {
            var session = cache.Get<IDictionary<string, string>>(key);
            if (session == null || session.Count == 0)
            {
                Console.WriteLine($"wxtoken:{key}");
                throw new KeyNotFoundException("不是有效的微信会话");
            }

            return session;
        }
        /// <summary>
        /// 获取微信session
        /// </summary>
        /// <param name="self"></param>
        /// <returns></returns>
        public static IDictionary<string, string> GetWxSession(this WTMContext self)
        {
            var item = self.HttpContext.Request.Headers["wxtoken"];
            var key = item.FirstOrDefault();
            var Cache=(IDistributedCache)self.ServiceProvider.GetService(typeof(IDistributedCache));
            return _getWxSession(key, Cache);
        }
        public static string GetFromUser(this WTMContext self)
        {
            var item = self.HttpContext.Request.Headers["fromuser"];
            var key = item.FirstOrDefault();
            return key;
        }
        /// <summary>
        /// 解密微信数据
        /// </summary>
        /// <param name="self"></param>
        /// <param name="iv"></param>
        /// <param name="encryptedData"></param>
        /// <returns></returns>
        public static IDictionary<string, object> WxDecrypt(this WTMContext self, string iv, string encryptedData)
        {
            try
            {
                var session = self.GetWxSession();
                var dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(AesEncrypt.Decrypt(Convert.FromBase64String(encryptedData)
                    , Convert.FromBase64String(session["session_key"]), Encoding.UTF8, CipherMode.CBC,
                    PaddingMode.PKCS7, Convert.FromBase64String(iv)));
                return dictionary;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw new KeyNotFoundException("不是有效的微信会话"); 
            }
        }
        public static string GetPlatform(this ControllerBase self)
        {
            var item = self.HttpContext.Request.Headers["platform"];
            var key = item.FirstOrDefault();
            return key??"";
        }
        public static string GetPlatform(this BaseVM self)
        {
            var item = self.Wtm.HttpContext.Request.Headers["platform"];
            var key = item.FirstOrDefault();
            return key ?? "";
        }
    }
}
