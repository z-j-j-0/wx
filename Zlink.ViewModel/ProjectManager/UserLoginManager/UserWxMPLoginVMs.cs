using Microsoft.Extensions.DependencyInjection;
using Quartz.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core.Support.Json;
using Zlink.Extensions;
using Zlink.Model.Account;
using Zlink.Model.Accounts;
using Zlink.Model.Configs;
using Zlink.Model.Services;

namespace Zlink.ViewModel.ProjectManager.UserLoginManager
{
    public class UserWxMPLoginVMs : BaseVM
    {
        public string MPCode { get; set; }
        /// <summary>
        /// 用户微信公众号授权登陆
        /// </summary>
        /// <returns></returns>
        public async Task<Result> DoWxMPLoginAsync()
        {
            var conf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<WechatMp>();
            if (conf != null && !string.IsNullOrWhiteSpace(conf.WxMpAppid) && !string.IsNullOrWhiteSpace(conf.WxMpSecret))
            {
                //// 设置默认代理服务器
                //var proxy = new WebProxy($"{ConfigInfo.AppSettings["SiteUrl"]}");
                //HttpClient.DefaultProxy = proxy;
                var httpClient = new HttpClient();
                if (string.IsNullOrWhiteSpace(conf.WxMpAppid) || string.IsNullOrWhiteSpace(conf.WxMpSecret))
                {
                    return new Result<Token>(ResultCodes.SystemErr, "微信未配置");
                }
                //var url = $"https://api.weixin.qq.com/sns/jscode2session?appid={conf.WxMpAppid}&secret={conf.WxMpSecret}&js_code={MPCode}&grant_type=authorization_code";//小程序授权
                var url = $"https://api.weixin.qq.com/sns/oauth2/access_token?appid={conf.WxMpAppid}&secret={conf.WxMpSecret}&code={MPCode}&grant_type=authorization_code";//公众号授权
                
                var result = httpClient.GetStringAsync(url).Result;
                System.IO.File.WriteAllText("aa.txt",result.ToString());
                var sq = JsonSerializer.Deserialize<Dictionary<string, object>>(result);
                IDictionary<string, string> session = new Dictionary<string, string>();
                foreach (var item in sq)
                {
                    session.Add(item.Key, item.Value.ToString());
                }
                var wxtoken = Wtm.SetWxSession(session);
                var oauth = DC.Set<Oauth>().FirstOrDefault(x => x.OpenId == session["openid"] && x.Source == Oauth.WxMp);
                if (oauth != null)
                {
                    var user = DC.Set<FrameworkUser>().FirstOrDefault(x => x.ID == oauth.TargetUserId && x.IsValid == true);
                    if (user == null || !user.IsValid)
                    {
                        return new Result(ResultCodes.UserInvalid, wxtoken);
                    }
                    var subscribe = 0;
                    //判断有没有绑定公众号
                    var oauthMp = DC.Set<Oauth>().FirstOrDefault(x => x.TargetUserId == user.ID && x.Source == Oauth.WxMp && !string.IsNullOrWhiteSpace(x.OpenId));
                    if (oauthMp == null)
                    {
                        //未关注公众号
                        subscribe = 0;
                    }
                    else
                    {
                        subscribe = 1;
                    }
                    //登录
                    LoginUserInfo userInfo = new LoginUserInfo
                    {
                        UserId = user.ID.ToString(),
                        ITCode = user.ITCode,
                        Name = user.Name,
                        PhotoId = user.PhotoId,
                    };
                    //读取角色，用户组，页面权限，数据权限等框架配置信息
                    var teacherInfo = new 
                    {
                        UserId = user.ID.ToString(),
                        user.Email,
                        Gender = (int?)user.Gender,
                        user.CellPhone,
                        user.HomePhone,
                        user.Address,
                        user.ITCode,
                        user.Name,
                        user.PhotoId,
                        user.IsValid,
                        user.TenantCode,
                        subscribe,

                    };
                    //#region 同一账号只能在一个地方登录
                    //var val = SerialNoHelper.Gen();
                    //userInfo.LastLoginToken = val;
                    //Wtm.Cache.Add($"{user.ITCode}_LastLogintoken", val);
                    //#endregion
                    //读取角色，用户组，页面权限，数据权限等框架配置信息
                    await userInfo.LoadBasicInfoAsync(Wtm);
                    Wtm.LoginUserInfo = userInfo;
                    var tokenService = Wtm.ServiceProvider.GetService(typeof(ITokenService)) as ITokenService;
                    Token token = await tokenService.IssueTokenAsync(Wtm.LoginUserInfo);
                    var date = new { token, teacherInfo }; //toker和学生基础信息，对象合并传送
                    return new Result<dynamic> { Data = date, Msg = wxtoken };
                }
                return new Result(ResultCodes.UserNotFound, wxtoken);

            }
            return new Result(ResultCodes.SystemErr, "自动登陆失败");
        }
    }
}
