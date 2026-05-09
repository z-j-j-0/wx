using System.Threading.Tasks;
using Zlink.Model.Configs;
using Zlink.Model.Services;
using Microsoft.Extensions.DependencyInjection;
using Zlink.Payment.JiaLian;
using Configs = Zlink.Payment.JiaLian.Configs;
using Zlink.Model;
using System.Text.Json;

namespace Zlink.ViewModel.KVVMS
{
    public class JLConfigVM : KVConfigVM<Configs>
    {

        protected override void InitVM()
        {
            base.InitVM();
            if (Entity == null)
            {
                Entity = new Configs();
            }

        }
        public override void Save(string refPath="")
        {
            var type = typeof(Configs);
            var conf = DC.Set<KVConf>().FirstOrDefault(x => x.Group == type.Namespace && x.Key == type.Name);
            if (conf != null)
            {
                var c = JsonSerializer.Deserialize<Configs>(conf.Value);
                //todo 如果商户号变了，就要重新加机50720711
                if (c.MerchNo != Entity.MerchNo)
                {
                    Entity.TermNo = "";
                    Entity.AreaCode = "";
                    Entity.PathAuthStatus = "0";
                    MSD.AddModelError("Entity.TermNo", "首次配置请填写装机地址");
                    base.Save();
                    return;
                }
                if (string.IsNullOrWhiteSpace(c.TermNo))
                {
                    if (string.IsNullOrWhiteSpace(Entity.DetAddress))
                    {
                        MSD.AddModelError("Entity.DetAddress", "首次配置请填写装机地址");
                        return;
                    }
                    else
                    {
                        //自动发起加机
                        c.DetAddress = Entity.DetAddress;
                        c.AreaCode = Entity.AreaCode;
                        var rsp = PaymentHelper.ClientAddQrDevice(Entity);
                        if (rsp["ret_code"] != "00")
                        {
                            MSD.AddModelError("Entity.DetAddress", "码付加机失败" + rsp["ret_msg"]);
                            return;
                        }
                        else
                        {
                            Entity.TermNo = rsp["term_no"];
                            Entity.DeviceNo = rsp["device_no"];
                            Entity.ClientProtocolId = rsp["protocol_id"];
                        }
                    }
                }
            }
            base.Save();
            if (Entity.PathAuthStatus != "1")
            {
                var service = Wtm.ServiceProvider.GetService<IKVConfService>();
                Task.Run(() =>
                {
                    var conf = service.Get<Zlink.Payment.JiaLian.Configs>();
                    var confWeapp = service.Get<WechatApp>();
                    if (confWeapp != null && !string.IsNullOrWhiteSpace(confWeapp.WxAppid))
                        PaymentHelper.WechatAuthPath(conf, confWeapp.WxAppid);
                    var confMp = service.Get<WechatMp>();
                    if (confMp != null && !string.IsNullOrWhiteSpace(confMp.WxMpAppid))
                        PaymentHelper.WechatAuthPath(conf, confMp.WxMpAppid);
                    conf.PathAuthStatus = "1";
                    service.Save(conf);
                });
            }

        }
    }
}
