using Zlink.Payment.WechatPay;

namespace Zlink.ViewModel.Helpers
{
    public class WxPayConfig : IConfig
    {
        private string appId, appSecret, key, mchId, sslCertPath, sslCertPwd;
        public WxPayConfig(string appId, string appSecret, string key, string mchId, string sslCertPath, string sslCertPwd)
        {
            this.appId = appId;
            this.appSecret = appSecret;
            this.key = key;
            this.mchId = mchId;
            this.sslCertPath = sslCertPath;
            this.sslCertPwd = sslCertPwd;

        }
        public string GetAppID()
        {
            return appId;
        }

        public string GetAppSecret()
        {
            return appSecret;
        }

        public string GetKey()
        {
            return key;
        }

        public int GetLogLevel()
        {
            return 0;
        }

        public string GetMchID()
        {
            return mchId;
        }

        public string GetProxyUrl()
        {
            return "";
        }

        public int GetReportLevel()
        {
            return 0;
        }

        public string GetSSlCertPassword()
        {
            return sslCertPwd;
        }

        public string GetSSlCertPath()
        {
            return sslCertPath;
        }
    }
}
