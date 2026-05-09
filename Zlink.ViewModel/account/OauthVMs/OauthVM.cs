
using Zlink.Model.Accounts;
using WalkingTec.Mvvm.Core;


namespace Zlink.ViewModel.account.OauthVMs
{
    public partial class OauthVM : BaseCRUDVM<Oauth>
    {
        public List<ComboSelectListItem> AllTargetUsers { get; set; }

        public OauthVM()
        {
            SetInclude(x => x.TargetUser);
        }

        protected override void InitVM()
        {
            AllTargetUsers = DC.Set<FrameworkUserBase>().GetSelectListItems(Wtm, y => y.Name);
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
