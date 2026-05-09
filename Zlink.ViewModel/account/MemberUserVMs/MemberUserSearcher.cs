
using Zlink.Model.Accounts;
using System;


namespace Zlink.ViewModel.account.MemberUserVMs
{
    public partial class MemberUserSearcher : BaseSearcher
    {
        [Display(Name = "_Admin.Account")]
        public String ITCode { get; set; }
        [Display(Name = "_Admin.Name")]
        public String Name { get; set; }

        protected override void InitVM()
        {
        }

    }
}
