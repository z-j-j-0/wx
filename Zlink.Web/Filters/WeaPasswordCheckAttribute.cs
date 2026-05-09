using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Controllers;
using NLog.Extensions.Logging;
using Zlink.Model.Configs;
using Zlink.Model.Services;
using Zlink.Web.Controllers;

namespace Zlink.Web.Filters
{
    /// <summary>
    /// 弱口令检测
    /// </summary>
    public class WeaPasswordCheckAttribute : ActionFilterAttribute
    {
        private static ILogger<WeaPasswordCheckAttribute> logger = new Logger<WeaPasswordCheckAttribute>(LoggerFactory.Create(x => { x.AddNLog().AddConsole(); }));
    
        public WeaPasswordCheckAttribute() { }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var controller = context.Controller as BaseController;
            if (controller == null)
            {
                base.OnActionExecuting(context);
                return;
            }
            if (controller.Wtm.LoginUserInfo != null)
            {
                var conf=controller.Wtm.ServiceProvider.GetService<IKVConfService>().Get<SystemConf>();
                if(conf != null&& conf.WeakPwdCheck && controller.Wtm.LoginUserInfo.Attributes.ContainsKey("WeakPwd"))
                {
                    var weak = false;
                    bool.TryParse(controller.Wtm.LoginUserInfo.Attributes["WeakPwd"].ToString(), out weak);
                    if(weak)
                    {
                        var loginDate = DateTime.Now;
                        DateTime.TryParse(controller.Wtm.LoginUserInfo.Attributes["LoginDate"].ToString(),out loginDate);
                        //var loginDate = (DateTime)controller.Wtm.LoginUserInfo.Attributes["LoginDate"];
                        ControllerActionDescriptor ad = context.ActionDescriptor as ControllerActionDescriptor;
                        var isPublic = ad.MethodInfo.IsDefined(typeof(PublicAttribute), false) || ad.ControllerTypeInfo.IsDefined(typeof(PublicAttribute), false);
                        if (!isPublic)
                            isPublic = ad.MethodInfo.IsDefined(typeof(AllowAnonymousAttribute), false) || ad.ControllerTypeInfo.IsDefined(typeof(AllowAnonymousAttribute), false);
                        var isAllRights = ad.MethodInfo.IsDefined(typeof(AllRightsAttribute), false) || ad.ControllerTypeInfo.IsDefined(typeof(AllRightsAttribute), false);

                        if (ad.MethodInfo.ReturnType.IsAssignableTo(typeof(Result)))
                        {
                            //todo 根据实际情况判断放行哪些接口
                            if (loginDate.AddSeconds(20) < DateTime.Now &&
                                context.RouteData.Values["action"].ToString().ToLower() != "updateinfo" &&
                                context.RouteData.Values["action"].ToString().ToLower() != "settings" &&
                                context.RouteData.Values["action"].ToString().ToLower() != "status" &&
                                //context.Controller.GetType() != typeof(LoginController) &&
                                !isPublic)
                            {
                                Result commonResponse = new Result();
                                commonResponse.Code = ResultCodes.PasswordExpired;
                                commonResponse.Msg = "请修改密码后再操作";
                                JsonResult jsonResult = new JsonResult(commonResponse);
                                context.Result = jsonResult;
                            }
                        }else if(context.Controller.GetType() != typeof(LoginController) && (!isPublic && !isAllRights))
                        {
                            if (controller.Request.Headers.ContainsKey("layuisearch"))
                            {
                                ContentResult cr1 = new ContentResult()
                                {
                                    Content = "{\"Data\":[],\"Count\":0,\"Page\":1,\"PageCount\":0,\"Msg\":\"" + (controller.Wtm?.LoginUserInfo == null ? MvcProgram._localizer["Sys.NoPrivilege"] : "请修改密码后在使用") + "\",\"Code\":403}",
                                    ContentType = "application/json",
                                    StatusCode = 200
                                };
                                context.Result = cr1;
                            }
                            else
                            {
                                if (controller.HttpContext.Request.Headers.ContainsKey("Authorization"))
                                {
                                    context.Result = controller.Forbid(JwtBearerDefaults.AuthenticationScheme);
                                }
                                else
                                {
                                    ContentResult cr1 = new ContentResult()
                                    {
                                        Content = "请修改密码后在使用<a href='#'  onclick=' ff.OpenDialog(\"/Login/ChangePassword\", \"" + Guid.NewGuid() + "\", \"修改密码\", 600, 450, undefined, false, () => window.location.href = \"/login/login\");return false'>点击修改</a>",
                                        ContentType = "text/html;charset=utf-8",
                                        StatusCode = 403
                                    };
                                    context.Result = cr1;

                                }
                            }
                        }
                    }
                }
            }
            base.OnActionExecuting(context);

        }
    }
}
