using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using Zlink.Model.Payment;
using Zlink.Payment.JiaLian;
using Zlink.Payment.WechatPay;
using Zlink.Payment;
using Zlink.ViewModel.payment.PaymentLogVMs;
using Zlink.Model.Services;
using Zlink.Web.Filters;

namespace Zlink.Web.Areas.payment.Controllers
{
    [Route("ticket/api/wxpay")]
    [Public]
    [ApiController]
    [Api]
    [AllowAnonymous]

    public class PaymentCallbackController : BaseApiController
    {

        private readonly IKVConfService confService;
        public PaymentCallbackController(IKVConfService service)
        {
            confService = service;
        }
        [HttpPost("[action]")]
        public string Index()
        {
            return "ok";
        }
        [HttpPost("[action]")]
        public dynamic CallBack()
        {
            using (MemoryStream body = new MemoryStream())
            {
                Request.Body.CopyTo(body);
                body.Position = 0;
                string d = Encoding.UTF8.GetString(body.ToArray());
                WxPayData payData = new WxPayData();
                try
                {
                    payData.FromXml(d);
                }
                catch (WxPayException ex)
                {
                    WxPayData wxPayData = new WxPayData();
                    wxPayData.SetValue("return_code", "FAIL");
                    wxPayData.SetValue("return_msg", ex.Message);
                    WxPayData.Log("WxCallback  error : " + wxPayData.ToXml());
                    return wxPayData.ToXml();
                }
                var config = confService.Get<Model.Configs.WechatPay>();
                if (config == null || string.IsNullOrWhiteSpace(config.WxPayKey) || string.IsNullOrWhiteSpace(config.WxMchId))
                {
                    WxPayData wxPayData = new WxPayData();
                    wxPayData.SetValue("return_code", "FAIL");
                    wxPayData.SetValue("return_msg", "系统未配置微信支付信息");
                    WxPayData.Log("WxCallback  error : " + wxPayData.ToXml());
                    return wxPayData.ToXml();
                }
                if (payData.CheckSign(WxPayData.SIGN_TYPE_HMAC_SHA256, config.WxPayKey))
                {
                    string no = payData.GetValue("out_trade_no")?.ToString();
                    var payLog = DC.Set<PaymentLog>().FirstOrDefault(x => x.SerialNo == no);
                    if (payLog == null)
                    {
                        WxPayData wxPayData1 = new WxPayData();
                        wxPayData1.SetValue("return_code", "FAIL");
                        wxPayData1.SetValue("return_msg", "找不到訂單");
                        WxPayData.Log("order notify  : " + wxPayData1.ToXml());
                        return wxPayData1.ToXml();
                    }
                    else
                    {
                        payLog.CallBackRaw = JsonConvert.SerializeObject(payData.GetValues());
                        payLog.TradeNo = payData.GetValue("transaction_id")?.ToString();
                        var vm = Wtm.CreateVM<PaymentLogVM>();
                        vm.SetEntity(payLog);
                        try
                        {
                            vm.PaymentNotify();

                            WxPayData wxPayData1 = new WxPayData();
                            wxPayData1.SetValue("return_code", "SUCCESS");
                            wxPayData1.SetValue("return_msg", "OK");
                            WxPayData.Log("order notify success : ");
                            return wxPayData1.ToXml();
                        }
                        catch (Exception ex)
                        {
                            WxPayData wxPayData1 = new WxPayData();
                            wxPayData1.SetValue("return_code", "FAIL");
                            wxPayData1.SetValue("return_msg", ex.Message);
                            WxPayData.Log("更改订单失败 " + ex.Message);
                            return wxPayData1.ToXml();
                        }

                    }
                }
                else
                {
                    WxPayData wxPayData = new WxPayData();
                    wxPayData.SetValue("return_code", "FAIL");
                    wxPayData.SetValue("return_msg", "签名失败");
                    WxPayData.Log("WxCallback CheckSign  err : " + wxPayData.ToXml());
                    return wxPayData.ToXml();
                }
            }
        }
        [HttpPost("[action]")]
        [HttpGet("[action]")]
        public dynamic JLCallback()
        {
            using (MemoryStream body = new MemoryStream())
            {
                Request.Body.CopyTo(body);
                body.Position = 0;
                string str = Encoding.UTF8.GetString(body.ToArray());
                PaymentHelper.Log($"收到嘉联的回调{str}");
                var rsp = JsonConvert.DeserializeObject<Dictionary<string, string>>(str);
                var forSign = PaymentHelper.Copy(rsp);
                var config = confService.Get<Zlink.Payment.JiaLian.Configs>();
                forSign.Remove("sign");
                var sign = RSAFromPkcs8.verify(PaymentHelper.QueryString(PaymentHelper.Order(forSign)), rsp["sign"], config.PublicKeyPath, "utf-8");
                if (!sign)
                {
                    PaymentHelper.Log($"验签失败{PaymentHelper.QueryString(PaymentHelper.Order(rsp))}");
                    return Content("error");
                }
                else if (rsp["status"].Equals("S", StringComparison.InvariantCultureIgnoreCase))
                {
                    //交易成功
                    string no = rsp["out_trade_no"];
                    var payLog = DC.Set<PaymentLog>().FirstOrDefault(x => x.SerialNo == no);
                    if (payLog == null)
                    {
                        PaymentHelper.Log($"找不到原始交易{no}");
                        return Content("error");
                    }
                    else
                    {
                        payLog.CallBackRaw = str;
                        payLog.TradeNo = rsp["order_no"];
                        var vm = Wtm.CreateVM<PaymentLogVM>();
                        vm.SetEntity(payLog);
                        try
                        {
                            vm.PaymentNotify();
                            return Content("success");
                        }
                        catch (Exception ex)
                        {
                            PaymentHelper.Log($"更新订单状态发生异常:{ex.Message},{ex.StackTrace}");
                            return Content("error");
                        }

                    }

                }
                return Content("error");
            }
        }
    }
}
