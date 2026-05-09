
using Zlink.Model.Company;


namespace Zlink.ViewModel.Company.IndustryOpportunityLogVMs
{
    public partial class IndustryOpportunityLogBatchVM : BaseBatchVM<IndustryOpportunityLog, IndustryOpportunityLog_BatchEdit>
    {
        public IndustryOpportunityLogBatchVM()
        {
            ListVM = new IndustryOpportunityLogListVM();
            LinkedVM = new IndustryOpportunityLog_BatchEdit();
        }

    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class IndustryOpportunityLog_BatchEdit : BaseVM
    {

        protected override void InitVM()
        {
        }

    }

}
