using NPOI.SS.Formula.Functions;
using Zlink.Model.Account;
using Zlink.Model.Accounts;
using Zlink.Model.Services;
using Zlink.ViewModel.Company.IndustryOpportunityVMs;
using Zlink.ViewModel.ProjectManager.UserLoginManager;
using Zlink.Web.Filters;

namespace Zlink.Web.Areas.ProjectManagerApi.LoginApi
{
    /// <summary>
    /// 用户登录Api接口
    /// </summary>
    [Api]
    [ApiController]
    [Route("api/user")]
    [ActionDescription("用户AppApi登录")]
    [AuthorizeJwt]
    [AllRights]
    public class UserLoginApiController : BaseApiController
    {
        /// <summary>
        /// 用户登录入口
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        [Public]
        [AllowAnonymous]
        public async Task<Result> Login(UserLoginVMs vm)
        {
            //if (!string.IsNullOrEmpty(vm.code))
            //{
            //    return new Result(ResultCodes.Codes, vm.code);
            //    //var vm2 = Wtm.CreateVM<UserWxMPLoginVMs>();
            //    //vm2.MPCode = vm.code;
            //    //return await vm2.DoWxMPLoginAsync();//微信授权登陆
            //}
            if (string.IsNullOrWhiteSpace(vm.UserName) || string.IsNullOrWhiteSpace(vm.Password))
            {
                return new Result(ResultCodes.UserInvalid, "无效登录信息");
            }
            var userNameforLock = vm.UserName;
            if (this.IpLocked())
            {
                return new Result(ResultCodes.UserInvalid, "ip已被冻结,请稍后再试");
            }
            if (this.AccountLocked(userNameforLock))
            {
                return new Result(ResultCodes.UserInvalid, "账号已冻结,请稍后再试");
            }
            if (ModelState.IsValid)
            {
                var rsp = await vm.DoLoginAsync();
                if (rsp.Code != ResultCodes.Success)
                {
                    this.AddAccountLocke(userNameforLock);
                    this.AddIpLock();
                }
                else
                {
                    this.CleanAccountLock(userNameforLock);
                }
                return rsp;
            }
            return new Result(ResultCodes.ParameterErr, string.Join(",\n", ModelState.GetErrorString()));
        }
        /// <summary>
        /// 老师微信公众号授权登录
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        [Public]
        [AllowAnonymous]
        public async Task<Result> WxLogin(string code)
        {
           
           var vm = Wtm.CreateVM<UserWxMPLoginVMs>();
           vm.MPCode = code;
           return await vm.DoWxMPLoginAsync();//微信授权登陆
            
        }
        /// <summary>
        /// 微信小程序授权登录
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        [Public]
        [AllowAnonymous]
        public async Task<Result> WxMiniAppLogin(WxMiniAppLoginVMs vm)
        {
            if (ModelState.IsValid)
            {
                return await vm.DoWxMiniAppLoginAsync();
            }
            return new Result(ResultCodes.ParameterErr, string.Join(",\n", ModelState.GetErrorString()));
        }
        /// <summary>
        /// 绑定手机号
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        [Public]
        [AllowAnonymous]
        public Result BindPhone(BindPhoneVMs vm)
        {
            if (ModelState.IsValid)
            {
                return vm.DoBind();
            }
            return new Result(ResultCodes.ParameterErr, string.Join(",\n", ModelState.GetErrorString()));
        }
        /// <summary>
        /// 发送验证码
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        [Public]
        [AllowAnonymous]
        public Result SendVerifyCode(SendVerifyCodeVMs vm)
        {
            if (ModelState.IsValid)
            {
                return vm.DoSend();
            }
            return new Result(ResultCodes.ParameterErr, string.Join(",\n", ModelState.GetErrorString()));
        }
        /// <summary>
        /// 微信小程序绑定Api
        /// </summary>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result WxBangDing()
        {
            var session = Wtm.GetWxSession();
            if (session == null)
            {
                return new Result(ResultCodes.ParameterErr, "获取数据失败");
            }
            var oauth = DC.Set<Oauth>().FirstOrDefault(x => x.OpenId == session["openid"] && x.Source == Oauth.WxMp);
            //获取空的openid不进入
            if (!string.IsNullOrWhiteSpace(session["openid"]) && oauth == null)
            {
                oauth = new Oauth
                {
                    OpenId = session["openid"],
                    TargetUserId = new Guid(Wtm.LoginUserInfo.UserId),
                    Source = Oauth.WxMp,
                    CreateBy = Wtm.LoginUserInfo.ITCode,
                    CreateTime = DateTime.Now
                };
                DC.AddEntity(oauth);
                DC.SaveChanges();
                return new Result(ResultCodes.Success, "绑定成功");
            }
            else if (oauth != null)
            {
                return new Result(ResultCodes.DataExist, "您的微信已绑定" + DC.Set<FrameworkUser>().Find(oauth.TargetUserId)?.ITCode + "账号，请先解绑");
            }
            else //if (string.IsNullOrWhiteSpace(session["openid"]))
            {
                return new Result(ResultCodes.DataExist, "绑定失败");
            }
        }
        /// <summary>
        /// 微信小程序解绑Api
        /// </summary>
        /// <returns></returns>
        [HttpPost("[action]")]
        public Result WxJieBang()
        {
            var session = Wtm.GetWxSession();
            if (session == null)
            {
                return new Result(ResultCodes.ParameterErr, "获取数据失败");
            }
            var oauth = DC.Set<Oauth>().FirstOrDefault(x => x.OpenId == session["openid"] && x.Source == Oauth.WxMp && x.TargetUserId == new Guid(Wtm.LoginUserInfo.UserId));
            if (oauth != null)
            {
                oauth = new Oauth
                {
                    ID = oauth.ID
                };
                DC.DeleteEntity(oauth);
                DC.SaveChanges();
                return new Result(ResultCodes.Success, "解绑成功");
            }
            return new Result(ResultCodes.DataExist, "该用户暂未绑定微信");
        }
    }
}
