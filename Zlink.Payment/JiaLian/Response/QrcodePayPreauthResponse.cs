
namespace Zlink.Payment.JiaLian.Response
{
    /// <summary>
    /// 扫码预授权返回参数
    /// </summary>
    public class QrcodePayPreauthResponse:ResponseBase
    {

        [ParamInfo("term_no", "text", "终端号")]
        public string term_no { get; set; }

        [ParamInfo("device_info", "text", "终端设备号")]
        public string device_info { get; set; }

        [ParamInfo("transaction_id ", "text", "平台订单号")]
        public string transaction_id { get; set; }

        [ParamInfo("out_trade_no", "text", "外部订单号")]
        public string out_trade_no { get; set; }

        [ParamInfo("total_fee", "text", "交易金额")]
        public string total_fee { get; set; }

        [ParamInfo("code_url", "text", "二维码地址")]
        public string code_url { get; set; }

        [ParamInfo("order_time", "text", "订单时间")]
        public string order_time { get; set; }

        [ParamInfo("pay_type", "text", "交易类型")]
        public string pay_type { get; set; }

        [ParamInfo("trans_time", "text", "交易时间")]
        public string trans_time { get; set; }

        [ParamInfo("guarantee_auth_code", "text", "授权码")]
        public string guarantee_auth_code { get; set; }
    }
}