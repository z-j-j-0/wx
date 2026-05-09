using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;

namespace Zlink.Payment.WechatPay
{
    public class HttpService
    {
      //  private static string USER_AGENT = string.Format("WXPaySDK/{3} ({0}) .net/{1} {2}", new object[4]
      //  {
      //(object) Environment.OSVersion(),
      //(object) Environment.Version,
      //(object) WxPayConfig.GetConfig().GetMchID(),
      //(object) typeof (HttpService).get_Assembly().GetName().get_Version()
      //  });
        private static string USER_AGENT = $"WXPaySDK/{typeof(HttpService).Assembly.GetName().Version} ({Environment.OSVersion}) .net/{Environment.Version} ";

        public static bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors)
        {
            return true;
        }

        public static string Post(string xml, string url, bool isUseCert,string sslcertPath="",string sslPassword="", int timeout=30)
        {
            GC.Collect();
            string str = "";
            HttpWebRequest httpWebRequest = null;
            HttpWebResponse httpWebResponse = null;
            try
            {
                ServicePointManager.DefaultConnectionLimit = 200;
                if (url.StartsWith("https", StringComparison.OrdinalIgnoreCase))
                    ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(CheckValidationResult);
                httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
                httpWebRequest.UserAgent = USER_AGENT;
                httpWebRequest.Method = "POST";
                httpWebRequest.Timeout = timeout * 1000;
                httpWebRequest.ContentType = "text/xml";
                byte[] bytes = Encoding.UTF8.GetBytes(xml);
                httpWebRequest.ContentLength = bytes.Length;
                if (isUseCert)
                {
                    X509Certificate2 x509Certificate2 = new X509Certificate2(sslcertPath, sslPassword);
                    httpWebRequest.ClientCertificates.Add(x509Certificate2);
                    WxPayData.Log("WxPayApi：PostXml used cert");
                }
                Stream requestStream = httpWebRequest.GetRequestStream();
                byte[] numArray = bytes;
                int num = 0;
                int length = bytes.Length;
                requestStream.Write(numArray, num, length);
                requestStream.Close();
                httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.UTF8);
                str = streamReader.ReadToEnd().Trim();
                streamReader.Close();
            }
            catch (ThreadAbortException ex)
            {
                WxPayData.Log("HttpService：Thread - caught ThreadAbortException - resetting.");
                WxPayData.Log("Exception message：" + ex.Message);
                Thread.ResetAbort();
            }
            catch (WebException ex)
            {
                WxPayData.Log("HttpService：" + ex.ToString());
                if (ex.Status == WebExceptionStatus.ProtocolError)
                {
                    WxPayData.Log(string.Format("HttpService：StatusCode : {0}", ((HttpWebResponse)ex.Response).StatusCode));
                    WxPayData.Log("HttpService：StatusDescription : " + ((HttpWebResponse)ex.Response).StatusDescription);
                }
                throw new WxPayException(ex.ToString());
            }
            catch (Exception ex)
            {
                WxPayData.Log("HttpService：" + ex.ToString());
                throw new WxPayException(ex.ToString());
            }
            finally
            {
                if (httpWebResponse != null)
                    httpWebResponse.Close();
                if (httpWebRequest != null)
                    httpWebRequest.Abort();
            }
            return str;
        }

        public static string Get(string url)
        {
            GC.Collect();
            string str = "";
            HttpWebRequest httpWebRequest = null;
            HttpWebResponse httpWebResponse = null;
            try
            {
                ServicePointManager.DefaultConnectionLimit = 200;
                if (url.StartsWith("https", StringComparison.OrdinalIgnoreCase))
                    ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(CheckValidationResult);
                httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
                httpWebRequest.UserAgent = USER_AGENT;
                httpWebRequest.Method = "GET";
                httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.UTF8);
                str = streamReader.ReadToEnd().Trim();
                streamReader.Close();
            }
            catch (ThreadAbortException ex)
            {
                WxPayData.Log("HttpService:Thread - caught ThreadAbortException - resetting.");
                WxPayData.Log("HttpService:Thread - caught ThreadAbortException - resetting.");
                WxPayData.Log("Exception message: " + ex.Message);
                Thread.ResetAbort();
            }
            catch (WebException ex)
            {
                WxPayData.Log("HttpService: " + ex.Message);
                if (ex.Status == WebExceptionStatus.ProtocolError)
                {
                    WxPayData.Log(string.Format("HttpService:StatusCode {0}", ((HttpWebResponse)ex.Response).StatusCode));
                    WxPayData.Log("HttpService:StatusDescription " + ((HttpWebResponse)ex.Response).StatusDescription);
                }
                throw new WxPayException(ex.ToString());
            }
            catch (Exception ex)
            {
                WxPayData.Log("HttpService: " + ex.ToString());
                throw new WxPayException(ex.ToString());
            }
            finally
            {
                if (httpWebResponse != null)
                    httpWebResponse.Close();
                if (httpWebRequest != null)
                    httpWebRequest.Abort();
            }
            return str;
        }
    }
}
