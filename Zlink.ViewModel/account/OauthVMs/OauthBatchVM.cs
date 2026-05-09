
using Zlink.Model.Accounts;


namespace Zlink.ViewModel.account.OauthVMs
{
    public partial class OauthBatchVM : BaseBatchVM<Oauth, Oauth_BatchEdit>
    {
        public OauthBatchVM()
        {
            ListVM = new OauthListVM();
            LinkedVM = new Oauth_BatchEdit();
        }

    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class Oauth_BatchEdit : BaseVM
    {

        protected override void InitVM()
        {
        }

    }

}
