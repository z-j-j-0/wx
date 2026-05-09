using System;

namespace Zlink.Payment.WechatPay
{
    public class WxPayApi
    {
        private IConfig config;
        public WxPayApi(IConfig config)
        {
            this.config = config;
        }
        /// <summary>
        /// 被扫支付API接口
        /// </summary>
        /// <param name="inputObj"></param>
        /// <param name="timeOut"></param>
        /// <returns></returns>
        public  WxPayData Micropay(WxPayData inputObj,int timeOut = 10)
        {
            string str = "https://api.mch.weixin.qq.com/pay/micropay";
            if (!inputObj.IsSet("body"))
                throw new WxPayException("提交被扫支付API接口中，缺少必填参数body！");
            if (!inputObj.IsSet("out_trade_no"))
                throw new WxPayException("提交被扫支付API接口中，缺少必填参数out_trade_no！");
            if (!inputObj.IsSet("total_fee"))
                throw new WxPayException("提交被扫支付API接口中，缺少必填参数total_fee！");
            if (!inputObj.IsSet("auth_code"))
                throw new WxPayException("提交被扫支付API接口中，缺少必填参数auth_code！");
            inputObj.SetValue("appid", config.GetAppID());
            inputObj.SetValue("mch_id", config.GetMchID());
            inputObj.SetValue("nonce_str", Guid.NewGuid().ToString().Replace("-", ""));
            inputObj.SetValue("sign_type", WxPayData.SIGN_TYPE_HMAC_SHA256);
            inputObj.SetValue("sign", inputObj.MakeSign(WxPayData.SIGN_TYPE_HMAC_SHA256, config.GetKey()));
            string xml1 = inputObj.ToXml();
            DateTime now = DateTime.Now;
            WxPayData.Log("WxPayApi：MicroPay request :" + xml1);
            string xml2 = HttpService.Post(xml1, str, false,config.GetSSlCertPath(),config.GetSSlCertPassword(), timeOut);
            WxPayData.Log("WxPayApi：MicroPay response :" + xml2);
            int timeCost = (int)(DateTime.Now - now).TotalMilliseconds;
            WxPayData inputObj1 = new WxPayData();
            inputObj1.FromXml(xml2);
            ReportCostTime(str, timeCost, inputObj1);
            var err_code = $"{inputObj1.GetValue("err_code")}";
            while(err_code.ToUpper() == "USERPAYING" || err_code.ToUpper() == "SYSTEMERROR")
            {
                WxPayData query = new WxPayData();
                query.SetValue("out_trade_no", inputObj.GetValue("out_trade_no"));
                inputObj1 = OrderQuery(query, 10);
                err_code = $"{inputObj1.GetValue("trade_state")}";
            }
            return inputObj1;
        }
        /// <summary>
        /// 订单查询接口
        /// </summary>
        /// <param name="inputObj"></param>
        /// <param name="timeOut"></param>
        /// <returns></returns>
        public  WxPayData OrderQuery(WxPayData inputObj, int timeOut = 6)
        {
            string str = "https://api.mch.weixin.qq.com/pay/orderquery";
            if (!inputObj.IsSet("out_trade_no") && !inputObj.IsSet("transaction_id"))
                throw new WxPayException("订单查询接口中，out_trade_no、transaction_id至少填一个！");
            inputObj.SetValue("appid", config.GetAppID());
            inputObj.SetValue("mch_id", config.GetMchID());
            inputObj.SetValue("nonce_str", GenerateNonceStr());
            inputObj.SetValue("sign_type", WxPayData.SIGN_TYPE_HMAC_SHA256);
            inputObj.SetValue("sign", inputObj.MakeSign(WxPayData.SIGN_TYPE_HMAC_SHA256, config.GetKey()));
            string xml1 = inputObj.ToXml();
            DateTime now = DateTime.Now;
            WxPayData.Log("WxPayApi：OrderQuery response :" + xml1);
            string xml2 = HttpService.Post(xml1, str, false, config.GetSSlCertPath(), config.GetSSlCertPassword(), timeOut);
            WxPayData.Log("WxPayApi：OrderQuery response :" + xml2);
            int timeCost = (int)(DateTime.Now - now).TotalMilliseconds;
            WxPayData inputObj1 = new WxPayData();
            inputObj1.FromXml(xml2);
            ReportCostTime(str, timeCost, inputObj1);
            return inputObj1;
        }
        /// <summary>
        /// 撤销订单API接口
        /// </summary>
        /// <param name="inputObj"></param>
        /// <param name="timeOut"></param>
        /// <returns></returns>
        public  WxPayData Reverse(WxPayData inputObj, int timeOut = 6)
        {
            string str = "https://api.mch.weixin.qq.com/secapi/pay/reverse";
            if (!inputObj.IsSet("out_trade_no") && !inputObj.IsSet("transaction_id"))
                throw new WxPayException("撤销订单API接口中，参数out_trade_no和transaction_id必须填写一个！");
            inputObj.SetValue("appid", config.GetAppID());
            inputObj.SetValue("mch_id", config.GetMchID());
            inputObj.SetValue("nonce_str", GenerateNonceStr());
            inputObj.SetValue("sign_type", WxPayData.SIGN_TYPE_HMAC_SHA256);
            inputObj.SetValue("sign", inputObj.MakeSign(WxPayData.SIGN_TYPE_HMAC_SHA256, config.GetKey()));
            string xml1 = inputObj.ToXml();
            DateTime now = DateTime.Now;
            WxPayData.Log("WxPayApi：OrderQuery response :" + xml1);
            string xml2 = HttpService.Post(xml1, str, false, config.GetSSlCertPath(), config.GetSSlCertPassword(), timeOut);
            WxPayData.Log("WxPayApi：OrderQuery response :" + xml2);
            int timeCost = (int)(DateTime.Now - now).TotalMilliseconds;
            WxPayData inputObj1 = new WxPayData();
            inputObj1.FromXml(xml2);
            ReportCostTime(str, timeCost, inputObj1);
            return inputObj1;
        }
        /// <summary>
        /// 退款申请接口
        /// </summary>
        /// <param name="inputObj"></param>
        /// <param name="timeOut"></param>
        /// <returns></returns>
        public  WxPayData Refund(WxPayData inputObj, int timeOut = 6)
        {
            string str = "https://api.mch.weixin.qq.com/secapi/pay/refund";
            if (!inputObj.IsSet("out_trade_no") && !inputObj.IsSet("transaction_id"))
                throw new WxPayException("退款申请接口中，out_trade_no、transaction_id至少填一个！");
            if (!inputObj.IsSet("out_refund_no"))
                throw new WxPayException("退款申请接口中，缺少必填参数out_refund_no！");
            if (!inputObj.IsSet("total_fee"))
                throw new WxPayException("退款申请接口中，缺少必填参数total_fee！");
            if (!inputObj.IsSet("refund_fee"))
                throw new WxPayException("退款申请接口中，缺少必填参数refund_fee！");
            //if (!inputObj.IsSet("op_user_id"))
            //    throw new WxPayException("退款申请接口中，缺少必填参数op_user_id！");
            inputObj.SetValue("appid", config.GetAppID());
            inputObj.SetValue("mch_id", config.GetMchID());
            inputObj.SetValue("nonce_str", Guid.NewGuid().ToString().Replace("-", ""));
            inputObj.SetValue("sign_type", WxPayData.SIGN_TYPE_HMAC_SHA256);
            inputObj.SetValue("sign", inputObj.MakeSign(WxPayData.SIGN_TYPE_HMAC_SHA256, config.GetKey()));
            string xml1 = inputObj.ToXml();
            DateTime now = DateTime.Now;
            WxPayData.Log("WxPayApi：Refund response :" + xml1);
            string xml2 = HttpService.Post(xml1, str, true, config.GetSSlCertPath(), config.GetSSlCertPassword(), timeOut);
            WxPayData.Log("WxPayApi：Refund response :" + xml2);
            int timeCost = (int)(DateTime.Now - now).TotalMilliseconds;
            WxPayData inputObj1 = new WxPayData();
            inputObj1.FromXml(xml2);
            ReportCostTime(str, timeCost, inputObj1);
            return inputObj1;
        }
        /// <summary>
        /// 退款查询接口
        /// </summary>
        /// <param name="inputObj"></param>
        /// <param name="timeOut"></param>
        /// <returns></returns>
        public  WxPayData RefundQuery(WxPayData inputObj, int timeOut = 6)
        {
            string str = "https://api.mch.weixin.qq.com/pay/refundquery";
            if (!inputObj.IsSet("out_refund_no") && !inputObj.IsSet("out_trade_no") && (!inputObj.IsSet("transaction_id") && !inputObj.IsSet("refund_id")))
                throw new WxPayException("退款查询接口中，out_refund_no、out_trade_no、transaction_id、refund_id四个参数必填一个！");
            inputObj.SetValue("appid", config.GetAppID());
            inputObj.SetValue("mch_id", config.GetMchID());
            inputObj.SetValue("nonce_str", GenerateNonceStr());
            inputObj.SetValue("sign_type", WxPayData.SIGN_TYPE_HMAC_SHA256);
            inputObj.SetValue("sign", inputObj.MakeSign(WxPayData.SIGN_TYPE_HMAC_SHA256, config.GetKey()));
            string xml1 = inputObj.ToXml();
            DateTime now = DateTime.Now;
            WxPayData.Log("WxPayApi：RefundQuery response :" + xml1);
            string xml2 = HttpService.Post(xml1, str, false, config.GetSSlCertPath(), config.GetSSlCertPassword(), timeOut);
            WxPayData.Log("WxPayApi：RefundQuery response :" + xml2);
            int timeCost = (int)(DateTime.Now - now).TotalMilliseconds;
            WxPayData inputObj1 = new WxPayData();
            inputObj1.FromXml(xml2);
            ReportCostTime(str, timeCost, inputObj1);
            return inputObj1;
        }
        /// <summary>
        /// 对账单接口
        /// </summary>
        /// <param name="inputObj"></param>
        /// <param name="timeOut"></param>
        /// <returns></returns>
        public  WxPayData DownloadBill(WxPayData inputObj, int timeOut = 6)
        {
            string url = "https://api.mch.weixin.qq.com/pay/downloadbill";
            if (!inputObj.IsSet("bill_date"))
                throw new WxPayException("对账单接口中，缺少必填参数bill_date！");
            inputObj.SetValue("appid", config.GetAppID());
            inputObj.SetValue("mch_id", config.GetMchID());
            inputObj.SetValue("nonce_str", GenerateNonceStr());
            inputObj.SetValue("sign_type", WxPayData.SIGN_TYPE_HMAC_SHA256);
            inputObj.SetValue("sign", inputObj.MakeSign(WxPayData.SIGN_TYPE_HMAC_SHA256, config.GetKey()));
            string xml1 = inputObj.ToXml();
            WxPayData.Log("WxPayApi：DownloadBill response :" + xml1);
            string xml2 = HttpService.Post(xml1, url, false, config.GetSSlCertPath(), config.GetSSlCertPassword(), timeOut);
            WxPayData.Log("WxPayApi：DownloadBill response :" + xml2);
            WxPayData wxPayData = new WxPayData();
            if (xml2.Substring(0, 5) == "<xml>")
                wxPayData.FromXml(xml2);
            else
                wxPayData.SetValue("result", xml2);
            return wxPayData;
        }
        /// <summary>
        /// 短链接
        /// </summary>
        /// <param name="inputObj"></param>
        /// <param name="timeOut"></param>
        /// <returns></returns>
        public  WxPayData ShortUrl(WxPayData inputObj, int timeOut = 6)
        {
            string str = "https://api.mch.weixin.qq.com/tools/shorturl";
            if (!inputObj.IsSet("long_url"))
                throw new WxPayException("需要转换的URL，签名用原串，传输需URL encode！");
            inputObj.SetValue("appid", config.GetAppID());
            inputObj.SetValue("mch_id", config.GetMchID());
            inputObj.SetValue("nonce_str", GenerateNonceStr());
            inputObj.SetValue("sign_type", WxPayData.SIGN_TYPE_HMAC_SHA256);
            inputObj.SetValue("sign", inputObj.MakeSign(WxPayData.SIGN_TYPE_HMAC_SHA256, config.GetKey()));
            string xml1 = inputObj.ToXml();
            DateTime now = DateTime.Now;
            WxPayData.Log("WxPayApi：ShortUrl response :" + xml1);
            string xml2 = HttpService.Post(xml1, str, false, config.GetSSlCertPath(), config.GetSSlCertPassword(), timeOut);
            WxPayData.Log("WxPayApi：ShortUrl response :" + xml2);
            int timeCost = (int)(DateTime.Now - now).TotalMilliseconds;
            WxPayData inputObj1 = new WxPayData();
            inputObj1.FromXml(xml2);
            ReportCostTime(str, timeCost, inputObj1);
            return inputObj1;
        }
        /// <summary>
        /// 统一支付接口
        /// </summary>
        /// <param name="inputObj"></param>
        /// <param name="timeOut"></param>
        /// <returns></returns>
        public  WxPayData UnifiedOrder(WxPayData inputObj, int timeOut = 6)
        {
            string str = "https://api.mch.weixin.qq.com/pay/unifiedorder";
            if (!inputObj.IsSet("out_trade_no"))
                throw new WxPayException("缺少统一支付接口必填参数out_trade_no！");
            if (!inputObj.IsSet("body"))
                throw new WxPayException("缺少统一支付接口必填参数body！");
            if (!inputObj.IsSet("total_fee"))
                throw new WxPayException("缺少统一支付接口必填参数total_fee！");
            if (!inputObj.IsSet("trade_type"))
                throw new WxPayException("缺少统一支付接口必填参数trade_type！");
            if (inputObj.GetValue("trade_type").ToString() == "JSAPI" && !inputObj.IsSet("openid"))
                throw new WxPayException("统一支付接口中，缺少必填参数openid！trade_type为JSAPI时，openid为必填参数！");
            if (inputObj.GetValue("trade_type").ToString() == "NATIVE" && !inputObj.IsSet("product_id"))
                throw new WxPayException("统一支付接口中，缺少必填参数product_id！trade_type为JSAPI时，product_id为必填参数！");
            inputObj.SetValue("appid", config.GetAppID());
            inputObj.SetValue("mch_id", config.GetMchID());
            inputObj.SetValue("nonce_str", GenerateNonceStr());
            inputObj.SetValue("sign_type", WxPayData.SIGN_TYPE_HMAC_SHA256);
            inputObj.SetValue("sign", inputObj.MakeSign(WxPayData.SIGN_TYPE_HMAC_SHA256, config.GetKey()));
            string xml1 = inputObj.ToXml();
            DateTime now = DateTime.Now;
            WxPayData.Log("WxPayApi：OrderQuery response :" + xml1);
            string xml2 = HttpService.Post(xml1, str, false, config.GetSSlCertPath(), config.GetSSlCertPassword(), timeOut);
            WxPayData.Log("WxPayApi：OrderQuery response :" + xml2);
            int timeCost = (int)(DateTime.Now - now).TotalMilliseconds;
            WxPayData inputObj1 = new WxPayData();
            inputObj1.FromXml(xml2);
            ReportCostTime(str, timeCost, inputObj1);
            return inputObj1;
        }
        /// <summary>
        /// 关闭订单接口
        /// </summary>
        /// <param name="inputObj"></param>
        /// <param name="timeOut"></param>
        /// <returns></returns>
        public  WxPayData CloseOrder(WxPayData inputObj, int timeOut = 6)
        {
            string interface_url = "https://api.mch.weixin.qq.com/pay/closeorder";
            if (!inputObj.IsSet("out_trade_no"))
                throw new WxPayException("关闭订单接口中，out_trade_no必填！");
            inputObj.SetValue("appid", config.GetAppID());
            inputObj.SetValue("mch_id", config.GetMchID());
            inputObj.SetValue("nonce_str", GenerateNonceStr());
            inputObj.SetValue("sign_type", WxPayData.SIGN_TYPE_HMAC_SHA256);
            inputObj.SetValue("sign", inputObj.MakeSign(WxPayData.SIGN_TYPE_HMAC_SHA256, config.GetKey()));
            string xml1 = inputObj.ToXml();
            DateTime now = DateTime.Now;
            string url = interface_url;
            int num = 0;
            int timeout = timeOut;
            string xml2 = HttpService.Post(xml1, url, num != 0, config.GetSSlCertPath(), config.GetSSlCertPassword(), timeout);
            int timeCost = (int)(DateTime.Now - now).TotalMilliseconds;
            WxPayData inputObj1 = new WxPayData();
            inputObj1.FromXml(xml2);
            ReportCostTime(interface_url, timeCost, inputObj1);
            return inputObj1;
        }

        private  void ReportCostTime(string interface_url, int timeCost, WxPayData inputObj)
        {
            if (config.GetReportLevel() == 0 || config.GetReportLevel() == 1 && inputObj.IsSet("return_code") && (inputObj.GetValue("return_code").ToString() == "SUCCESS" && inputObj.IsSet("result_code")) && inputObj.GetValue("result_code").ToString() == "SUCCESS")
                return;
            WxPayData inputObj1 = new WxPayData();
            inputObj1.SetValue("interface_url", interface_url);
            inputObj1.SetValue("execute_time_", timeCost);
            if (inputObj.IsSet("return_code"))
                inputObj1.SetValue("return_code", inputObj.GetValue("return_code"));
            if (inputObj.IsSet("return_msg"))
                inputObj1.SetValue("return_msg", inputObj.GetValue("return_msg"));
            if (inputObj.IsSet("result_code"))
                inputObj1.SetValue("result_code", inputObj.GetValue("result_code"));
            if (inputObj.IsSet("err_code"))
                inputObj1.SetValue("err_code", inputObj.GetValue("err_code"));
            if (inputObj.IsSet("err_code_des"))
                inputObj1.SetValue("err_code_des", inputObj.GetValue("err_code_des"));
            if (inputObj.IsSet("out_trade_no"))
                inputObj1.SetValue("out_trade_no", inputObj.GetValue("out_trade_no"));
            if (inputObj.IsSet("device_info"))
                inputObj1.SetValue("device_info", inputObj.GetValue("device_info"));
            try
            {
                Report(inputObj1, 1);
            }
            catch (WxPayException ex)
            {
            }
        }

        public  WxPayData Report(WxPayData inputObj, int timeOut = 1)
        {
            string url = "https://api.mch.weixin.qq.com/payitil/report";
            if (!inputObj.IsSet("interface_url"))
                throw new WxPayException("接口URL，缺少必填参数interface_url！");
            if (!inputObj.IsSet("return_code"))
                throw new WxPayException("返回状态码，缺少必填参数return_code！");
            if (!inputObj.IsSet("result_code"))
                throw new WxPayException("业务结果，缺少必填参数result_code！");
            if (!inputObj.IsSet("user_ip"))
                throw new WxPayException("访问接口IP，缺少必填参数user_ip！");
            if (!inputObj.IsSet("execute_time_"))
                throw new WxPayException("接口耗时，缺少必填参数execute_time_！");
            inputObj.SetValue("appid", config.GetAppID());
            inputObj.SetValue("mch_id", config.GetMchID());
            inputObj.SetValue("time", DateTime.Now.ToString("yyyyMMddHHmmss"));
            inputObj.SetValue("nonce_str", GenerateNonceStr());
            inputObj.SetValue("sign_type", WxPayData.SIGN_TYPE_HMAC_SHA256);
            inputObj.SetValue("sign", inputObj.MakeSign(WxPayData.SIGN_TYPE_HMAC_SHA256, config.GetKey()));
            string xml1 = inputObj.ToXml();
            WxPayData.Log("WxPayApi Report request : " + xml1);
            string str = HttpService.Post(xml1, url, false, config.GetSSlCertPath(), config.GetSSlCertPassword(), timeOut);
            WxPayData.Log("WxPayApi Report response : " + str);
            WxPayData wxPayData = new WxPayData();
            string xml2 = str;
            wxPayData.FromXml(xml2);
            return wxPayData;
        }

        public  string GenerateOutTradeNo()
        {
            return string.Format("{0}{1}{2}", config.GetMchID(), DateTime.Now.ToString("yyyyMMddHHmmss"), new Random().Next(999));
        }

        public  string GenerateTimeStamp()
        {
            return Convert.ToInt64((DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0)).TotalSeconds).ToString();
        }

        public  string GenerateNonceStr()
        {
            return new RandomGenerator().GetRandomUInt().ToString();
        }
    }
}
