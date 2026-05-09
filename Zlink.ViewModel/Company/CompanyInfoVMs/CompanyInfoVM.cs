
using Zlink.Model.Company;
using Zlink.ViewModel.Company.CustomerTableVMs;


namespace Zlink.ViewModel.Company.CompanyInfoVMs
{
    public partial class CompanyInfoVM : BaseCRUDVM<CompanyInfo>
    {
        public CustomerTableListVM CustomerList { get; set; }
        public CompanyInfoVM()
        {
        }

        protected override void InitVM()
        {
            CustomerList = Wtm.CreateVM<CustomerTableListVM>();
            CustomerList.Searcher.CompanyInfoId = Entity.ID;
            CustomerList.ParentId = Entity.ID.ToString();
            CustomerList.DoSearch();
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
