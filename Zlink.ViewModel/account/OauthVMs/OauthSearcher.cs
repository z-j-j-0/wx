
using Zlink.Model.Accounts;
using System;


namespace Zlink.ViewModel.account.OauthVMs
{
    public partial class OauthSearcher : BaseSearcher
    {
        [Display(Name = "来源")]
        public String Source { get; set; }

        protected override void InitVM()
        {
        }

    }
}
