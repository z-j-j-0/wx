
using Zlink.Model.Accounts;
using WalkingTec.Mvvm.Core;


namespace Zlink.ViewModel.account.MemberUserVMs
{
    public partial class MemberUserVM : BaseCRUDVM<MemberUser>
    {

        public MemberUserVM()
        {
        }

        protected override void InitVM()
        {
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
