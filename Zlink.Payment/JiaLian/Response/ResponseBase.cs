using System;
using System.Collections.Generic;
using System.Text;

namespace Zlink.Payment.JiaLian.Response
{
    public class ResponseBase
    {
        public static T RequestError<T>(string msg) where T : ResponseBase,  new()
        {
            return new T
            {
                ret_code = "-90",
                ret_msg = msg
            };
        }
        public static T ResponseError<T>(string msg) where T : ResponseBase, new()
        {
            return new T
            {
                ret_code = "-91",
                ret_msg = msg
            };
        }
        public static T JsonError<T>(string msg) where T : ResponseBase, new()
        {
            return new T
            {
                ret_code = "-92",
                ret_msg = msg
            };
        }
        /// <summary>
        /// -90：请求时候出错，-91：响应出错,-92:解析响应出错 ；其他的参见嘉联支付
        /// </summary>
        [ParamInfo("ret_code", "text", "返回码")]
        public string ret_code { get; set; }

        [ParamInfo("ret_msg", "text", "描述信息")]
        public string ret_msg { get; set; }

        [ParamInfo("sign", "text", "签名")]
        public string sign { get; set; }

        [ParamInfo("status", "text", "状态")]
        public string status { get; set; }

        [ParamInfo("mch_id", "text", "商户号")]
        public string mch_id { get; set; }

        [ParamInfo("org_code", "text", "机构号")]
        public string org_code { get; set; }
    }
}
