using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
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
    /// <summary>
    /// 小程序用户信息
    /// </summary>
    public class WxMiniUserInfo
    {
        public string nickName { get; set; }
        public string avatarUrl { get; set; }
    }

    /// <summary>
    /// 小程序登录ViewModel
    /// </summary>
    public class WxMiniAppLoginVMs : BaseVM
    {
        /// <summary>
        /// 微信小程序登录code
        /// </summary>
        [Display(Name = "登录code")]
        [Required(ErrorMessage = "登录code必填")]
        public string Code { get; set; }

        /// <summary>
        /// 用户信息（昵称、头像）
        /// </summary>
        public WxMiniUserInfo UserInfo { get; set; }

        /// <summary>
        /// 小程序授权登录
        /// </summary>
        public async Task<Result> DoWxMiniAppLoginAsync()
        {
            var conf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<WechatApp>();
            if (conf == null || string.IsNullOrWhiteSpace(conf.WxAppid) || string.IsNullOrWhiteSpace(conf.WxSecret))
            {
                return new Result(ResultCodes.SystemErr, "微信小程序未配置");
            }

            try
            {
                var httpClient = new HttpClient();
                // 小程序授权接口
                var url = $"https://api.weixin.qq.com/sns/jscode2session?appid={conf.WxAppid}&secret={conf.WxSecret}&js_code={Code}&grant_type=authorization_code";

                var result = await httpClient.GetStringAsync(url);
                var sessionDict = JsonSerializer.Deserialize<Dictionary<string, object>>(result);

                if (sessionDict == null || !sessionDict.ContainsKey("openid"))
                {
                    return new Result(ResultCodes.SystemErr, "微信授权失败");
                }

                // 将session转换为字典格式
                IDictionary<string, string> session = new Dictionary<string, string>();
                foreach (var item in sessionDict)
                {
                    session.Add(item.Key, item.Value.ToString());
                }

                var openid = session["openid"];
                var unionid = session.ContainsKey("unionid") ? session["unionid"] : "";

                // 查找是否已绑定
                var oauth = DC.Set<Oauth>().FirstOrDefault(x => x.OpenId == openid && x.Source == Oauth.WxApp);

                if (oauth != null)
                {
                    // 已绑定，直接登录
                    var user = DC.Set<FrameworkUser>().FirstOrDefault(x => x.ID == oauth.TargetUserId && x.IsValid == true);
                    if (user == null || !user.IsValid)
                    {
                        return new Result(ResultCodes.UserInvalid, "用户账号无效");
                    }

                    // 检查是否需要绑定手机号
                    var needBindPhone = string.IsNullOrWhiteSpace(user.CellPhone);

                    var userInfo = new LoginUserInfo
                    {
                        UserId = user.ID.ToString(),
                        ITCode = user.ITCode,
                        Name = user.Name,
                        PhotoId = user.PhotoId,
                    };

                    // 读取角色、用户组、页面权限、数据权限等框架配置信息
                    await userInfo.LoadBasicInfoAsync(Wtm);
                    Wtm.LoginUserInfo = userInfo;

                    var tokenService = Wtm.ServiceProvider.GetService(typeof(ITokenService)) as ITokenService;
                    Token token = await tokenService.IssueTokenAsync(Wtm.LoginUserInfo);

                    var teacherInfo = new
                    {
                        UserId = user.ID.ToString(),
                        user.Email,
                        Gender = (int?)user.Gender,
                        user.CellPhone,
                        user.ITCode,
                        user.Name,
                        user.PhotoId,
                        user.IsValid,
                        user.TenantCode,
                        NeedBindPhone = needBindPhone
                    };

                    var date = new { token, teacherInfo };
                    return new Result<dynamic> { Data = date, Msg = "登录成功" };
                }
                else
                {
                    // 未绑定，返回openid，前端需引导绑定手机号
                    var tempToken = Guid.NewGuid().ToString("N");
                    // 临时存储openid，用于后续绑定
                    Wtm.Cache.Add($"WxMiniAppTemp_{tempToken}", openid, new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
                    });

                    return new Result<dynamic>
                    {
                        Data = new
                        {
                            tempToken,
                            needBindPhone = true,
                            msg = "请先绑定手机号"
                        },
                        Msg = "请先绑定手机号"
                    };
                }
            }
            catch (Exception ex)
            {
                return new Result(ResultCodes.SystemErr, $"登录失败：{ex.Message}");
            }
        }
    }
}
