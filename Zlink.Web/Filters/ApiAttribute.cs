using NLog.Extensions.Logging;
using Zlink.Model.Services;

namespace Zlink.Web.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class ApiAttribute : ActionFilterAttribute
    {
        private static ILogger<ActionFilterAttribute> logger = new Logger<ActionFilterAttribute>(LoggerFactory.Create(x => { x.AddNLog().AddConsole(); }));
        public ApiAttribute()
        {

        }
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Exception != null)
            {
                context.ExceptionHandled = true;
                ActionExecutedContext actionExecutedContext = context;
                Result commonResponse = new Result();
                commonResponse.Code = ResultCodes.SystemErr;
                string message = context.Exception.Message;
                logger.LogError(context.Exception.Message);
                logger.LogError(context.Exception.StackTrace);
                commonResponse.Msg = message;
                JsonResult jsonResult = new JsonResult(commonResponse);
                actionExecutedContext.Result = jsonResult;
            }
            else
                base.OnActionExecuted(context);
        }
    }
}
