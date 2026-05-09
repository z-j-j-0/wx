
using Zlink.Model.Company;


namespace Zlink.ViewModel.Company.CustomerTableVMs
{
    public partial class CustomerTableBatchVM : BaseBatchVM<CustomerTable, CustomerTable_BatchEdit>
    {
        public CustomerTableBatchVM()
        {
            ListVM = new CustomerTableListVM();
            LinkedVM = new CustomerTable_BatchEdit();
        }

    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class CustomerTable_BatchEdit : BaseVM
    {

        protected override void InitVM()
        {
        }

    }

}
