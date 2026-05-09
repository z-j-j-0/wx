

namespace Zlink.Payment.JiaLian.Response
{
    /// <summary>
    /// 撤销订单(关单)接口
    /// </summary>
    public class OrderCancelResponse:ResponseBase
    {

        [ParamInfo("transaction_id ", "text", "平台订单号")]
        public string transaction_id { get; set; }

        [ParamInfo("out_trade_no", "text", "外部订单号")]
        public string out_trade_no { get; set; }

        [ParamInfo("chn_transaction_id", "text", "渠道订单号")]
        public string chn_transaction_id { get; set; }

        [ParamInfo("ori_out_trade_no", "text", "原外部订单号")]
        public string ori_out_trade_no { get; set; }

        [ParamInfo("order_time", "text", "订单时间")]
        public string order_time { get; set; }

        [ParamInfo("trans_time", "text", "交易时间")]
        public string trans_time { get; set; }

        [ParamInfo("pay_type", "text", "交易类型")]
        public string pay_type { get; set; }
    }
}
