
namespace Zlink.Payment.JiaLian.Request
{
    /// <summary>
    /// 预授权查询入参
    /// </summary>
    public class PreauthQueryRequest:RequestBase
    {

        [ParamInfo("out_trade_no", "text", "外部订单号", Required = true)]
        public string out_trade_no { get; set; }


        [ParamInfo("transaction_id", "text", "平台订单号")]
        public string transaction_id { get; set; }
    }
}