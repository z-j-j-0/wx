using WalkingTec.Mvvm.Mvc.Binders;
using Zlink.Model.Configs;
using Zlink.ViewModel.KVVMS;

namespace Zlink.Web.Controllers
{
    [ActionDescription("系统参数")]
    public partial class SystemConfigController : BaseController
    {
        #region Edit
        [ActionDescription("系统参数")]
        public ActionResult Index()
        {

            List<SystemConfigMenu> Configs = new List<SystemConfigMenu> {
                 new SystemConfigMenu{
                    Name= "嘉联支付参数",
                    URL=Url.Action("JLSettings")
                },
                new SystemConfigMenu{
                    Name= "微信小程序",
                    URL=Url.Action("WechatApp")
                }, new SystemConfigMenu{
                    Name= "微信公众号",
                    URL=Url.Action("WechatMp")
                },
                new SystemConfigMenu{
                    Name= "微信支付",
                    URL=Url.Action("WechatPay")
                },
                new SystemConfigMenu{
                    Name= "系统参数",
                    URL=Url.Action("System")
                },
                //  new SystemConfigMenu{
                //    Name= "短信配置",
                //    URL=Url.Action("MessageSetting")
                //},
               
            };

            return PartialView(Configs);
        }
        #endregion
        private ActionResult Save<T>(KVConfigVM<T> vm, string viewName) where T : class ,new()
        {
            if (!ModelState.IsValid)
            {
                return PartialView(viewName, vm);
            }
            else
            {
                vm.Save();
                if (!ModelState.IsValid)
                {
                    vm.DoReInit();
                    return PartialView(viewName, vm);
                }
                else
                {
                    return FFResult().Alert("保存成功").CloseDialog();
                }
            }
        }
        [ActionDescription("嘉联支付参数")]
        public ActionResult JLSettings()
        {
            var vm = Wtm.CreateVM<JLConfigVM>();
            return PartialView(vm);
        }
        [ActionDescription("嘉联支付参数")]
        [HttpPost]
        [StringNeedLTGT]
        public ActionResult JLSettings(JLConfigVM vm)
        {
            return Save(vm, "JLSettings");
        }
        [ActionDescription("微信小程序")]
        public ActionResult WechatApp()
        {
            var vm = Wtm.CreateVM<WeChatAppVM>();
            return PartialView(vm);
        }
        [HttpPost]
        [StringNeedLTGT]
        [ActionDescription("微信小程序")]
        public ActionResult WechatApp(WeChatAppVM vm)
        {
            return Save(vm, "WechatApp");
        }
        [ActionDescription("微信公众号")]
        public ActionResult WechatMp()
        {
            var vm = Wtm.CreateVM<WechatMpVM>();
            return PartialView(vm);
        }
        [HttpPost]
        [StringNeedLTGT]
        [ActionDescription("微信公众号")]
        public ActionResult WechatMp(WechatMpVM vm)
        {
            return Save(vm, "WechatMp");
        }

        [ActionDescription("微信支付")]
        public ActionResult WechatPay()
        {
            var vm = Wtm.CreateVM<KVConfigVM<Model.Configs.WechatPay>>();
            return PartialView(vm);
        }
        [HttpPost]
        [StringNeedLTGT]
        [ActionDescription("微信支付")]
        public ActionResult WechatPay(KVConfigVM<Model.Configs.WechatPay> vm)
        {
            return Save(vm, "WechatPay");
        }

        [ActionDescription("系统参数")]
        public ActionResult System()
        {
            var vm = Wtm.CreateVM<SystemConfigVM>();
            return PartialView(vm);
        }


        [HttpPost]
        [StringNeedLTGT]
        [ActionDescription("系统参数")]
        public ActionResult System(SystemConfigVM vm)
        {
            return Save(vm, "System");
        }

        [ActionDescription("短信配置")]
        [AllRights]
        public ActionResult MessageSetting()
        {
            var vm = Wtm.CreateVM<MessageSettingVM>();
            return PartialView(vm);
        }
        [HttpPost]
        [StringNeedLTGT]
        [ActionDescription("短信配置")]
        [AllRights]
        public ActionResult MessageSetting(MessageSettingVM vm)
        {
            if (string.IsNullOrWhiteSpace(vm.Entity.Value))
            {
                vm.MSD.AddModelError("Value", "键值内容必填");
                //vm.DoReInit();
                return PartialView("MessageSetting", vm);
            }
            else if (!vm.Entity.Value.Contains('|'))
            {
                vm.MSD.AddModelError("Value", "键值之间用“|”分隔，一行一个");
               // vm.DoReInit();
                return PartialView("MessageSetting", vm);
            }
            else {
                return Save(vm, "MessageSetting");
            }
            
        }
    }

}
