using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Senparc.Weixin.MP.CommonAPIs;
using Senparc.Weixin.MP.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core.Extensions;
namespace Zlink.ViewModel.Helpers
{
    public static class ControllerBaseExtension
    {
        public static AccessTokenResult GetAccessToken(this ControllerBase self, string mpAppid, string secret)
        {
            var Cache = (IDistributedCache)self.HttpContext.RequestServices.GetService(typeof(IDistributedCache));
            var token = Cache.Get<AccessTokenResult>("wxMp_" + mpAppid);
            if (token == null)
            {
                token = CommonApi.GetToken(mpAppid, secret);
                Cache.Add("wxMp_" + mpAppid, token,
                    new DistributedCacheEntryOptions
                        { AbsoluteExpiration = DateTimeOffset.Now.AddSeconds(token.expires_in / 2) });
            }
            return token;
        }
    }
}
