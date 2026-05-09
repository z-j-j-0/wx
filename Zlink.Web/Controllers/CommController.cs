using NPOI.SS.Formula.Functions;
using NPOI.Util;
using NStandard;
using System.Net.Http;
using Zlink.Model.Account;
using Zlink.Model.Company;
using Zlink.Model.Configs;
using Zlink.Model.Services;
using Zlink.ViewModel.HomeVMs;

namespace Zlink.Web.Controllers
{

    public class CommController : BaseController
    {
        private readonly IKVConfService confService;
        private readonly ILogger<CommController> logger;
        public CommController(IKVConfService service, ILogger<CommController> _logger)
        {
            confService = service;
            logger = _logger;
        }

        [Public]
        public async Task<ActionResult> CreateQrCode(string path)
        {
            var conf = confService.Get<WechatApp>();
            if (conf == null || string.IsNullOrWhiteSpace(conf.WxAppid) || string.IsNullOrWhiteSpace(conf.WxSecret))
            {
                return BadRequest();
            }
            var fileName = Utils.GetMD5String($"{conf.WxAppid}{path}") + ".jpg";
            return File(await WechatApis.WxAppCode(conf.WxAppid, conf.WxSecret, path), "image/jpg", fileName);
        }

        [AllRights]
        public async Task<ActionResult> GetLocation(string id)
        {
            var key = confService.Get<SystemConf>()?.BackEndQMapKey;
            HttpClient client = new HttpClient();
            var url = $"https://apis.map.qq.com/ws/geocoder/v1/?address={id}&key={key}";
            var s = await client.GetStringAsync(url);
            return Content(s, "application/json; charset=utf-8");

        }

        [AllRights]
        public ActionResult ViewFile(string id, string curid)
        {
            var vm = Wtm.CreateVM<ViewFileVM>();

            vm.GetFiles(id, curid);

            return PartialView(vm);
        }
        /// <summary>
        /// 获取学校内的老师
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AllRights]
        public IActionResult GetMasterBySubSchool(Guid id)
        {
            if (id == Guid.Empty)
            {
                var list = DC.Set<CompanyInfo>()
                    .Select(x => new { Text = x.Name, Value = x.ID }).ToList();
                return JsonMore(list);
            }
            return JsonMore(DC.Set<CompanyInfo>()
                .Select(x => new { Text = x.Name, Value = x.ID }).ToList());
        }
        /// <summary>
        /// 清除缓存
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> CleanCache()
        {
            await Wtm.RemoveGroupCache(Wtm.LoginUserInfo.TenantCode);
            await Wtm.RemoveRoleCache(Wtm.LoginUserInfo.TenantCode);
            await Wtm.RemoveUserCacheByGroup(Wtm.GetTenantGroups(Wtm.LoginUserInfo.TenantCode).Select(x=>x.GroupCode).ToArray());
            return Ok();
        }
    }
}