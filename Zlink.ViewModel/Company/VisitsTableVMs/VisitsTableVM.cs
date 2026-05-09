
using Zlink.Model.Company;
using Zlink.Model.Account;


namespace Zlink.ViewModel.Company.VisitsTableVMs
{
    public partial class VisitsTableVM : BaseCRUDVM<VisitsTable>
    {
        public List<ComboSelectListItem> AllCustomerTables { get; set; }
        public List<ComboSelectListItem> AllUsers { get; set; }
        public List<ComboSelectListItem> AllActual_Users { get; set; }

        public VisitsTableVM()
        {
            SetInclude(x => x.CustomerTable);
            SetInclude(x => x.User);
            SetInclude(x => x.Actual_User);
        }

        protected override void InitVM()
        {
            AllCustomerTables = DC.Set<CustomerTable>().GetSelectListItems(Wtm, y => y.Name);
            AllUsers = DC.Set<FrameworkUser>().GetSelectListItems(Wtm, y => y.Name);
            AllActual_Users = DC.Set<FrameworkUser>().GetSelectListItems(Wtm, y => y.Name);
        }

        public override void DoAdd()
        {           
            base.DoAdd();
        }

        public override void DoEdit(bool updateAllFields = false)
        {
            base.DoEdit(updateAllFields);
        }

        public override void DoDelete()
        {
            base.DoDelete();
        }
    }
}
