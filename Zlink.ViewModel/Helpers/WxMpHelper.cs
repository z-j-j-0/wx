using Microsoft.Extensions.Caching.Distributed;
using Senparc.Weixin.MP.CommonAPIs;
using Senparc.Weixin.MP.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Senparc.Weixin.MP.AdvancedAPIs.TemplateMessage;
using Senparc.Weixin.MP;
using Azure.Core;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Routing;
using NPOI.SS.Formula.PTG;
using Senparc.Weixin;
namespace Zlink.ViewModel.Helpers
{
    public class WxMpHelper
    {
        public static AccessTokenResult GetAccessToken(WTMContext wtm, string mpAppid, string secret)
        {
            try
            {
                var Cache = wtm.ServiceProvider.GetService<IDistributedCache>();
                //Cache.Delete("wxMp_" + mpAppid);
                var token = Cache.Get<AccessTokenResult>("wxMp_" + mpAppid);
                if (token == null)
                {
                    token = CommonApi.GetToken(mpAppid, secret);
                    Cache.Add("wxMp_" + mpAppid, token, new DistributedCacheEntryOptions { AbsoluteExpiration = DateTimeOffset.Now.AddSeconds(token.expires_in / 2) });
                }
                return token;
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine(ex);
                return CommonApi.GetToken(mpAppid, secret);
            }
        }
        /// <summary>
        /// 公众号发送模板消息
        /// </summary>
        /// <param name="accessTokenOrAppId">AccessToken或AppId（推荐使用AppId，需要先注册）</param>
        /// <param name="openId">填接收消息的用户openid</param>
        /// <param name="templateId">订阅消息模板ID</param>
        /// <param name="url">（非必须）点击消息跳转的链接，需要有ICP备案</param>
        /// <param name="data">消息正文，value为消息内容文本（200字以内），没有固定格式，可用\n换行，color为整段消息内容的字体颜色（目前仅支持整段消息为一种颜色）</param>
        /// <param name="miniProgram">（非必须）跳小程序所需数据，不需跳小程序可不用传该数据</param>
        /// <param name="timeOut">代理请求超时时间（毫秒）</param>
        /// <returns></returns>
        public static async Task<SendTemplateMessageResult> SendTemplateMessageAsync(string accessTokenOrAppId, string openId, string templateId, string url, object data, TemplateModel_MiniProgram miniProgram = null, int timeOut = 10000)
        {
            using (var client = new HttpClient())
            {
                TemplateModel data2 = new TemplateModel
                {
                    touser = openId,
                    template_id = templateId,
                    url = url,
                    miniprogram = miniProgram,
                    data = data
                };
                var jsonData = JsonSerializer.Serialize(data2);
                var urlFormat = $"https://api.weixin.qq.com/cgi-bin/message/template/send?access_token={accessTokenOrAppId}";
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Post, urlFormat)
                {
                    
                    Content = content
                };
                var response = await client.SendAsync(request);
                var responseString = await response.Content.ReadAsStringAsync();

                //解析响应结果，判断发送是否成功
               var result = JsonSerializer.Deserialize<SendTemplateMessageResult>(responseString);
               return result;
            }
        }
    }
}
