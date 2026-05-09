using Newtonsoft.Json;
using NStandard;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Zlink.Payment.JiaLian
{
    /// <summary>
    /// 这个是旧版的
    /// </summary>
    public class PaymentHelper
    {
        private static object logLock = new object();
        public static void Log(string content)
        {
            Task.Run(() =>
            {
                lock (logLock)
                {
                    try
                    {
                        string str1 = Path.Combine(Directory.GetCurrentDirectory(), "JLPayLogs");
                        if (!Directory.Exists(str1))
                            Directory.CreateDirectory(str1);
                        string path = Path.Combine(str1, DateTime.Now.ToString("yyyMMdd") + ".log");
                        if (!File.Exists(path))
                        {
                            FileStream fileStream = File.Create(path);
                            var bytes = Encoding.UTF8.GetBytes($"{DateTime.Now}:{content}\n");
                            fileStream.Write(bytes);
                            fileStream.Flush();
                            fileStream.Close();
                            fileStream.Dispose();
                        }
                        else
                        {
                            StreamWriter streamWriter = File.AppendText(path);
                            string str2 = content;
                            streamWriter.WriteLine($"{DateTime.Now}:{content}\n");
                            streamWriter.Flush();
                            streamWriter.Close();
                            streamWriter.Dispose();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                    }
                }
            });


        }
        private static string _localIp = null;
        public static string GetLocalIP()
        {
            try
            {
                if (_localIp == null)
                {
                    var hc = new HttpClient();
                    hc.Timeout = TimeSpan.FromSeconds(10);
                    var temp = hc.GetStringAsync("https://www.taobao.com/help/getip.php").Result;
                    var ip = Regex.Match(temp, @"(([01]{0,1}\d{0,1}\d|2[0-4]\d|25[0-5])\.){3}([01]{0,1}\d{0,1}\d|2[0-4]\d|25[0-5])").Value;//Regex.Match(temp, @"\[(?<ip>\d+\.\d+\.\d+\.\d+)]").Groups["ip"].Value;
                    _localIp = !string.IsNullOrEmpty(ip) ? ip : "120.77.11.25";
                }
                return _localIp;


            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                _localIp = "120.77.11.25";
                return _localIp;
            }
        }
        public static Dictionary<string, string> Copy(Dictionary<string, string> dict)
        {
            var rsp = new Dictionary<string, string>();
            var t = dict.ToArray();
            foreach (var item in t)
            {
                rsp.Add(item.Key, item.Value);
            }
            return rsp;
        }
        public static string QueryString(Dictionary<string, string> dict)
           => dict.Select(x => string.IsNullOrWhiteSpace(dict[x.Key]) ? "" : $"{x.Key}={dict[x.Key]}").Join("&");

        public static void WechatAuthPath(Configs configs, string appId)
        {

            string[] paths = configs.JSApiPath.Split(',');
            foreach (var item in paths)
            {
                var pairs = new Dictionary<string, string>
                {
                    { "merch_no", configs.MerchNo },
                    { "org_code", configs.OrgCode },
                    { "nonce_str", DateTime.Now.ToString("yMdHHmmss") },
                    { "jsapi_path", item },
                    { "subscribe_appid", appId }
                };

                var param = Copy(pairs);
                var order = Order(pairs);
                Log("绑定支付目录:" + QueryString(order));
                param.Add("sign", RSAFromPkcs8.sign(QueryString(order), configs.PriveteKeyPath, "utf-8"));

                var pairs2 = new Dictionary<string, string>
                {
                    { "merch_no", configs.MerchNo },
                    { "org_code", configs.OrgCode },
                    { "nonce_str", DateTime.Now.ToString("yMdHHmmss") },
                    { "sub_appid", appId },
                    { "subscribe_appid", appId }
                };
                var param2 = Copy(pairs2);
                var order2 = Order(pairs2);

                param2.Add("sign", RSAFromPkcs8.sign(QueryString(order2), configs.PriveteKeyPath, "utf-8"));

                HttpClient hc = new HttpClient();
                hc.Timeout = new TimeSpan(0, 1, 30);
                //var s = pairs.Select(x => x);
                Log(JsonConvert.SerializeObject(param));
                Log("绑定支付目录appid:" + QueryString(order2));
                Log(JsonConvert.SerializeObject(param2));
                var content = new StringContent(JsonConvert.SerializeObject(param));
                var task = hc.PostAsync(configs.JLJsApiPathAuth, content);
                string json = task.Result.Content.ReadAsStringAsync().Result;

                var content2 = new StringContent(JsonConvert.SerializeObject(param2));
                var task2 = hc.PostAsync(configs.JLJsApiPathAuth, content2);
                string json2 = task2.Result.Content.ReadAsStringAsync().Result;
                Log("绑定支付目录响应：" + json);
                Log("绑定支付目录响应appid：" + json2);
            }


        }

        public static Dictionary<string, string> ClientAddQrDevice(Configs configs)
        {
            try
            {
                //var url = "https://openapi.jlpay.com/access/merch/clientAddQrDevice";
                Log("码付加机请求");
                var pairs = new Dictionary<string, string>
                {
                    { "agentId", configs.OrgCode },
                    { "msgTranCode", "MER009" },
                    { "source", "9" },
                    { "merchNo",configs.MerchNo },
                    { "areaCode", configs.AreaCode },
                    { "detAddress", configs.DetAddress },
                    {"signMethod","02" },
                    { "remark", "新增终端" },
                };
                var param = Copy(pairs);

                var org = $"{pairs["agentId"]}{pairs["source"]}{pairs["merchNo"]}02";
                Log($"待加签串:\n{org}");


                var sign = RSAFromPkcs8.sign256(org, configs.PriveteKeyPath, "utf-8");
                Log($"加密结果:\n{sign}");

                //param.Add("signData", "agentId,source,merchNo,signMethod");
                //param.Add("signMethod", "02");
                //var order = Order(pairs);
                param.Add("signData", sign);

                HttpClient hc = new HttpClient();
                hc.Timeout = new TimeSpan(0, 0, 30);
                //var s = pairs.Select(x => x);


                var content = new StringContent(JsonConvert.SerializeObject(param));
                var task = hc.PostAsync(configs.ClientAddQrDeviceUrl, content);
                string json = task.Result.Content.ReadAsStringAsync().Result;
                Log($"请求url:{configs.ClientAddQrDeviceUrl}\n请求内容：{JsonConvert.SerializeObject(param)}\n响应内容：{json}\n---------");
                var rsp = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
                return rsp;
            }
            catch (Exception ex)
            {
                Log(ex.Message);
                Log(ex.StackTrace);
                return new Dictionary<string, string> {
                    {
                        "ret_code","-1"
                    },
                     {
                        "ret_msg",ex.Message
                    },
                };
            }
        }

        public static Dictionary<string, string> Order(Dictionary<string, string> dict)
        {

            var rsp = new Dictionary<string, string>();
            var t = dict.OrderBy(x => x.Key);
            foreach (var item in t)
            {
                rsp.Add(item.Key, item.Value);
            }
            return rsp;
        }
        /// <summary>
        /// 统一下单，当ret_code=-100 时，表示网络异常，可以根据实际情况来发起冲正或者查询。
        /// </summary>
        /// <param name="configs">接口参数</param>
        /// <param name="pairs">支付的业务参数，不包含商户号 sign</param>
        /// <returns></returns>
        public static Dictionary<string, string> Unified(Configs configs, Dictionary<string, string> pairs)
        {
            try
            {
                Log("统一下单");
                pairs.Add("merch_no", configs.MerchNo);
                pairs.Add("org_code", configs.OrgCode);
                pairs.Add("nonce_str", DateTime.Now.Ticks.ToString());

                if (!string.IsNullOrWhiteSpace(configs.TermNo))
                {
                    pairs.Add("term_no", configs.TermNo);
                }
                if (!string.IsNullOrWhiteSpace(configs.AreaCode))
                {
                    pairs.Add("area_code", configs.AreaCode);
                }

                var param = Copy(pairs);
                var order = Order(pairs);
                Log("request:" + QueryString(order));
                param.Add("sign", RSAFromPkcs8.sign(QueryString(order), configs.PriveteKeyPath, "utf-8"));

                HttpClient hc = new HttpClient();
                hc.Timeout = new TimeSpan(0, 1, 30);
                //var s = pairs.Select(x => x);
                Log(JsonConvert.SerializeObject(param));
                var content = new StringContent(JsonConvert.SerializeObject(param));
                var task = hc.PostAsync(configs.PostUrl, content);
                string json = task.Result.Content.ReadAsStringAsync().Result;
                Log(json);
                var rsp = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
                return rsp;
            }
            catch (HttpRequestException ex)
            {
                //网络异常 应该发起交由上层决定是否要发起冲正
                Log(ex.Message);
                Log(ex.StackTrace);
                var rsp = new Dictionary<string, string>
                {
                    { "ret_code", "-100" },
                    { "ret_msg", ex.Message }
                };
                return rsp;
            }
            catch (Exception ex)
            {
                Log(ex.Message);
                Log(ex.StackTrace);
                var rsp = new Dictionary<string, string>
                {
                    { "ret_code", "-1" },
                    { "ret_msg", ex.Message }
                };
                return rsp;
            }
        }
        /// <summary>
        /// 退款
        /// </summary>
        /// <param name="configs">接口参数</param>
        /// <param name="pairs">支付的业务参数，不包含商户号 sign</param>
        /// <returns></returns>
        public static Dictionary<string, string> Refund(Configs configs, Dictionary<string, string> pairs)
        {
            try
            {
                Log("订单退款请求");
                pairs.Add("merch_no", configs.MerchNo);
                pairs.Add("org_code", configs.OrgCode);
                pairs.Add("refund_time", DateTime.Now.ToString("yyyyMMddHHmmss"));
                pairs.Add("nonce_str", DateTime.Now.Ticks.ToString());
                var param = Copy(pairs);
                var order = Order(pairs);
                param.Add("sign", RSAFromPkcs8.sign(QueryString(order), configs.PriveteKeyPath, "utf-8"));
                Log(JsonConvert.SerializeObject(param));
                var content = new StringContent(JsonConvert.SerializeObject(param));
                HttpClient hc = new HttpClient();
                hc.Timeout = new TimeSpan(0, 1, 30);
                var task = hc.PostAsync(configs.RefundUrl, content);
                string json = task.Result.Content.ReadAsStringAsync().Result;
                Log(json);
                var rsp = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
                return rsp;
            }
            catch (Exception ex)
            {
                Log(ex.Message);
                Log(ex.StackTrace);
                var rsp = new Dictionary<string, string>
                {
                    { "ret_code", "-1" },
                    { "ret_msg", ex.Message }
                };
                return rsp;
            }
        }
        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="configs">接口参数</param>
        /// <param name="pairs">支付的业务参数，不包含商户号 sign</param>
        /// <returns></returns>
        public static Dictionary<string, string> RefundQuery(Configs configs, string outTradeNo)
        {
            try
            {
                Log("订单退款查询");
                var sn = outTradeNo;
                var pairs = new Dictionary<string, string>
                {
                    { "merch_no", configs.MerchNo },
                    { "org_code", configs.OrgCode },
                    { "out_trade_no", sn },
                    { "nonc_str", DateTime.Now.Ticks.ToString() }
                };
                var param = Copy(pairs);
                var order = Order(pairs);
                Log("QueryString:" + QueryString(order));
                param.Add("sign", RSAFromPkcs8.sign(QueryString(order), configs.PriveteKeyPath, "utf-8"));

                HttpClient hc = new HttpClient();
                hc.Timeout = new TimeSpan(0, 1, 30);
                //var s = pairs.Select(x => x);
                Log(JsonConvert.SerializeObject(param));
                var content = new StringContent(JsonConvert.SerializeObject(param));
                var task = hc.PostAsync(configs.RefundQueryUrl, content);
                string json = task.Result.Content.ReadAsStringAsync().Result;
                Log(json);
                var rsp = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
                return rsp;
            }
            catch (Exception ex)
            {
                Log(ex.Message);
                Log(ex.StackTrace);
                var rsp = new Dictionary<string, string>
                {
                    { "ret_code", "-1" },
                    { "ret_msg", "系统无法处理" }
                };
                return rsp;
            }
        }
        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="merchNo"></param>
        /// <param name="outTradeNo"></param>
        /// <returns></returns>
        public static Dictionary<string, string> Query(Configs configs, string outTradeNo)
        {
            try
            {
                Log("订单查询");
                var pairs = new Dictionary<string, string>
                {
                    { "merch_no", configs.MerchNo },
                    { "org_code", configs.OrgCode },
                    { "out_trade_no", outTradeNo },
                    { "nonce_str", DateTime.Now.Ticks.ToString() }
                };
                var param = Copy(pairs);
                var order = Order(pairs);
                Log("QueryString:" + QueryString(order));
                param.Add("sign", RSAFromPkcs8.sign(QueryString(order), configs.PriveteKeyPath, "utf-8"));

                HttpClient hc = new HttpClient();
                hc.Timeout = new TimeSpan(0, 1, 30);
                Console.WriteLine(JsonConvert.SerializeObject(param));
                var content = new StringContent(JsonConvert.SerializeObject(param));
                var task = hc.PostAsync(configs.PostQueryUrl, content);
                string json = task.Result.Content.ReadAsStringAsync().Result;
                var rsp = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);

                return rsp;
            }
            catch (Exception ex)
            {
                Log(ex.Message);
                Log(ex.StackTrace);
                var rsp = new Dictionary<string, string>
                {
                    { "ret_code", "-1" },
                    { "ret_msg", "系统无法处理" }
                };
                return rsp;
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
