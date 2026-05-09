using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Zlink.Payment.JiaLian.Request
{
    /// <summary>
    /// 撤销订单(关单)接口
    /// </summary>
    public class OrderCancelRequest:RequestBase
    {

        [ParamInfo("out_trade_no", "text", "商户订单号", Required = true)]
        public string out_trade_no { get; set; }

        [ParamInfo("ori_out_trade_no", "text", "原外部订单号")]
        public string ori_out_trade_no { get; set; }

        [ParamInfo("ori_transaction_id", "text", "原平台订单号")]
        public string ori_transaction_id { get; set; }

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
