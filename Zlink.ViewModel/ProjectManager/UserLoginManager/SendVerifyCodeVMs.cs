using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Zlink.Model.Accounts;
using Zlink.Model.Services;

namespace Zlink.ViewModel.ProjectManager.UserLoginManager
{
    /// <summary>
    /// 发送验证码ViewModel
    /// </summary>
    public class SendVerifyCodeVMs : BaseVM
    {
        /// <summary>
        /// 手机号
        /// </summary>
        [Display(Name = "手机号")]
        [Required(ErrorMessage = "手机号必填")]
        [RegularExpression("^[1][3-9]\\d{9}$", ErrorMessage = "手机号格式不正确")]
        public string Phone { get; set; }

        /// <summary>
        /// 发送验证码
        /// </summary>
        public Result DoSend()
        {
            // 检查是否频繁发送（1分钟内只能发送一次）
            var lastSendTime = Wtm.Cache.Get<DateTime?>($"VerifyCode_LastSend_{Phone}");
            if (lastSendTime.HasValue && (DateTime.Now - lastSendTime.Value).TotalSeconds < 60)
            {
                return new Result(ResultCodes.ParameterErr, $"请{(60 - (int)(DateTime.Now - lastSendTime.Value).TotalSeconds)}秒后再试");
            }

            // 检查每日发送次数限制（每天最多10次）
            var todayCount = Wtm.Cache.Get<int>($"VerifyCode_Count_{Phone}_{DateTime.Now:yyyyMMdd}");
            if (todayCount >= 10)
            {
                return new Result(ResultCodes.ParameterErr, "今日验证码发送次数已达上限");
            }

            try
            {
                // 生成6位验证码
                var random = new Random();
                var code = random.Next(100000, 999999).ToString();

                // 缓存验证码，有效期5分钟
                Wtm.Cache.Add($"VerifyCode_{Phone}", code, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });

                // 记录发送时间
                Wtm.Cache.Add($"VerifyCode_LastSend_{Phone}", DateTime.Now, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1)
                });

                // 增加今日发送次数
                Wtm.Cache.Add($"VerifyCode_Count_{Phone}_{DateTime.Now:yyyyMMdd}", todayCount + 1, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1)
                });

                // TODO: 实际发送短信验证码
                // 这里需要调用短信服务接口发送验证码
                // 例如：SmsService.SendAsync(Phone, $"您的验证码是{code}，5分钟内有效。");

                // 开发环境直接返回验证码（生产环境需注释掉）
                // return new Result(ResultCodes.Success, $"验证码已发送：{code}");

                return new Result(ResultCodes.Success, "验证码已发送");
            }
            catch (Exception ex)
            {
                return new Result(ResultCodes.SystemErr, $"发送失败：{ex.Message}");
            }
        }
    }
}
