using Zlink.Model.Payment;
using Zlink.Model.Services;
using Zlink.Payment.JiaLian.Request;
using Zlink.Payment.JiaLian;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Zlink.Model.Configs;
using Zlink.ViewModel.Helpers;
using Zlink.Payment.WechatPay;

namespace Zlink.ViewModel.payment.PaymentLogVMs
{
    public partial class PaymentLogVM : BaseCRUDVM<PaymentLog>
    {
        public PaymentLogVM()
        {
        }

        protected override void InitVM()
        {
        }
        ///// <summary>
        ///// 支付状态同步
        ///// </summary>
        ///// <returns></returns>
        //public CommonResponse<dynamic> StatusSync()
        //{

        //}

        public override void DoAdd()
        {
            base.DoAdd();
        }
        /// <summary>
        /// 新版的嘉联支付只需要传入各个支付方式的必备参数，支付通道相关和订单相关的参数在方法内组装
        /// </summary>
        /// <param name="authCode">授权码</param>
        /// <param name="orderTitle">订单标题</param>
        /// <returns></returns>
        public Result<dynamic> JLMicroPayV2(string authCode, string orderTitle)
        {
            var conf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<Payment.JiaLian.Configs>();
            var req = new MicroPayRequest();
            req.attach = orderTitle ?? "系统订单";
            req.auth_code = authCode;
            req.body = Entity.Remark;
            req.out_trade_no = Entity.SerialNo;
            req.total_fee = $"{decimal.ToInt32(Entity.Amount * 100)}";
            req.pay_type = PayTrades.GetTradeType(authCode);
            req.mch_create_ip = QrPayHelper.GetLocalIP();
            var payment = new QrPayHelper(conf);
            try
            {
                var rsp = payment.MicroPay(req);
                if (rsp.ret_code.Equals("00"))
                {
                    if (rsp.status.Equals("2"))
                    {
                        //付款成功的
                        Entity.ApiName = "扫码-Micropay";
                        Entity.CallBackRaw = System.Text.Json.JsonSerializer.Serialize(rsp);
                        Entity.PayedTime = DateTime.Now;
                        Entity.Success = true;
                        Entity.TradeNo = rsp.transaction_id;
                        DC.UpdateEntity(Entity);
                        DC.SaveChanges();
                        return new Result<dynamic>() { Data = rsp };
                    }
                    else if (rsp.status.Equals("3"))
                    {
                        //失败的
                        return new Result<dynamic>(ResultCodes.StateError, "订单支付失败");

                    }
                    else if (rsp.status.Equals("1"))
                    {
                        //待确认的订单就循环发起查询
                        var rsp2 = payment.OrderStatusQuery(new OrderStatusQueryRequest
                        {
                            out_trade_no = rsp.out_trade_no,
                            transaction_id = rsp.transaction_id
                        });
                        while (rsp2.status.Equals("1"))
                        {
                            rsp2 = payment.OrderStatusQuery(new OrderStatusQueryRequest
                            {
                                out_trade_no = rsp.out_trade_no,
                                transaction_id = rsp.transaction_id
                            });
                        }
                        if (rsp2.status.Equals("2"))
                        {
                            //付款成功的
                            Entity.ApiName = "扫码-Micropay";
                            Entity.CallBackRaw = JsonSerializer.Serialize(rsp2);
                            Entity.PayedTime = DateTime.Now;
                            Entity.Success = true;
                            Entity.TradeNo = rsp2.transaction_id;
                            DC.UpdateEntity(Entity);
                            DC.SaveChanges();
                            return new Result<dynamic>() { Data = rsp2 };
                        }
                        else if (rsp.status.Equals("3"))
                        {
                            //失败的
                            return new Result<dynamic>(ResultCodes.StateError, "订单支付失败");

                        }
                        else
                        {
                            //todo 未知状态不能处理，发起关单，退款
                            return new Result<dynamic>(ResultCodes.StateError, "支付机构返回的状态码不能处理,已自动发起关单");
                        }
                    }
                    else
                    {
                        //todo 未知状态不能处理，发起关单，退款
                        return new Result<dynamic>(ResultCodes.StateError, "支付机构返回的状态码不能处理,已自动发起关单");
                    }

                }
                else
                {
                    if (rsp.ret_code.Equals("-91") || rsp.ret_code.Equals("-92"))
                    {
                        //todo 响应出错或者解析报文出错的 查询订单有没有付款成功，然后发起关单

                    }
                    return new Result<dynamic>(ResultCodes.SystemErr, $"{rsp.ret_code},{rsp.ret_msg}");
                }

            }
            catch (Exception ex)
            {
                return new Result<dynamic>(ResultCodes.SystemErr, ex.Message) { Data = ex.StackTrace };
            }
        }

        /// <summary>
        /// todo 如果接口有异常则应该发起撤单
        /// </summary>
        /// <param name="authCode"></param>
        /// <returns>返回的Code= 99 表示系统异常，</returns>
        public Result<dynamic> JLMicroPay(string authCode)
        {
            //付款码99开头表示会员账户支付
            //if (authCode.Length == 18 && authCode.StartsWith("99"))
            //{
            //    var dealVm = Wtm.CreateVM<DealVm>();
            //    var rsp2 = dealVm.QrPay(authCode, Entity.Amount, Entity.SerialNo, Entity.Remark);
            //    if (rsp2.Code == ResultCodes.Success)
            //    {
            //        //付款成功的
            //        Entity.ApiName = typeof(DealLog).FullName;
            //        Entity.CallBackRaw = JsonSerializer.Serialize(rsp2);
            //        Entity.PayedTime = DateTime.Now;
            //        Entity.Success = true;
            //        Entity.TradeNo = $"{rsp2.Data}";
            //        DC.UpdateEntity(Entity);
            //        DC.SaveChanges();
            //    }
            //    return rsp2;
            //}
            //if (1 == 1)
            //    return AbcH5Pay(authCode);
            var conf = Wtm.ServiceProvider.GetService<IKVConfService>()!.Get<Zlink.Payment.JiaLian.Configs>();
            Dictionary<string, string> pairs = new Dictionary<string, string>
            {
                { "trade_type", PayTrades.GetTradeType(authCode) },
                { "out_trade_no", Entity.SerialNo },
                { "order_date", DateTime.Now.ToString("yyyyMMddHHmmss") },
                { "trade_amount", $"{decimal.ToInt32(Entity.Amount * 100)}" },
                { "auth_code", authCode },
                { "goods_name", Entity.Remark },
                { "client_ip", PaymentHelper.GetLocalIP() }
            };

            var rsp = PaymentHelper.Unified(conf, pairs);
            if (!rsp.ContainsKey("ret_code"))
            {
                return new Result<dynamic>(ResultCodes.SystemErr, "支付机构响应异常");
            }
            if (rsp["ret_code"].Equals("00"))
            {
                while (rsp["ret_code"].Equals("00") && rsp["status"].Equals("W", StringComparison.InvariantCultureIgnoreCase))
                {
                    if (!rsp.ContainsKey("ret_code"))
                    {
                        return new Result<dynamic>(ResultCodes.SystemErr, "支付机构响应异常");
                    }
                    if (!rsp["ret_code"].Equals("00"))
                    {
                        return new Result<dynamic>(ResultCodes.StateError, $"{rsp["ret_code"]},{rsp["ret_msg"]}");

                    }
                    rsp = PaymentHelper.Query(conf, Entity.SerialNo);
                }
                if (rsp["status"].Equals("S", StringComparison.InvariantCultureIgnoreCase))
                {
                    //付款成功的
                    Entity.ApiName = PayTrades.GetTradeName(PayTrades.GetTradeType(authCode));
                    Entity.CallBackRaw = JsonSerializer.Serialize(rsp);
                    Entity.PayedTime = DateTime.Now;
                    Entity.Success = true;
                    Entity.TradeNo = rsp["order_no"];
                    DC.UpdateEntity(Entity);
                    DC.SaveChanges();
                    return new Result<dynamic>() { Data = rsp };
                }
                else if (rsp["status"].Equals("F", StringComparison.InvariantCultureIgnoreCase))
                {
                    return new Result<dynamic>(ResultCodes.StateError, $"{rsp["ret_code"]},{rsp["ret_msg"]}");
                }
                else
                {
                    //todo 未知状态不能处理，发起关单，退款
                    return new Result<dynamic>(ResultCodes.StateError, "支付机构返回的状态码不能处理,已自动发起关单");
                }

            }
            else if (rsp["ret_code"].Equals("-100"))
            {
                //todo 发起冲正
                //todo 发起冲正
                return new Result<dynamic>(ResultCodes.StateError, rsp["ret_msg"]);

            }
            else
            {
                return new Result<dynamic>(ResultCodes.StateError, $"{rsp["ret_code"]},{rsp["ret_msg"]}");
            }
        }
        /// <summary>
        /// 嘉联退款
        /// </summary>
        /// <param name="paymentLog">要退款的支付记录</param>
        /// <returns></returns>
        public Result<dynamic> JLRefund(PaymentLog paymentLog)
        {
            try
            {
                //if (paymentLog.ApiName == typeof(DealLog).FullName)
                //{
                //    var old = DC.Set<DealLog>().AsNoTracking().FirstOrDefault(x => x.OrderNo == paymentLog.TradeNo && x.OutOrderNo == paymentLog.SerialNo);
                //    if (old != null)
                //    {
                //        //原来用会员码付款的
                //        var dealVm = Wtm.CreateVM<DealVm>();
                //        var rsp2 = dealVm.Cancel(old.ID, Entity.Remark, Entity.SerialNo);
                //        if (rsp2.Code == ResultCodes.Success)
                //        {
                //            //成功的
                //            Entity.PayedTime = DateTime.Now;
                //            Entity.Success = true;
                //            Entity.TradeNo = rsp2.Data;

                //            DC.UpdateEntity(Entity);
                //            DC.SaveChanges();
                //        }
                //        return new Result<dynamic> { Data = rsp2.Data };
                //    }


                //    //var rsp2 = dealVm.Cancel(authCode, Entity.Amount, Entity.SerialNo, Entity.Remark);

                //}

                var conf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<Zlink.Payment.JiaLian.Configs>();
                var pairs = new Dictionary<string, string>
                {
                    { "order_no", paymentLog.TradeNo },
                    { "out_trade_no", Entity.SerialNo },
                    { "trade_amount", $"{decimal.ToInt32(paymentLog.Amount * 100)}" },
                    { "refund_amount", $"{decimal.ToInt32(Entity.Amount * 100)}" },
                    { "refund_desc", Entity.Remark }
                };
                var rsp = PaymentHelper.Refund(conf, pairs);
                Entity.UpdateTime = DateTime.Now;
                Entity.CallBackRaw = JsonSerializer.Serialize(rsp);
                if (!rsp.ContainsKey("ret_code"))
                {
                    DC.UpdateEntity(Entity);
                    return new Result<dynamic>(ResultCodes.SystemErr, "响应无效");
                }
                if (!rsp["ret_code"].Equals("00"))
                {
                    DC.UpdateEntity(Entity);
                    return new Result<dynamic>(ResultCodes.StateError, $"{rsp["ret_code"]},{rsp["ret_msg"]}");

                }
                if (rsp["status"].Equals("S", StringComparison.InvariantCultureIgnoreCase))
                {
                    //成功的
                    Entity.PayedTime = DateTime.Now;
                    Entity.Success = true;
                    Entity.TradeNo = rsp["refund_no"];
                }
                DC.UpdateEntity(Entity);
                return new Result<dynamic>() { Data = rsp };
            }
            catch (Exception ex)
            {
                return new Result<dynamic>(ResultCodes.SystemErr, ex.Message);
            }
        }

        public Result<dynamic> JLWxPay(string openId, string notityUrl, string userIp, bool wxapp = true)
        {
            Entity.ApiName = PayTrades.GetTradeName(PayTrades.wechatJsApi);
            var conf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<Payment.JiaLian.Configs>();
            var wxconfig = Wtm.ServiceProvider.GetService<IKVConfService>().Get<WechatApp>();
            var wxMPconfig = Wtm.ServiceProvider.GetService<IKVConfService>().Get<WechatMp>();

            Dictionary<string, string> pairs = new Dictionary<string, string>
            {
                { "appid", $"{(wxapp ? wxconfig?.WxAppid ?? "" : wxMPconfig.WxMpAppid ?? "")}" },
                { "trade_type", PayTrades.wechatJsApi },
                { "out_trade_no", Entity.SerialNo },
                { "order_date", DateTime.Now.ToString("yyyyMMddHHmmss") },
                { "trade_amount", $"{decimal.ToInt32(Entity.Amount * 100)}" },
                { "openid", openId },
                { "goods_name", Entity.Remark },
                { "notify_url", notityUrl },
                { "client_ip", userIp }
            };
            var rsp = PaymentHelper.Unified(conf, pairs);
            if (!rsp.ContainsKey("ret_code"))
            {
                return new Result<dynamic>(ResultCodes.SystemErr, "支付机构响应异常");
            }
            if (rsp["ret_code"].Equals("00"))
            {
                var payInfo = JsonSerializer.Deserialize<Dictionary<string, string>>(rsp["pay_info"]);
                return new Result<dynamic>()
                {
                    Data = new
                    {
                        appId = payInfo["appId"],
                        timeStamp = payInfo["timeStamp"],
                        nonceStr = payInfo["nonceStr"],
                        package = payInfo["package"],
                        signType = payInfo["signType"],
                        paySign = payInfo["paySign"]
                    }
                };
            }
            else
            {
                return new Result<dynamic>(ResultCodes.StateError, $"{rsp["ret_code"]},{rsp["ret_msg"]}");
            }

        }

        //public Result<dynamic> DoSwanRefund(PaymentLog paymentLog)
        //{
        //    Entity.ApiName = "swan_pay";
        //    var conf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<SwanConfig>();
        //    if (conf == null || string.IsNullOrWhiteSpace(conf.AppKey) || string.IsNullOrWhiteSpace(conf.AppId)
        //        || string.IsNullOrWhiteSpace(conf.AppSecret)
        //        || string.IsNullOrWhiteSpace(conf.PrivateKey))
        //    {
        //        return new Result<dynamic>(ResultCodes.SystemErr, "支付参数未设置");
        //    }
        //    //先获取getAccessToken
        //    var access_token = Wtm.Cache.Get<string>("swan_access_token");
        //    if (string.IsNullOrWhiteSpace(access_token))
        //    {
        //        var url = $"https://openapi.baidu.com/oauth/2.0/token?grant_type=client_credentials&client_id={conf.AppKey}&client_secret={conf.AppSecret}&scope=smartapp_snsapi_base";
        //        var httpClient = new HttpClient();
        //        var response = httpClient.GetStringAsync(url).Result;
        //        var temp1 = JsonSerializer.Deserialize<Dictionary<string, object>>(response);
        //        if (temp1.ContainsKey("access_token"))
        //        {
        //            access_token = temp1["access_token"].ToString();
        //            Wtm.Cache.Add("swan_access_token", access_token, new DistributedCacheEntryOptions { AbsoluteExpiration = DateTimeOffset.Now.AddDays(10) });
        //        }
        //    }
        //    if (string.IsNullOrEmpty(access_token))
        //    {
        //        return new Result<dynamic>(ResultCodes.SystemErr, "支付参数获取失败");
        //    }
        //    var sraw = JsonSerializer.Deserialize<Dictionary<string, object>>(paymentLog.CallBackRaw);
        //    var req = new Dictionary<string, string>();
        //    req["access_token"] = access_token;
        //    req["applyRefundMoney"] = $"{decimal.ToInt32(Entity.Amount * 100)}";
        //    req["bizRefundBatchId"] = Entity.SerialNo;
        //    req["isSkipAudit"] = "1";
        //    req["orderId"] = paymentLog.TradeNo;
        //    req["refundReason"] = Entity.Remark;
        //    req["refundType"] = "1";
        //    req["tpOrderId"] = paymentLog.SerialNo;
        //    req["userId"] = sraw["userId"].ToString();
        //    req["refundNotifyUrl"] = $"{ConfigInfo.AppSettings["SiteUrl"]}/ticket/api/wxpay/BaiduRefundCallback";
        //    req["pmAppKey"] = conf.PaymentAPPKEY;
        //    var rsp = BaiduPay.Refund(req);
        //    if (!rsp.ContainsKey("errno"))
        //    {
        //        return new Result<dynamic>(ResultCodes.SystemErr, "支付机构响应异常");
        //    }
        //    if (int.Parse(rsp["errno"].ToString()) == 0)
        //    {
        //        var data = JsonSerializer.Deserialize<Dictionary<string, object>>(rsp["data"].ToString());
        //        Entity.PayedTime = DateTime.Now;
        //        Entity.Success = true;
        //        Entity.TradeNo = data["refundBatchId"].ToString();
        //        DC.UpdateEntity(Entity);
        //        return new Result<dynamic>() { Data = rsp };

        //    }
        //    else
        //    {
        //        return new Result<dynamic>(ResultCodes.StateError, $"{rsp["errno"]},{rsp["msg"]}");
        //    }
        //}

        //public Result<dynamic> DoTTRefund(PaymentLog paymentLog)
        //{
        //    Entity.ApiName = "tt_pay";
        //    var conf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<TTApp>();
        //    if (conf == null || string.IsNullOrWhiteSpace(conf.Appid) || string.IsNullOrWhiteSpace(conf.PaymentToken)
        //        || string.IsNullOrWhiteSpace(conf.PaymentSalt)
        //        || string.IsNullOrWhiteSpace(conf.PaymentMerchNo))
        //    {
        //        return new Result<dynamic>(ResultCodes.SystemErr, "支付参数未设置");
        //    }
        //    Dictionary<string, object> pairs = new Dictionary<string, object>();
        //    pairs.Add("app_id", conf.Appid);
        //    pairs.Add("out_order_no", paymentLog.SerialNo);
        //    pairs.Add("out_refund_no", Entity.SerialNo);

        //    pairs.Add("refund_amount", decimal.ToInt32(Entity.Amount * 100));
        //    pairs.Add("reason", Entity.Remark);
        //    pairs.Add("cp_extra", Entity.TradeNo);
        //    //pairs.Add("openid", openId);

        //    var rsp = Zlink.Payment.tt.PaymentHelper.Refund(pairs, conf.PaymentSalt);
        //    if (rsp.ErrNo == 0)
        //    {
        //        Entity.PayedTime = DateTime.Now;
        //        Entity.Success = true;
        //        Entity.TradeNo = rsp.RefundNo;
        //        DC.UpdateEntity(Entity);
        //        return new Result<dynamic>() { Data = rsp };
        //    }
        //    return new Result<dynamic>(rsp.ErrNo, rsp.ErrTips) { Data = rsp };
        //}

        //public Result<dynamic> SwanPay(string openId, string notifyUrl, string ip)
        //{
        //    var conf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<SwanConfig>();
        //    if (conf == null || string.IsNullOrWhiteSpace(conf.PrivateKey) || string.IsNullOrWhiteSpace(conf.PublicKey)
        //        || string.IsNullOrWhiteSpace(conf.PaymentAPPID)
        //        || string.IsNullOrWhiteSpace(conf.DealID)
        //         || string.IsNullOrWhiteSpace(conf.PaymentAPPKEY))
        //    {
        //        return new Result<dynamic>(ResultCodes.SystemErr, "支付参数未设置");
        //    }
        //    var reqParamsArr = new Dictionary<string, object>();
        //    reqParamsArr["appKey"] = conf.PaymentAPPKEY;
        //    reqParamsArr["dealId"] = conf.DealID;
        //    reqParamsArr["tpOrderId"] = Entity.SerialNo;
        //    reqParamsArr["totalAmount"] = decimal.ToInt32(Entity.Amount * 100);
        //    var sign = BaiduPay.sign(reqParamsArr, conf.PrivateKey);
        //    var bizInfo = new
        //    {
        //        appKey = conf.PaymentAPPKEY,
        //        dealId = conf.DealID,
        //        tpOrderId = Entity.SerialNo,

        //        totalAmount = decimal.ToInt32(Entity.Amount * 100),
        //        //returnData = "",
        //        displayData = new
        //        {
        //            dealTitle = "门票订单",
        //            dealSubTitle = Entity.Remark ?? "门票订单"
        //        },
        //        // orderDetailData = ""
        //    };
        //    return new Result<dynamic>
        //    {
        //        Data = new
        //        {
        //            dealId = conf.DealID,
        //            appKey = conf.PaymentAPPKEY,
        //            totalAmount = decimal.ToInt32(Entity.Amount * 100).ToString(),
        //            tpOrderId = Entity.SerialNo,
        //            notifyUrl = notifyUrl,
        //            dealTitle = "门票订单",
        //            signFieldsRange = "1",

        //            rsaSign = sign,
        //            bizInfo = bizInfo,
        //            payResultUrl = "/pages/order/list"
        //        }
        //    };

        //}

        //public Result<dynamic> TTPay(string notifyUrl)
        //{
        //    Entity.ApiName = "tt_pay";
        //    var conf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<TTApp>();
        //    if (conf == null || string.IsNullOrWhiteSpace(conf.Appid) || string.IsNullOrWhiteSpace(conf.PaymentToken)
        //        || string.IsNullOrWhiteSpace(conf.PaymentSalt)
        //        || string.IsNullOrWhiteSpace(conf.PaymentMerchNo))
        //    {
        //        return new Result<dynamic>(ResultCodes.SystemErr, "支付参数未设置");
        //    }
        //    Dictionary<string, object> pairs = new Dictionary<string, object>();
        //    pairs.Add("app_id", conf.Appid);
        //    pairs.Add("out_order_no", Entity.SerialNo);
        //    pairs.Add("total_amount", decimal.ToInt32(Entity.Amount * 100));
        //    pairs.Add("subject", $"票据订单");
        //    pairs.Add("body", Entity.Remark);
        //    pairs.Add("valid_time", 600);
        //    //pairs.Add("openid", openId);
        //    pairs.Add("notify_url", notifyUrl);

        //    var rsp = Zlink.Payment.tt.PaymentHelper.Pay(pairs, conf.PaymentSalt);
        //    return new Result<dynamic>(rsp.ErrNo, rsp.ErrTips) { Data = rsp.Data };
        //}

        /// <summary>
        /// 微信原生 JSApi小程序支付
        /// </summary>
        /// <param name="openId"></param>
        /// <param name="notityUrl"></param>
        /// <param name="userIp"></param>
        /// <param name="wxapp">是否为小程序</param>
        /// <returns></returns>
        public Result<dynamic> DoWxPayment(string openId, string notityUrl, string userIp, bool wxapp = true)
        {
            var conf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<WechatApp>();
            var conf2 = Wtm.ServiceProvider.GetService<IKVConfService>().Get<Model.Configs.WechatPay>();
            var wxMPconfig = Wtm.ServiceProvider.GetService<IKVConfService>().Get<WechatMp>();
            var now = DateTime.Now;
            WxPayConfig config = new WxPayConfig(wxapp ? conf.WxAppid : wxMPconfig.WxMpAppid, wxapp ? conf.WxSecret : wxMPconfig.WxMpSecret, conf2.WxPayKey, conf2.WxMchId, conf2.WxPaySSLCertPath, conf2.WxPaySSlCertPassword);
            WxPayApi payApi = new WxPayApi(config);
            WxPayData payData = new WxPayData();
            payData.SetValue("body", Entity.Remark ?? "订单");
            payData.SetValue("out_trade_no", Entity.SerialNo);
            payData.SetValue("total_fee", decimal.ToInt32(Entity.Amount * 100));

            payData.SetValue("time_start", now.ToString("yyyyMMddHHmmss"));
            payData.SetValue("time_expire", now.AddMinutes(20).ToString("yyyyMMddHHmmss"));
            payData.SetValue("trade_type", "JSAPI");
            payData.SetValue("openid", openId);
            payData.SetValue("notify_url", notityUrl);
            payData.SetValue("spbill_create_ip", userIp);
            WxPayData payRsp = payApi.UnifiedOrder(payData, 15);
            WxPayData wxPayData2 = new WxPayData();
            wxPayData2.SetValue("appId", payRsp.GetValue("appid"));
            wxPayData2.SetValue("timeStamp", payApi.GenerateTimeStamp());
            wxPayData2.SetValue("nonceStr", payApi.GenerateNonceStr());
            wxPayData2.SetValue("package", "prepay_id=" + payRsp.GetValue("prepay_id"));
            wxPayData2.SetValue("signType", WxPayData.SIGN_TYPE_HMAC_SHA256);
            wxPayData2.SetValue("paySign", wxPayData2.MakeSign(WxPayData.SIGN_TYPE_HMAC_SHA256, conf2.WxPayKey));

            return new Result<dynamic>() { Data = wxPayData2.GetValues() };
        }
        /// <summary>
        /// 微信扫码付，
        /// </summary>
        /// <param name="qrCode"></param>
        /// <returns></returns>
        public (bool success, string openid, string appid, string msg) DoWxMicropay(string qrCode)
        {
            var conf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<WechatApp>();
            var conf2 = Wtm.ServiceProvider.GetService<IKVConfService>().Get<Model.Configs.WechatPay>();
            var now = DateTime.Now;
            WxPayConfig config = new WxPayConfig(conf.WxAppid, conf.WxSecret, conf2.WxPayKey, conf2.WxMchId, conf2.WxPaySSLCertPath, conf2.WxPaySSlCertPassword);
            WxPayApi payApi = new WxPayApi(config);
            WxPayData payData = new WxPayData();
            payData.SetValue("body", Entity.Remark ?? "订单");
            payData.SetValue("out_trade_no", Entity.SerialNo);
            payData.SetValue("total_fee", decimal.ToInt32(Entity.Amount * 100));
            payData.SetValue("auth_code", qrCode);
            payData.SetValue("time_start", now.ToString("yyyyMMddHHmmss"));
            payData.SetValue("time_expire", now.AddMinutes(20).ToString("yyyyMMddHHmmss"));
            //payData.SetValue("trade_type", "JSAPI");

            WxPayData payRsp = payApi.Micropay(payData, 30);
            if (payRsp.GetValue("return_code").ToString().ToUpper() == "SUCCESS")
            {
                var appid = payRsp.GetValue("appid").ToString();
                //支付成功
                if (payRsp.CheckSign(WxPayData.SIGN_TYPE_HMAC_SHA256, conf2.WxPayKey))
                {
                    var succ = payRsp.GetValue("result_code").ToString().ToUpper() == "SUCCESS";
                    var openid = succ ? payRsp.GetValue("openid").ToString() : "";
                    var tradeNo = succ ? payRsp.GetValue("transaction_id").ToString() : "";
                    Entity.ApiName = "微信扫码-Micropay";
                    Entity.CallBackRaw = JsonSerializer.Serialize(payRsp.GetValues());
                    Entity.PayedTime = DateTime.Now;
                    Entity.Success = succ;
                    Entity.TradeNo = tradeNo;
                    DC.UpdateEntity(Entity);
                    DC.SaveChanges();
                    return (succ, openid, appid, $"{payRsp.GetValue("return_msg")},{payRsp.GetValue("err_code_des")}");
                }
                return (false, "", appid, $"{payRsp.GetValue("return_msg")},{payRsp.GetValue("err_code_des")}");
            }
            return (false, "", "", $"{payRsp.GetValue("return_msg")},{payRsp.GetValue("err_code_des")}");

        }

        /// <summary>
        /// 退款状态查询
        /// </summary>
        /// <returns></returns>
        public Result<dynamic> JLRefundQuery()
        {
            try
            {
                var conf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<Zlink.Payment.JiaLian.Configs>();
                var rsp = PaymentHelper.RefundQuery(conf, Entity.SerialNo);
                Entity.UpdateTime = DateTime.Now;
                Entity.CallBackRaw = JsonSerializer.Serialize(rsp);
                if (!rsp.ContainsKey("ret_code"))
                {
                    DC.UpdateEntity(Entity);
                    return new Result<dynamic>(ResultCodes.SystemErr, "响应无效");
                }
                if (!rsp["ret_code"].Equals("00"))
                {
                    DC.UpdateEntity(Entity);
                    return new Result<dynamic>(ResultCodes.StateError, $"{rsp["ret_code"]},{rsp["ret_msg"]}");

                }
                if (rsp["status"].Equals("R", StringComparison.InvariantCultureIgnoreCase))
                {
                    //成功的
                    Entity.PayedTime = DateTime.Now;
                    Entity.Success = true;
                    Entity.TradeNo = rsp["refund_no"];
                }
                DC.UpdateEntity(Entity);
                return new Result<dynamic>() { Data = rsp };
            }
            catch (Exception ex)
            {
                return new Result<dynamic>(ResultCodes.SystemErr, ex.Message);
            }
        }

        /// <summary>
        /// 原生微信退款
        /// </summary>
        /// <param name="paymentLog"></param>
        /// <returns></returns>
        public (bool success, string msg) DoWxRefund(PaymentLog paymentLog)
        {
            var conf = Wtm.ServiceProvider.GetService<IKVConfService>().Get<WechatApp>();
            var conf2 = Wtm.ServiceProvider.GetService<IKVConfService>().Get<Model.Configs.WechatPay>();
            var now = DateTime.Now;
            WxPayConfig config = new WxPayConfig(conf.WxAppid, conf.WxSecret, conf2.WxPayKey, conf2.WxMchId, conf2.WxPaySSLCertPath, conf2.WxPaySSlCertPassword);
            WxPayApi payApi = new WxPayApi(config);
            WxPayData payData = new WxPayData();
            payData.SetValue("transaction_id", paymentLog.TradeNo);
            payData.SetValue("out_refund_no", Entity.SerialNo);
            payData.SetValue("total_fee", decimal.ToInt32(paymentLog.Amount * 100));
            payData.SetValue("refund_fee", decimal.ToInt32(Entity.Amount * 100));
            payData.SetValue("notify_url", $"{ConfigInfo.AppSettings["SiteUrl"]}/api/wxpay/callback");

            WxPayData payRsp = payApi.Refund(payData, 30);
            if (payRsp.GetValue("return_code").ToString().ToUpper() == "SUCCESS")
            {
                var appid = payRsp.GetValue("appid").ToString();
                //支付成功
                if (payRsp.CheckSign(WxPayData.SIGN_TYPE_HMAC_SHA256, conf2.WxPayKey))
                {
                    var succ = payRsp.GetValue("result_code").ToString().ToUpper() == "SUCCESS";
                    var tradeNo = succ ? payRsp.GetValue("refund_id").ToString() : "";
                    Entity.CallBackRaw = JsonSerializer.Serialize(payRsp.GetValues());
                    Entity.PayedTime = DateTime.Now;
                    Entity.Success = succ;
                    Entity.TradeNo = tradeNo;
                    DC.UpdateEntity(Entity);
                    DC.SaveChanges();
                    return (succ, $"{payRsp.GetValue("return_msg")},{payRsp.GetValue("err_code_des")}");
                }
                return (false, $"{payRsp.GetValue("return_msg")},{payRsp.GetValue("err_code_des")} ");
            }
            return (false, $"{payRsp.GetValue("return_msg")},{payRsp.GetValue("err_code_des")}");

        }

        public override void DoEdit(bool updateAllFields = false)
        {
            base.DoEdit(updateAllFields);
        }

        public override void DoDelete()
        {
            base.DoDelete();
        }

        public void PaymentNotify()
        {
            //收到微信支付通知，已经验签好了。
            Entity.Success = true;
            Entity.UpdateTime = DateTime.Now;
            Entity.PayedTime = DateTime.Now;
            DC.UpdateEntity(Entity);
            //todo 去更新实际的支付单
            //if (Entity.LogType == typeof(TicketOrder).FullName)
            //{
            //    var orders = DC.Set<TicketOrder>().Where(x => x.PaymentTransferId == Entity.SerialNo).ToList();
            //    if (orders == null || orders.Count == 0)
            //    {
            //        //todo 无效订单 订单找不到调用退款接口撤销订单，退款给客户。
            //        Entity.Remark = $"{Entity.Remark}\n找不到原始交易,已自动发起退款";

            //        var schedulerFactory = Wtm.ServiceProvider.GetRequiredService<ISchedulerFactory>();
            //        var scheduler = schedulerFactory.GetScheduler().Result;
            //        scheduler.ScheduleJob(JobBuilder.Create<InvalidPaymengLogRefundTask>()
            //          .WithDescription($"付款单{Entity.SerialNo}找不到原始交易,自动发起退款")
            //          .UsingJobData("args", Entity.ID.ToString())
            //          .WithIdentity($"InvalidPaymengLogRefundTask-{Entity.ID}", "付款单相关")
            //          .Build(),
            //          TriggerBuilder.Create()
            //          .WithIdentity($"InvalidPaymengLogRefundTask-{Entity.ID}", "付款单相关")
            //          .StartAt(DateTimeOffset.Now.AddSeconds(10))
            //          .WithSimpleSchedule(x => x.WithRepeatCount(0))
            //          .Build()
            //          );
            //    }
            //    var orderVm = new TicketOrderVM();
            //    orderVm.CopyContext(this);
            //    foreach (var x in orders)
            //    {
            //        orderVm.SetEntity(x);
            //        orderVm.doPay(Entity.TradeNo);
            //    }
            //    DC.SaveChanges();
            //    Task.Run(() =>
            //    {
            //        using (var scope = Wtm.ServiceProvider.CreateScope())
            //        {
            //            try
            //            {
            //                var ticketServices = scope.ServiceProvider.GetServices<ITicketOrderService>().ToList();
            //                orders.ForEach(order => ticketServices.ForEach(x => x.AfterPayed(order)));
            //            }
            //            catch (Exception ex)
            //            {
            //                var logger = scope.ServiceProvider.GetService<ILogger<PaymentLogVM>>();
            //                logger.LogError(ex, ex.Message);
            //            }

            //        }
            //        //var ticketServices = GlobalServices.GetServices<ITicketOrderService>().ToList();
            //        //orders.ForEach(order => ticketServices.ForEach(s => s.AfterPayed(order)));
            //    });
            //}
            //if (Entity.LogType == typeof(ChargeLog).FullName)
            //{
            //    var orders = DC.Set<ChargeLog>().FirstOrDefault(x => x.OrderNo == Entity.SerialNo && x.ID == int.Parse(Entity.TargetId));
            //    if (orders != null)
            //    {
            //        orders.Status = Model.PaymentOrderStatus.Payed;
            //        DC.UpdateProperty(orders, x => x.Status);
            //        DC.SaveChanges();
            //        var vm = Wtm.CreateVM<DealVm>();
            //        var chargeRsp = vm.Charge(orders.OrderNo);
            //        if (chargeRsp.Code != ResultCodes.Success)
            //        {
            //            MSD?.AddModelError("", "充值" + chargeRsp.Msg);
            //            //退款
            //            var schedulerFactory = Wtm.ServiceProvider.GetRequiredService<ISchedulerFactory>();
            //            var scheduler = schedulerFactory.GetScheduler().Result;
            //            if (scheduler != null)
            //            {
            //                AccountChargeFailTask.ScheduleJob(scheduler, orders.OrderNo);
            //            }
            //        }
            //    }
            //}
        }
    }
}
