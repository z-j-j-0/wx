using System;
using System.Collections.Generic;
using System.Text;

namespace Zlink.Payment.WechatPay
{
    public interface IConfig
    {
        string GetAppID();

        string GetMchID();

        string GetKey();

        string GetAppSecret();

        string GetSSlCertPath();

        string GetSSlCertPassword();

        string GetProxyUrl();

        int GetReportLevel();

        int GetLogLevel();
    }

}
