
using WalkingTec.Mvvm.Core.Support.Json;
using Zlink.Extensions;
using Zlink.Model.Account;
using Zlink.Model.Accounts;
using Zlink.Model.Services;

namespace Zlink.ViewModel.ProjectManager.UserLoginManager
{
    /// <summary>
    /// 老师用户登陆
    /// </summary>
    public class UserLoginVMs : BaseVM
    {
        /// <summary>
        /// 输入用户名
        /// </summary>
        [Display(Name = "用户名")]
        [Required(ErrorMessage = "{0}必填")]
        public string UserName { get; set; }
        /// <summary>
        /// 输入密码
        /// </summary>
        [Display(Name = "密码")]
        [Required(ErrorMessage = "{0}必填")]
        public string Password { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string code { get; set; }
        public async Task<Result> DoLoginAsync()
        {
            var user = DC.Set<FrameworkUser>().FirstOrDefault(x => x.ITCode == UserName && x.Password == Utils.GetMD5String(Password));
            if (user == null)
            {
                return new Result(ResultCodes.ObjectNotFound, "账号或密码输入有误");
            }
            if (user != null && !user.IsValid)
            {
                return new Result(ResultCodes.UserInvalid, "无效登录账号");
            }
            LoginUserInfo userInfo = new LoginUserInfo
            {
                UserId = user.ID.ToString(),
                ITCode = user.ITCode,
                Name = user.Name,
                PhotoId = user.PhotoId,
            };
            var subscribe = 0;
            //判断有没有绑定微信
            try
            {
                var session = Wtm.GetWxSession();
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
                Console.WriteLine(session);
                var oauth = DC.Set<Oauth>().FirstOrDefault(x => x.OpenId == session["openid"] && x.Source == Oauth.WxMp);
                if (oauth == null)
                {
                    oauth = new Oauth
                    {
                        OpenId = session["openid"],
                        TargetUserId = user.ID,
                        Source = Oauth.WxMp,
                        CreateBy = userInfo.ITCode,
                        CreateTime = DateTime.Now
                    };
                    DC.AddEntity(oauth);
                    DC.SaveChanges();
                }
                else
                {
                    oauth.TargetUserId = user.ID;
                    oauth.UpdateBy = userInfo.ITCode;
                    oauth.UpdateTime = DateTime.Now;
                    DC.UpdateProperty(oauth, x => x.TargetUserId);
                    DC.UpdateProperty(oauth, x => x.UpdateBy);
                    DC.UpdateProperty(oauth, x => x.UpdateTime);
                    DC.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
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
                subscribe

            };
            await userInfo.LoadBasicInfoAsync(Wtm);
            Wtm.LoginUserInfo = userInfo;
            var tokenService = Wtm.ServiceProvider.GetService(typeof(ITokenService)) as ITokenService;
            Token token = await tokenService.IssueTokenAsync(Wtm.LoginUserInfo);
            var date = new { token, teacherInfo }; //toker和学生基础信息，对象合并传送
            return new Result<dynamic> { Data = date };
        }
    }
}
