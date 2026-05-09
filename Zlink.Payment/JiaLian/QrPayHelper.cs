using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Zlink.Payment.JiaLian.Request;
using Zlink.Payment.JiaLian.Response;

namespace Zlink.Payment.JiaLian
{
    public class QrPayHelper
    {
        private static readonly string SignType = "RSA256";

#if DEBUG
        private static readonly string serverUrl = "https://qrcode-dev.jlpay.com/api/pay/";//测试
#else
        private static readonly string serverUrl = "https://qrcode.jlpay.com/api/pay/";//生产服
#endif

        private static object logLock = new object();
        private static void Log(string content)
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
                        string path = Path.Combine(str1, DateTime.Now.ToString("yMd") + ".log");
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

        public static string GetLocalIP()
        {
            try
            {
                var temp=new HttpClient().GetStringAsync("http://pv.sohu.com/cityjson?ie=utf-8").Result;
                //var webClient = new WebClient();
                //var temp = webClient.DownloadString("http://pv.sohu.com/cityjson?ie=utf-8");
                var ip = Regex.Match(temp, @"(([01]{0,1}\d{0,1}\d|2[0-4]\d|25[0-5])\.){3}([01]{0,1}\d{0,1}\d|2[0-4]\d|25[0-5])").Value;//Regex.Match(temp, @"\[(?<ip>\d+\.\d+\.\d+\.\d+)]").Groups["ip"].Value;
                return !string.IsNullOrEmpty(ip) ? ip : null;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return "";
            }
        }
        private Configs configs;
        public QrPayHelper(Configs conf)
        {
            configs = conf;
        }
        /// <summary>
        /// 排序
        /// </summary>
        /// <param name="requestData">请求参数</param>
        /// <returns></returns>
        private static Dictionary<string, string> sortRequestParams(RequestBase request)
        {
            var requestData = JsonSerializer.Serialize(request);
            var requestDic = JsonSerializer.Deserialize<SortedDictionary<string, string>>(requestData);
            // 排序: 所有字段名按ASCII码从小到大排序为JSON格式待签名串
            SortedDictionary<string, string> requestInfo = new SortedDictionary<string, string>(requestDic);
            Dictionary<string, string> paramForSignDic = new Dictionary<string, string>();
            foreach (KeyValuePair<string, string> pair in requestInfo)
            {
                if (pair.Value != null && pair.Value != "")
                {
                    paramForSignDic.Add(pair.Key, pair.Value);
                }
            }

            return paramForSignDic;
        }
        /// <summary>
        /// 签名
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private  string Signature(string param)
        {
            return RSATool.Sign(param, configs.PriveteKeyPath, "UTF-8");
        }
        private bool Verify(string content, string signData)
        {
            return RSATool.Verify(content, signData, configs.PublicKeyPath, "UTF-8"); ;
        }
        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="responseData">返回参数</param>
        /// <returns></returns>
        public  bool VerifySignature(ResponseBase response)
        {
            var responseData = JsonSerializer.Serialize(response);
            if (string.IsNullOrEmpty(responseData)) return false;
            // 排序
            SortedDictionary<string, string> sortedResponseDataDic = JsonSerializer.Deserialize<SortedDictionary<string, string>>(responseData);
            // 去掉空值
            Dictionary<string, string> paramForSignDic = new Dictionary<string, string>();
            foreach (KeyValuePair<string, string> pair in sortedResponseDataDic)
            {
                if (pair.Value != null && pair.Value != "")
                {
                    paramForSignDic.Add(pair.Key, pair.Value);
                }
            }
            var signRes = sortedResponseDataDic["sign"];
            // 得到去掉sign后的参数
            if (!string.IsNullOrEmpty(signRes))
            {
                paramForSignDic.Remove("sign");
            }
            string signContent = JsonSerializer.Serialize(paramForSignDic);

            // 验证签名
            return Verify(signContent, signRes);
        }
        private Result SendRequest<Result>(RequestBase request,string action) where Result : ResponseBase,new()
        {
            string url = serverUrl + action;
            //做签名处理
            request.sign_type = SignType;
            request.sign = null;
            request.mch_id = configs.MerchNo;
            request.nonce_str = DateTime.Now.Ticks.ToString();
            request.org_code = configs.OrgCode;
            var sortReqParam = sortRequestParams(request);
            string paramForSignJson = JsonSerializer.Serialize(sortReqParam);
          
            // 生成签名
            var requestSign = Signature(paramForSignJson);
            sortReqParam.Add("sign", requestSign);
            var reqData = JsonSerializer.Serialize(sortReqParam);
            Log($"{action} request:{reqData}");
            try
            {
                var req = new HttpClient();
                req.Timeout = TimeSpan.FromSeconds(30);
                var rsp = req.PostAsync(url, new StringContent(System.Text.Json.JsonSerializer.Serialize(reqData), Encoding.UTF8, "application/json")).Result;
                var result = rsp.Content.ReadAsStringAsync().Result;
                return JsonSerializer.Deserialize<Result>(result);
            }
            catch (Exception ex)
            {
                Log($"{action} error:{ex.Message}");
                return ResponseBase.ResponseError<Result>(ex.Message);
            }
        }
        #region 业务操作
        /// <summary>
        /// 付款码支付
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MicroPayResponse MicroPay(MicroPayRequest request)
        {
            return SendRequest<MicroPayResponse>(request, "microPay");
        }
        /// <summary>
        /// 付款码预授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MicroPayPreauthResponse MicroPayPreauth(MicroPayPreauthRequest request)
        {
            return SendRequest<MicroPayPreauthResponse>(request, "micropaypreauth");

        }
        /// <summary>
        /// 公众号小程序支付下单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public OfficialPayResponse OfficialPay(OfficialPayRequest request)
        {
            return SendRequest<OfficialPayResponse>(request, "officialPay");
        }
        /// <summary>
        /// 撤销订单 （关单）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public OrderCancelResponse OrderCancel(OrderCancelRequest request)
        {
            return SendRequest<OrderCancelResponse>(request, "cancel");
        }
        /// <summary>
        /// 订单退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public OrderRefundResponse OrderRefund(OrderRefundRequest request)
        {
            return SendRequest<OrderRefundResponse>(request, "refund");
        }
        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public OrderStatusQueryResponse OrderStatusQuery(OrderStatusQueryRequest request)
        {
            return SendRequest<OrderStatusQueryResponse>(request, "chnquery");
        }
        /// <summary>
        /// 预授权订单 （关单）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PreauthCloseResponse PreauthClose(PreauthCloseRequest request)
        {
            return SendRequest<PreauthCloseResponse>(request, "preauthclose");
        }
        /// <summary>
        /// 预授权完成
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PreauthCompleteResponse PreauthComplete(PreauthCompleteRequest request)
        {
            return SendRequest<PreauthCompleteResponse>(request, "preauthcomplete");

        }
        /// <summary>
        /// 预授权查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PreauthQueryResponse PreauthQuery(PreauthQueryRequest request)
        {
            return SendRequest<PreauthQueryResponse>(request, "preauthquery");
        }
        /// <summary>
        /// 预授权撤销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PreauthRevokeResponse PreauthRevoke(PreauthRevokeRequest request)
        {
            return SendRequest<PreauthRevokeResponse>(request, "preauthrevoke");
        }
        /// <summary>
        /// 扫码支付
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public QrcodePayResponse QrcodePay(QrcodePayRequest request)
        {
            return SendRequest<QrcodePayResponse>(request, "qrcodepay");
        }
        /// <summary>
        /// 扫码预授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public QrcodePayPreauthResponse QrcodePayPreauth(QrcodePayPreauthRequest request)
        {
            return SendRequest<QrcodePayPreauthResponse>(request, "qrcodepaypreauth");
        }
        /// <summary>
        /// 银联行业码支付
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UnionPayResponse UnionPay(UnionPayRequest request)
        {
            return SendRequest<UnionPayResponse>(request, "unionjspay");
        }
        /// <summary>
        /// 支付宝服务窗、小程序发起支付
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public WapH5PayResponse WapH5Pay(WapH5PayRequest request)
        {
            return SendRequest<WapH5PayResponse>(request, "waph5pay");
        }
        #endregion
    }
}
