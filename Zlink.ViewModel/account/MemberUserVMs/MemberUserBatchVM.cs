
using Zlink.Model.Accounts;


namespace Zlink.ViewModel.account.MemberUserVMs
{
    public partial class MemberUserBatchVM : BaseBatchVM<MemberUser, MemberUser_BatchEdit>
    {
        public MemberUserBatchVM()
        {
            ListVM = new MemberUserListVM();
            LinkedVM = new MemberUser_BatchEdit();
        }

    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class MemberUser_BatchEdit : BaseVM
    {

        protected override void InitVM()
        {
        }

    }

}
