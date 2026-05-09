using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Zlink.Payment.JiaLian
{
    public class Configs
    {
        [Display(Name ="商户号")]
        public string MerchNo { get; set; }

        [Display(Name = "机构号")]
        public string OrgCode { get; set; } = "50336371";

        [Display(Name = "私钥")]
        public string PriveteKeyPath { get; set; } = "MIICdwIBADANBgkqhkiG9w0BAQEFAASCAmEwggJdAgEAAoGBALIMsKfdoxFqKhOKUzoEgA3E9U7dL1Lw8qJ7g+lcWhvPPRqdfxYjQabYFkmSiphYRhu0ouKnJRkrBV2MY0+5TZcj5Zna4iaA5Z3rCvuCA596GW+eTN28ep7PQgCNzUFEy6N9DSrTyoPKr7XNdSF/y8/QJTiTSKSs72q4FtgzbSefAgMBAAECgYBnq2nko/FBv432SLFC88HXwpmOrMzUP0UXhFF/O+2fiaArcg7ARhEA44q+lduq7qMLmLbKv8WjDOCX4pkkn2FkKNXVIGMe+bxA78zPKxsNLF2/NPsgKVhXF4OC5TTWmHbseJ+TExEoTuFMEX4ow43xDbvZDdS53xm6XJJNeS4AqQJBAOh4KnP8LIVOqPNIbJ7RhrkVfFXvQIktpw2G1SOGvka7Beh0YF7bmRE9FH506VZ8SjaVmZmxQgiDsz6PCXgy9/0CQQDEEmCUrx3O/rQbZ8gwCw51vKHaewEViYSrNKtd4SFMGsQvjkRNyvEjQtt35WA4q0KfJLRpYY5fByYslUkAjyrLAkEAux5+jX2eGG+IbssNI4lj9/bjbgh22fR1Ut4FEeOTpTtFNib2q2P3gXi41lEkwQiqc+VXDe8wR8o6rVBVPvtHwQJBAIg9RMLLk2jbboaEbIOFizygH87SHYS7k2XrKRAIeLyK9LsenbN4Smn38Mu0pFF8HsS6GmoHEYhSTWI5MQqkcFUCQG+ugkhWr/QwyUGUiiYUBfIWpEMou+v9OJ1It5dLcqTZV6BMncsNGodG1wU3fBOfgCH8YfYpaUEbV6pszZDEgBk=";
        [Display(Name = "公钥")]
        public string PublicKeyPath { get; set; } = "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCbObBX9egO03D2hjz1kI6FDGEaU0+RIAXbRP0D+i/B8U6lZKMpivgxm/m1O3PSE2xmmqhRzRb6wx7sfh0Y0vtITIprUEmwJ4xtMuavgD0cHl1wkEDQ/y4QCnAHbbjbuDKdMhYAjdRPtcT1Vj9xq3xZqURYFqfN32vsUZzGVM1p7wIDAQAB";
        [Display(Name = "支付地址")]
        public string PostUrl { get; set; } = "https://openapi.jlpay.com/qrcode/trans/unified/order";
        /// <summary>
        /// 多个目录用","分割
        /// </summary>
        [Display(Name = "JSAPI授权目录")]
        public string JSApiPath { get; set; }
        /// <summary>
        /// 修改过后将重新发起授权
        /// </summary>
        [Display(Name = "目录授权状态")]
        public string PathAuthStatus { get; set; } = "0";
        [Display(Name = "绑定支付目录Url")]
        public string JLJsApiPathAuth { get; set; } = "https://openapi.jlpay.com/qrcode/trans/merchant/auth";
        [Display(Name = "订单查询URl")]
        public string PostQueryUrl { get; set; } = "https://openapi.jlpay.com/qrcode/trans/query";
        [Display(Name = "退款查询Url")]
        public string RefundQueryUrl { get; set; } = "https://openapi.jlpay.com/qrcode/trans/refund/query";
        [Display(Name = "退款Url")]
        public string RefundUrl { get; set; } = "https://openapi.jlpay.com/qrcode/trans/refund/order";
        public string ClientAddQrDeviceUrl { get; set; } = " https://openapi.jlpay.com/access/merch/clientAddQrDevice";
        /// <summary>
        /// 默认商户入网地址的行政县区代码 详细参见：附录-地区码列表
        /// </summary>
        [Display(Name = "县区代码")]
        public string AreaCode { get; set; }
        /// <summary>
        /// 设备装机详细地址 默认商户的入网详细地址，必须填写
        /// </summary>
        [Display(Name = "装机地址")]
        public string DetAddress { get; set; }
        /// <summary>
        /// 商户协议编号
        /// </summary>
        public string ClientProtocolId { get; set; }
        /// <summary>
        /// 设备终端号
        /// </summary>
        public string TermNo { get; set; }
        /// <summary>
        /// 机身号
        /// </summary>
        public string DeviceNo { get; set; }

    }
}
