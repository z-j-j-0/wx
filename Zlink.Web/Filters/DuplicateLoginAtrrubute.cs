using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.Caching.Distributed;
using NLog.Extensions.Logging;
using System.Text.RegularExpressions;
using Zlink.Model.Configs;
using Zlink.Model.Services;

namespace Zlink.Web.Filters
{
    /// <summary>
    /// 防止网络抖动的重复提交，同一个用户同一个接口限制1秒一次请求
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class DuplicateLoginAtrrubute : ActionFilterAttribute
    {
        private static readonly ILogger<ActionFilterAttribute> Logger = new Logger<ActionFilterAttribute>(LoggerFactory.Create(x => { x.AddNLog().AddConsole(); }));

        private static readonly object Locker = new object();
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var ctrl = context.Controller as IBaseController;
            if (ctrl == null || ctrl.Wtm.LoginUserInfo == null || !string.Equals(
                    context.HttpContext.Request.Method.ToLower(), "post", StringComparison.InvariantCultureIgnoreCase)
               )
            {
                base.OnActionExecuting(context);
                return;
            }
            //文件时不限制
            if (context.ActionArguments.Any(x => x.Value?.GetType() == typeof(WtmFileProvider)))
            {
                base.OnActionExecuting(context);
                return;
            }
            if (context.ActionDescriptor is ControllerActionDescriptor ads)
            {
                //20240525只处理新增的接口Regex.IsMatch(ads.ActionName, @"Add", RegexOptions.IgnoreCase)
                if (ads.ActionName.ToLower().Contains("add"))
                {

                    ActionResult cr = new ContentResult()
                    {
                        Content = $"请求过于频繁",
                        ContentType = "text/html",
                        StatusCode = 502
                    };
                    if (context.HttpContext.Request.Headers.ContainsKey("layuisearch"))
                    {
                        cr = new ContentResult()
                        {
                            Content = "{\"Data\":[],\"Count\":0,\"Page\":1,\"PageCount\":0,\"Msg\":\"请求过于频繁\",\"Code\":502}",
                            ContentType = "application/json",
                            StatusCode = 200
                        };
                    }
                    else if (ctrl is BaseApiController)
                    {
                        cr = new JsonResult(new Result(ResultCodes.StateError, "请求过于频繁"))
                        {
                            StatusCode = 200
                        };
                    }

                    var cacheOption = new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(1) };
                    var md5 = "a";
                    if (context.ActionArguments.Count > 0)
                    {

                        try
                        {
                            if (context.HttpContext.Request.Body.CanRead)
                            {
                                var position = context.HttpContext.Request.Body.Position;
                                context.HttpContext.Request.Body.Position = 0;
                                md5 = Utils.GetMD5Stream(context.HttpContext.Request.Body);
                                context.HttpContext.Request.Body.Position = position;
                            }
                            else if (context.HttpContext.Request.Path.HasValue)
                            {
                                md5 = Utils.GetMD5String($"{context.HttpContext.Request.Path.Value ?? "a"}");
                            }
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message);
                        }

                    }

                    var key = $"DuplicateRequest:{ctrl.Wtm.LoginUserInfo.UserId}_{ads.ControllerName}_{ads.ActionName}_{md5}";
                    lock (Locker)
                    {
                        var cache = ctrl.Cache.Get(key);
                        if (cache != null)
                        {
                            context.Result = cr;
                        }
                        else
                        {
                            ctrl.Cache.Set(key, new byte[] { 1 }, cacheOption);
                        }
                    }
                }

            }
            var controller = context.Controller as BaseController;
            if (controller == null)
            {
                base.OnActionExecuting(context);
                return;
            }
            if (controller.Wtm.LoginUserInfo != null)
            {
                var conf = controller.Wtm.ServiceProvider.GetService<IKVConfService>().Get<SystemConf>();
                if (conf == null || !conf.DuplicateLoginCheck)
                {
                    return;
                }
                var token = controller.Wtm.Cache.Get<String>($"{controller.Wtm.LoginUserInfo.ITCode}_LastLogintoken");
                var stoken = context.HttpContext.Session.Id;
                //if (!string.IsNullOrEmpty(token) && token != controller.Wtm.LoginUserInfo.LastLoginToken)
                if (!string.IsNullOrEmpty(token) && token != stoken)
                {
                    //controller.Wtm.RemoveUserCache(controller.Wtm.LoginUserInfo.ITCode).Wait();
                    context.HttpContext.Session.Clear();
                    context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).Wait();
                    ControllerActionDescriptor ad = context.ActionDescriptor as ControllerActionDescriptor;
                    if (ad.MethodInfo.ReturnType.IsAssignableTo(typeof(Result)))
                    {
                        Result commonResponse = new Result();
                        commonResponse.Code = ResultCodes.StateError;
                        commonResponse.Msg = "在其他地方登录了";
                        JsonResult jsonResult = new JsonResult(commonResponse);
                        context.Result = jsonResult;
                    }
                    else if (controller.Request.Headers.ContainsKey("layuisearch"))
                    {
                        ContentResult cr1 = new ContentResult()
                        {
                            Content = "{\"Data\":[],\"Count\":0,\"Page\":1,\"PageCount\":0,\"Msg\":\"" + (controller.Wtm?.LoginUserInfo == null ? MvcProgram._localizer["Sys.NoPrivilege"] : "在其他地方登录了") + "\",\"Code\":403}",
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
                                Content = MvcProgram._localizer["Sys.NoPrivilege"],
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
}
