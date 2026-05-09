
using Zlink.Model.Payment;
using System;


namespace Zlink.ViewModel.payment.PaymentLogVMs
{
    public partial class PaymentLogSearcher : BaseSearcher
    {
        [Display(Name = "流水号")]
        public String SerialNo { get; set; }
        [Display(Name = "是否成功")]
        public Boolean? Success { get; set; }
        [Display(Name = "记录类型")]
        public String LogType { get; set; }
        [Display(Name = "交易号")]
        public String TradeNo { get; set; }
        public List<ComboSelectListItem> AllLogTypes { get; set; }
        protected override void InitVM()
        {
            AllLogTypes = DC.Set<PaymentLog>().AsNoTracking().GroupBy(x => x.LogType).Select(x => x.Key).ToList().Select(x => new ComboSelectListItem { Value = x, Text = PaymentLog.GetLogTypeName(x) }).ToList();

        }

    }
}
