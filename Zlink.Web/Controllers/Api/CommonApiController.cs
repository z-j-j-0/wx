using System.Security.Cryptography;
using System.Text;
using System.Web;
using Zlink.Model.Services;
using Zlink.Web.Filters;
using Zlink.Model.Configs;
using Zlink.Model.Accounts;
using Zlink.Model.Company;
using Senparc.Weixin.MP.Helpers;

namespace Zlink.Web.Controllers.Api
{
    [Api]
    [Route("api/common")]
    [AllowAnonymous]
    [AuthorizeJwtWithCookie]
  
    [ApiController]
    public class CommonApiController : BaseApiController
    {
        private readonly IKVConfService confService;
        private readonly ILogger<CommonApiController> logger;
        public CommonApiController(IKVConfService service, ILogger<CommonApiController> _logger)
        {
            confService = service;
            logger = _logger;
        }
        /// <summary>
        /// 切换当前角色
        /// </summary>
        /// <param name="code">角色编号</param>
        /// <returns></returns>
        [HttpPost("[action]/{code}")]
        [AllRights]
        public async Task<Result> ChangeRole(string code)
        {
            await Wtm.LoginUserInfo.LoadBasicInfoAsync(Wtm, code);
            Wtm.LoginUserInfo = Wtm.LoginUserInfo;
            return new Result();
        }

        [HttpGet("[action]")]
        [ActionDescription("GetFile")]
        public async Task<IActionResult> GetFile([FromServices] WtmFileProvider fp, string id, bool stream = false, string _DONOT_USE_CS = "default", int? width = null, int? height = null)
        {
            var file = fp.GetFile(id, true,Wtm.CreateDC(cskey:_DONOT_USE_CS));
            if (file == null)
            {
                return new EmptyResult();
            }
            Stream rv = null;
            try
            {
                rv = file.DataStream;
                Image oimage = Image.Load(rv);
                if (oimage != null && (width != null || height != null))
                {
                    if (width == null)
                    {
                        width = oimage.Width * height / oimage.Height;
                    }
                    if (height == null)
                    {
                        height = oimage.Height * width / oimage.Width;
                    }
                    var ms = new MemoryStream();
                    oimage.Mutate(x => x.Resize(width.Value, height.Value));
                    oimage.SaveAsJpeg(ms);
                    rv.Dispose();
                    rv = ms;
                }
                else
                {

                }
            }
            catch { }
            var ext = file.FileExt.ToLower();
            var contenttype = "application/octet-stream";
            if (ext == "pdf")
            {
                contenttype = "application/pdf";
            }
            if (ext == "png" || ext == "bmp" || ext == "gif" || ext == "tif" || ext == "jpg" || ext == "jpeg")
            {
                contenttype = $"image/{ext}";
            }
            if (ext == "mp4")
            {
                contenttype = $"video/mpeg4";
            }
            rv.Position = 0;
            if (stream == false)
            {
                return File(rv, contenttype, file.FileName ?? (Guid.NewGuid().ToString() + ext));
            }
            else
            {
                if (ext == "mp4")
                {
                    return File(rv, contenttype, enableRangeProcessing: true);
                }
                else
                {
                    Response.Headers.TryAdd("Content-Disposition", $"inline; filename=\"{HttpUtility.UrlEncode(file.FileName)}\"");
                    await rv.CopyToAsync(Response.Body);
                    rv.Dispose();
                    return new EmptyResult();
                }
            }
        }
        [AllRights]
        [HttpPost("[action]")]
        [ActionDescription("UploadFileRoute")]
        public IActionResult Upload([FromServices] WtmFileProvider fp, string sm = null, string groupName = null, string subdir = null, string extra = null, bool IsTemprory = true, string _DONOT_USE_CS = "default")
        {
            var FileData = Request.Form.Files[0];
            var file = fp.Upload(FileData.Name, FileData.Length, FileData.OpenReadStream(), groupName, subdir, extra, sm, Wtm.CreateDC(cskey: _DONOT_USE_CS));
            return JsonMore(new { Id = file.GetID(), Name = file.FileName });
        }

        [HttpPost("[action]")]
        [Public]
        public Result<Dictionary<string, object>> DecryptWx(Dictionary<string, object> req)
        {
            Dictionary<string, object> dictionary = JsonSerializer.Deserialize<Dictionary<string, object>>(AesEncrypt.Decrypt(Convert.FromBase64String($"{req["encryptedData"]}"), Convert.FromBase64String(Wtm.GetWxSession()["session_key"]), Encoding.UTF8, CipherMode.CBC, PaddingMode.PKCS7, Convert.FromBase64String($"{req["iv"]}")));
            return new Result<Dictionary<string, object>>()
            {
                Data = dictionary
            };
        }
        [HttpGet("[action]")]
        [Public]
        public async Task<ActionResult> CreateQrCode(string path)
        {
            var conf = confService.Get<WechatApp>();
            if (conf == null || string.IsNullOrWhiteSpace(conf.WxAppid) || string.IsNullOrWhiteSpace(conf.WxSecret))
            {
                return BadRequest();
            }
            var fileName = Utils.GetMD5String($"{conf.WxAppid}{path}") + ".jpg";
            return File(await WechatApis.WxAppCode(conf.WxAppid, conf.WxSecret, path, Wtm.Cache), "image/jpg", fileName);

        }
        [HttpGet("[action]")]
        public Result<dynamic> WxInfo()
        {
            var site = confService.Get<WechatApp>();
            return new Result<dynamic>
            {
                Data = new
                {
                    site?.WxAboutUrl,
                    site.WxHelpUrl
                }
            };
        }
        /// <summary>
        ///创建一个公众号回调
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        [Public]
        public Result CreateMpAuthUrl(CreateMpUrl req)
        {
            var mpconf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<WechatMp>();
            if (mpconf != null)
            {
                var url  = $"https://open.weixin.qq.com/connect/oauth2/authorize?appid={mpconf.WxMpAppid}&redirect_uri={req.ReturnUrl}&response_type=code&scope=snsapi_base&state=b{req.EventKey}&connect_redirect=1#wechat_redirect";
                return new Result<dynamic> { Data = url };
            }
            return new Result(ResultCodes.SystemErr, "公众号未配置");
        }
        /// <summary>
        /// 公众号授权登陆, 
        /// </summary>
        /// <param name="code">公众号获取的code</param>
        /// <param name="state"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        [Public]
        public async Task<Result> WxLogin(string code, string state, string returnUrl)
        {
            if (string.IsNullOrEmpty(code))
            {
                return new Result(ResultCodes.SystemErr, "您拒绝了授权");
            }
            if (state.StartsWith('b'))//判断是否为前面创建的url
            {
                var mpconf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<WechatMp>();
                if (mpconf != null && !string.IsNullOrWhiteSpace(mpconf.WxMpAppid) && !string.IsNullOrWhiteSpace(mpconf.WxMpSecret))
                {
                    var result = await WechatApis.GetOauthAccessToken(mpconf.WxMpAppid, mpconf.WxMpSecret, code);
                    if (result.TryGetValue("openid", out dynamic openid) ){
                        var id= $"{openid}";
                        var dict=new Dictionary<string, string>();
                        foreach (var item in result)
                        {
                            dict.Add(item.Key, $"{item.Value}");
                        }

                        var wxtoken=Wtm.SetWxSession(dict);
                        var user = DC.Set<Oauth>().Include(x => x.TargetUser).FirstOrDefault(x => x.OpenId == id && x.Source == Oauth.WxMp);
                        if(user != null)
                        {
                            //登录
                            LoginUserInfo login = new LoginUserInfo
                            {
                                UserId = user.TargetUser.ID.ToString(),
                                ITCode = user.TargetUser.ITCode,
                                Name = user.TargetUser.Name,
                                PhotoId = user.TargetUser.PhotoId,

                            };
                            login.LoadBasicInfoAsync(Wtm).Wait();
                            Wtm.LoginUserInfo = login;
                            var tokenService = HttpContext.RequestServices.GetService(typeof(ITokenService)) as ITokenService;
                            Token token = tokenService.IssueTokenAsync(Wtm.LoginUserInfo).Result;

                            AuthenticationProperties properties = new AuthenticationProperties
                            {
                                IsPersistent = true,
                                ExpiresUtc = DateTimeOffset.UtcNow.Add(TimeSpan.FromDays(30))
                            };

                            var principal = login.CreatePrincipal();
                            HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties).Wait();
                            return new Result<dynamic> { Code = ResultCodes.Success, Msg = wxtoken ,Data=token};
                        }
                        else
                        {
                            //todo 可以在此做注册
                            return new Result { Code= ResultCodes.Success,Msg= wxtoken };
                        }
                    }
                }
                else
                {
                    return new Result(ResultCodes.SystemErr, "系统微信配置有误");
                }
            }
            return new Result(ResultCodes.SystemErr, "验证失败！请从正规途径进入");
        }

        /// <summary>
        /// 公众号jsapi 授权
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        [Public]
        public async Task<Result> JsApi(string url)
        {
            var conf = confService.Get<WechatMp>();
            
            var jssdkUiPackage =await WechatApis.GetJsSdkPackage(conf.WxMpAppid, conf.WxMpSecret, url,Wtm.Cache);
            return new Result<dynamic> { Data = jssdkUiPackage };
        }
        /// <summary>
        /// 获取单位名称
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("[action]")]
        [AllRights]
        public Result GetCompanyInfoName(Guid id,string Type)
        {
            var q = DC.Set<CustomerTable>().Include(x => x.CompanyInfo).AsNoTracking();
            //前端页面给不了id值我，那加上名称来
            if (!string.IsNullOrEmpty(Type))
            {
                q = q.Where(x => x.Name == Type);
            }
            else
            {
                q = q.Where(x => x.ID == id);
            }
            var rv = q.FirstOrDefault();
            var data = new
            {
                CompanyInfoId = rv?.CompanyInfoId,
                Name = rv?.Name,
                Phone = rv?.Phone,
                Address = rv?.CompanyInfo?.Address
            };
            return new Result<dynamic> { Data = data };
        }

    }
    public class WxLoginReq
    {
        public string Code { get; set; }
        public string State { get; set; }
    }

    public class CreateMpUrl
    {
        public string ReturnUrl { get; set; }
        public string EventKey { get; set; }
    }
}
