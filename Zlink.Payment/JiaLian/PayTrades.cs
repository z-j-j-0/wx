using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Zlink.Payment.JiaLian
{
    public class PayTrades
    {
        public const string wechatQrCode = "pay.weixin.micropay";
        public const string wechatJsApi = "pay.weixin.jsapi";
        public const string wechatNative = "pay.weixin.native";

        public const string aliPayQrCode = "pay.alipay.micropay";
        public const string alipayJsApi = "pay.alipay.jsapi";
        public const string alipayNative = "pay.alipay.native";

        public const string unionpayQrCode = "pay.unionpay.micropay";
        public const string unionpayNative = "pay.unionpay.native";


        public static string GetTradeName(string tradeCode)
        {
            switch (tradeCode)
            {
                case wechatQrCode: return "微信刷卡";
                case wechatJsApi: return "微信公众号";
                case wechatNative: return "微信扫码";
                case aliPayQrCode: return "支付宝刷卡";
                case alipayJsApi: return "支付宝服务窗";
                case alipayNative: return "支付宝扫码";
                case unionpayQrCode: return "云闪付";
                case unionpayNative: return "银联扫码";
                default:
                    throw new ArgumentException("参数值不在范围内", "tradeCode");
            }
        }
        /// <summary>
        /// 自动识别auth_code 码返回对应tradeType
        /// </summary>
        /// <param name="auth_code"></param>
        /// <returns></returns>
        public static string GetTradeType(string auth_code)
        {
            string[] wechatPrefix = new string[] { "10", "11", "12", "13", "14", "15" };
            string[] alipayPrefix = new string[] { "25", "26", "27", "28", "29", "30" };
            string[] unionPayPrefix = new string[] { "62" };
            string startWith = auth_code.Substring(0, 2);
            if (wechatPrefix.Contains(startWith))
                return PayTrades.wechatQrCode;
            if (alipayPrefix.Contains(startWith))
                return PayTrades.aliPayQrCode;
            if (unionPayPrefix.Contains(startWith))
                return PayTrades.unionpayQrCode;
            return PayTrades.wechatQrCode;
        }
    }
}
