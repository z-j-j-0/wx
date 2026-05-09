using System;
using System.Collections.Generic;
using System.Text;

namespace Zlink.Payment.WechatPay
{
    public class WxPayException : Exception
    {
        public WxPayException(string msg)
          : base(msg)
        {
        }
    }
}
