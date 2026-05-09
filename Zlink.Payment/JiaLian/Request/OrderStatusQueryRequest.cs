namespace Zlink.Payment.JiaLian.Request
{
    /// <summary>
    /// 订单查询接口
    /// </summary>
    public class OrderStatusQueryRequest:RequestBase
    {

        [ParamInfo("out_trade_no", "text", "商户订单号", Required = true)]
        public string out_trade_no { get; set; }


        [ParamInfo("transaction_id", "text", "平台订单号")]
        public string transaction_id { get; set; }
    }
}
