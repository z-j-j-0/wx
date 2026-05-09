
using Zlink.Model.Payment;
using System;


namespace Zlink.ViewModel.payment.PaymentLogVMs
{
    public partial class PaymentLogTemplateVM : BaseTemplateVM
    {
        [Display(Name = "流水号")]
        public ExcelPropety SerialNo_Excel = ExcelPropety.CreateProperty<PaymentLog>(x => x.SerialNo);
        [Display(Name = "交易金额")]
        public ExcelPropety Amount_Excel = ExcelPropety.CreateProperty<PaymentLog>(x => x.Amount);
        [Display(Name = "原始金额")]
        public ExcelPropety OriginalAmount_Excel = ExcelPropety.CreateProperty<PaymentLog>(x => x.OriginalAmount);
        [Display(Name = "优惠金额")]
        public ExcelPropety DiscountAmount_Excel = ExcelPropety.CreateProperty<PaymentLog>(x => x.DiscountAmount);
        [Display(Name = "是否成功")]
        public ExcelPropety Success_Excel = ExcelPropety.CreateProperty<PaymentLog>(x => x.Success);
        [Display(Name = "记录ID")]
        public ExcelPropety TargetId_Excel = ExcelPropety.CreateProperty<PaymentLog>(x => x.TargetId);
        [Display(Name = "记录类型")]
        public ExcelPropety LogType_Excel = ExcelPropety.CreateProperty<PaymentLog>(x => x.LogType);
        [Display(Name = "交易发起的报文")]
        public ExcelPropety RawReq_Excel = ExcelPropety.CreateProperty<PaymentLog>(x => x.RawReq);
        [Display(Name = "交易号")]
        public ExcelPropety TradeNo_Excel = ExcelPropety.CreateProperty<PaymentLog>(x => x.TradeNo);
        [Display(Name = "付款时间")]
        public ExcelPropety PayedTime_Excel = ExcelPropety.CreateProperty<PaymentLog>(x => x.PayedTime);
        [Display(Name = "回调的报文")]
        public ExcelPropety CallBackRaw_Excel = ExcelPropety.CreateProperty<PaymentLog>(x => x.CallBackRaw);
        [Display(Name = "支付接口")]
        public ExcelPropety ApiName_Excel = ExcelPropety.CreateProperty<PaymentLog>(x => x.ApiName);
        [Display(Name = "备注")]
        public ExcelPropety Remark_Excel = ExcelPropety.CreateProperty<PaymentLog>(x => x.Remark);
        [Display(Name = "参数")]
        public ExcelPropety Paramters_Excel = ExcelPropety.CreateProperty<PaymentLog>(x => x.Paramters);
        [Display(Name = "支付渠道")]
        public ExcelPropety PaymentMethod_Excel = ExcelPropety.CreateProperty<PaymentLog>(x => x.PaymentMethod);
        [Display(Name = "租户")]
        public ExcelPropety TenantCode_Excel = ExcelPropety.CreateProperty<PaymentLog>(x => x.TenantCode);

	    protected override void InitVM()
        {
        }

    }

    public class PaymentLogImportVM : BaseImportVM<PaymentLogTemplateVM, PaymentLog>
    {

    }

}
