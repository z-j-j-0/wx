namespace Zlink.Payment.JiaLian.Request
{
    /// <summary>
    /// 预授权完成入参
    /// </summary>
    public class PreauthCompleteRequest:RequestBase
    {

        /// <summary>
        /// 终端号
        /// </summary>
        [ParamInfo("term_no", "text", "终端号", stringLength = 8)]
        public string term_no { get; set; }

        ///// <summary>
        ///// 交易类型
        ///// </summary>
        [ParamInfo("pay_type", "text", "交易类型", Required = true,stringLength = 10)]
        public string pay_type { get; set; }
        
        /// <summary>
        /// 外部订单号
        /// </summary>
        [ParamInfo("out_trade_no", "text", "外部订单号", Required = true, stringLength = 32)]
        public string out_trade_no { get; set; }

         /// <summary>
        /// 原外部订单号
        /// </summary>
        [ParamInfo("ori_out_trade_no", "text", "原外部订单号", Required = true, stringLength = 32)]
        public string ori_out_trade_no { get; set; }

        /// <summary>
        /// 原平台订单号
        /// </summary>
        [ParamInfo("ori_transaction_id", "text", "原平台订单号", Required = true, stringLength = 32)]
        public string ori_transaction_id { get; set; }

        /// <summary>
        /// 预授权完成金额,单位为分
        /// </summary>
        [ParamInfo("total_fee", "text", "预授权完成金额", Required = true, stringLength = 15)]
        public string total_fee { get; set; }

        /// <summary>
        /// 原预授权交易返回的授权码
        /// </summary>
        [ParamInfo("guarantee_auth_code", "text", "授权码", Required = true, stringLength = 32)]
        public string guarantee_auth_code { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [ParamInfo("remark", "text", "备注")]
        public string remark { get; set; }

        /// <summary>
        /// 终端设备号
        /// </summary>
        [ParamInfo("device_info", "text", "终端设备号")]
        public string device_info { get; set; }

        /// <summary>
        /// 终端IP
        /// </summary>
        [ParamInfo("mch_create_ip", "text", "终端IP", Required = true, stringLength = 15)]
        public string mch_create_ip { get; set; }

        /// <summary>
        /// 交易地址
        /// </summary>
        [ParamInfo("trans_address", "text", "交易地址", stringLength = 256)]
        public string trans_address { get; set; }

        /// <summary>
        /// 交易地区码
        /// </summary>
        [ParamInfo("area_code", "text", "交易地区码")]
        public string area_code { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        [ParamInfo("longitude", "text", "经度")]
        public string longitude { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        [ParamInfo("latitude", "text", "纬度")]
        public string latitude { get; set; }
    }
}