namespace Zlink.Payment.JiaLian.Request
{

    /// <summary>
    /// 订单退款接口
    /// </summary>
    public class OrderRefundRequest:RequestBase
    {

        [ParamInfo("out_trade_no", "text", "外部订单号", Required = true)]
        public string out_trade_no { get; set; }

        [ParamInfo("ori_out_trade_no", "text", "原外部订单号")]
        public string ori_out_trade_no { get; set; }

        [ParamInfo("ori_transaction_id", "text", "原平台订单号", Required = true)]
        public string ori_transaction_id { get; set; }

        [ParamInfo("total_fee", "text", "交易金额", Required = true)]
        public string total_fee { get; set; }

        [ParamInfo("remark", "text", "备注")]
        public string remark { get; set; }

        [ParamInfo("mch_create_ip", "text", "终端IP")]
        public string mch_create_ip { get; set; }

        [ParamInfo("longitude", "text", "经度")]
        public string longitude { get; set; }

        [ParamInfo("latitude", "text", "纬度")]
        public string latitude { get; set; }
    }
}
