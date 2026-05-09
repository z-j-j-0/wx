
using Zlink.Model.Company;


namespace Zlink.ViewModel.Company.VisitsTableVMs
{
    public partial class VisitsTableBatchVM : BaseBatchVM<VisitsTable, VisitsTable_BatchEdit>
    {
        public VisitsTableBatchVM()
        {
            ListVM = new VisitsTableListVM();
            LinkedVM = new VisitsTable_BatchEdit();
        }

    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class VisitsTable_BatchEdit : BaseVM
    {

        protected override void InitVM()
        {
        }

    }

}
