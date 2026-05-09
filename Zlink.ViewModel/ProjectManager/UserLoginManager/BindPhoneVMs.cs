using Microsoft.Extensions.DependencyInjection;
using System;
using System.ComponentModel.DataAnnotations;
using Zlink.Model.Account;
using Zlink.Model.Accounts;
using Zlink.Model.Services;

namespace Zlink.ViewModel.ProjectManager.UserLoginManager
{
    /// <summary>
    /// 绑定手机号ViewModel
    /// </summary>
    public class BindPhoneVMs : BaseVM
    {
        /// <summary>
        /// 临时令牌（用于获取openid）
        /// </summary>
        [Display(Name = "临时令牌")]
        [Required(ErrorMessage = "临时令牌必填")]
        public string TempToken { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        [Display(Name = "手机号")]
        [Required(ErrorMessage = "手机号必填")]
        [RegularExpression("^[1][3-9]\\d{9}$", ErrorMessage = "手机号格式不正确")]
        public string Phone { get; set; }

        /// <summary>
        /// 用户昵称（可选）
        /// </summary>
        [Display(Name = "昵称")]
        [StringLength(50)]
        public string NickName { get; set; }

        /// <summary>
        /// 绑定手机号并注册/登录
        /// </summary>
        public Result DoBind()
        {
            // 从缓存获取openid
            var openid = Wtm.Cache.Get<string>($"WxMiniAppTemp_{TempToken}");
            if (string.IsNullOrWhiteSpace(openid))
            {
                return new Result(ResultCodes.ParameterErr, "临时令牌已过期，请重新登录");
            }

            try
            {
                // 查找手机号是否已注册
                var user = DC.Set<FrameworkUser>().FirstOrDefault(x => x.ITCode == Phone);

                if (user != null)
                {
                    // 用户已存在
                    if (!user.IsValid)
                    {
                        return new Result(ResultCodes.UserInvalid, "该账号已被禁用");
                    }

                    // 检查是否已绑定其他微信
                    var existingOauth = DC.Set<Oauth>().FirstOrDefault(x => x.TargetUserId == user.ID && x.Source == Oauth.WxApp);
                    if (existingOauth != null && existingOauth.OpenId != openid)
                    {
                        return new Result(ResultCodes.DataExist, "该账号已绑定其他微信");
                    }

                    // 绑定微信
                    var oauth = DC.Set<Oauth>().FirstOrDefault(x => x.OpenId == openid && x.Source == Oauth.WxApp);
                    if (oauth == null)
                    {
                        oauth = new Oauth
                        {
                            OpenId = openid,
                            TargetUserId = user.ID,
                            Source = Oauth.WxApp,
                            CreateBy = Phone,
                            CreateTime = DateTime.Now
                        };
                        DC.AddEntity(oauth);
                    }
                    else
                    {
                        oauth.TargetUserId = user.ID;
                        oauth.UpdateBy = Phone;
                        oauth.UpdateTime = DateTime.Now;
                        DC.UpdateEntity(oauth);
                    }

                    // 更新用户信息
                    if (!string.IsNullOrWhiteSpace(NickName) && string.IsNullOrWhiteSpace(user.Name))
                    {
                        user.Name = NickName;
                        DC.UpdateProperty(user, x => x.Name);
                    }

                    DC.SaveChanges();
                }
                else
                {
                    // 新用户，创建账号
                    user = new FrameworkUser
                    {
                        ITCode = Phone,
                        Password = Utils.GetMD5String("123456"), // 默认密码
                        Name = NickName ?? Phone,
                        CellPhone = Phone,
                        IsValid = true,
                        CreateTime = DateTime.Now,
                        CreateBy = "小程序注册"
                    };

                    DC.AddEntity(user);
                    DC.SaveChanges();

                    // 绑定微信
                    var oauth = new Oauth
                    {
                        OpenId = openid,
                        TargetUserId = user.ID,
                        Source = Oauth.WxApp,
                        CreateBy = Phone,
                        CreateTime = DateTime.Now
                    };
                    DC.AddEntity(oauth);
                    DC.SaveChanges();
                }

                // 清除临时缓存
                Wtm.Cache.Remove($"WxMiniAppTemp_{TempToken}");

                return new Result(ResultCodes.Success, "注册成功");
            }
            catch (Exception ex)
            {
                return new Result(ResultCodes.SystemErr, $"操作失败：{ex.Message}");
            }
        }
    }
}
