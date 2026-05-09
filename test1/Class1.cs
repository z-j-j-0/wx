using Microsoft.AspNetCore.DataProtection;
using Senparc.NeuChar.NeuralSystems;
using Senparc.Weixin;
using Senparc.Weixin.MP.AdvancedAPIs;
using Senparc.Weixin.MP.AdvancedAPIs.TemplateMessage;
using Senparc.Weixin.MP.CommonAPIs;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
namespace test1
{
    class Class1
    {

        static async Task Main(string[] args)
        {
            //var rsp = await TemplateApi.SendTemplateMessageAsync(accessToken.access_token,req.OpenId,req.TempId,req.Url,req.Params,req.WxApp);
            var data = new
            {
                thing10 = new { value = "张三" },
                thing2 = new { value = "张三" },
                phone_number8 = new { value = "17891162939" },
                time3 = new { value = "2023年3月25日" },
            };
            var aaa = "84_FB6xglM31L-L-VIicACcgNSK2YG8w7aeDWsTX_5fFN30_rL6BZbNjkopzBY5kpy9CEgrYix5K_JpF4UsQxnN4OuE_EIx3lXHiMPPNwOIQGUq6IMfC_gAMtodmcAGIDdAEAPRM";

           
            //var rsp = await TemplateApi.SendTemplateMessageAsync(aaa, "o3k7Y02aUMl4exjzLQhMuln2IWZ4", "HiKt42k8gGrTO6nxmk8nZTzsji8O0jXxHFz8yYkTGM8", "https://xmglxt.a.2009xc.com/pages/index/index?status=Created", data);
            //if (rsp.errcode != ReturnCode.请求成功)
            //{
            //}
        }

    }
}
