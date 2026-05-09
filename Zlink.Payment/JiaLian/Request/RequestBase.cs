using System;
using System.Collections.Generic;
using System.Text;

namespace Zlink.Payment.JiaLian.Request
{
    public class RequestBase
    {
        /// <summary>
        /// 机构号
        /// </summary>
        /// 
        [ParamInfo("org_code", "text", "机构号", Required = true, stringLength = 20)]
        public string org_code { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        [ParamInfo("mch_id", "text", "商户号", Required = true, stringLength = 15)]
        public string mch_id { get; set; }
        /// <summary>
        /// 随机字符串
        /// </summary>
        [ParamInfo("nonce_str", "text", "随机字符串", Required = true, stringLength = 32)]
        public string nonce_str { get; set; }
        /// <summary>
        /// 签名方式
        /// </summary>
        [ParamInfo("sign_type", "text", "签名方式")]
        public string sign_type { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        [ParamInfo("sign", "text", "签名")]
        public string sign { get; set; }
    }
}
