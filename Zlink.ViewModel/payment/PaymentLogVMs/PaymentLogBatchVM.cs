
using Zlink.Model.Payment;


namespace Zlink.ViewModel.payment.PaymentLogVMs
{
    public partial class PaymentLogBatchVM : BaseBatchVM<PaymentLog, PaymentLog_BatchEdit>
    {
        public PaymentLogBatchVM()
        {
            ListVM = new PaymentLogListVM();
            LinkedVM = new PaymentLog_BatchEdit();
        }

    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class PaymentLog_BatchEdit : BaseVM
    {

        protected override void InitVM()
        {
        }

    }

}
