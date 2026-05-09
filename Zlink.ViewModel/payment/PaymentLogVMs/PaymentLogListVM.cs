
using Zlink.Model.Payment;
using System;


namespace Zlink.ViewModel.payment.PaymentLogVMs
{
    public partial class PaymentLogListVM : BasePagedListVM<PaymentLog_View, PaymentLogSearcher>
    {
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                this.MakeStandardAction("PaymentLog", GridActionStandardTypesEnum.Details, Localizer["Sys.Details"], "payment", dialogWidth: 800),
                this.MakeStandardAction("PaymentLog", GridActionStandardTypesEnum.ExportExcel, Localizer["Sys.Export"], "payment"),
            };
        }


        protected override IEnumerable<IGridColumn<PaymentLog_View>> InitGridHeader()
        {
            return new List<GridColumn<PaymentLog_View>>{
                this.MakeGridHeader(x => x.SerialNo),
                this.MakeGridHeader(x => x.Amount),
                this.MakeGridHeader(x => x.OriginalAmount),
                this.MakeGridHeader(x => x.DiscountAmount),
                this.MakeGridHeader(x => x.Success),
                //this.MakeGridHeader(x => x.TargetId),
                this.MakeGridHeader(x => x.LogType),
                this.MakeGridHeader(x => x.RawReq),
                this.MakeGridHeader(x => x.TradeNo),
                this.MakeGridHeader(x => x.PayedTime),
                //this.MakeGridHeader(x => x.CallBackRaw),
                //this.MakeGridHeader(x => x.ApiName),
                //this.MakeGridHeader(x => x.Remark),
                //this.MakeGridHeader(x => x.Paramters),
                //this.MakeGridHeader(x => x.PaymentMethod),
                this.MakeGridHeaderAction(width: 200)
            };
        }

        public override IOrderedQueryable<PaymentLog_View> GetSearchQuery()
        {
            var query = DC.Set<PaymentLog>()
                .CheckContain(Searcher.SerialNo, x=>x.SerialNo)
                .CheckEqual(Searcher.Success, x=>x.Success)
                .CheckContain(Searcher.LogType, x=>x.LogType)
                .CheckContain(Searcher.TradeNo, x=>x.TradeNo)
                .Select(x => new PaymentLog_View
                {
				    ID = x.ID,
                    SerialNo = x.SerialNo,
                    Amount = x.Amount,
                    OriginalAmount = x.OriginalAmount,
                    DiscountAmount = x.DiscountAmount,
                    Success = x.Success,
                    TargetId = x.TargetId,
                    LogType = x.LogType,
                    //RawReq = x.RawReq,
                    TradeNo = x.TradeNo,
                    PayedTime = x.PayedTime,
                    //CallBackRaw = x.CallBackRaw,
                    ApiName = x.ApiName,
                    Remark = x.Remark,
                    Paramters = x.Paramters,
                    PaymentMethod = x.PaymentMethod,
                    TenantCode = x.TenantCode,
                })
                .OrderBy(x => x.ID);
            return query;
        }

    }

    public class PaymentLog_View : PaymentLog{

    }
}
