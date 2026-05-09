
using Zlink.Model.Accounts;
using System;
using WalkingTec.Mvvm.Core;


namespace Zlink.ViewModel.account.OauthVMs
{
    public partial class OauthListVM : BasePagedListVM<Oauth_View, OauthSearcher>
    {
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                this.MakeStandardAction("Oauth", GridActionStandardTypesEnum.Delete, Localizer["Sys.Delete"], "account", dialogWidth: 800),
                this.MakeStandardAction("Oauth", GridActionStandardTypesEnum.ExportExcel, Localizer["Sys.Export"], "account"),
            };
        }


        protected override IEnumerable<IGridColumn<Oauth_View>> InitGridHeader()
        {
            return new List<GridColumn<Oauth_View>>{
                this.MakeGridHeader(x => x.Source),
                this.MakeGridHeader(x => x.OpenId),
                this.MakeGridHeader(x => x.UserName),
                this.MakeGridHeader(x => x.Params),
                this.MakeGridHeaderAction(width: 200)
            };
        }

        public override IOrderedQueryable<Oauth_View> GetSearchQuery()
        {
            var query = DC.Set<Oauth>()
                .CheckContain(Searcher.Source, x=>x.Source)
                .Select(x => new Oauth_View
                {
				    ID = x.ID,
                    Source = x.Source,
                    OpenId = x.OpenId,
                    UserName = x.TargetUser.Name,
                    Params = x.Params,
                    TenantCode = x.TenantCode,
                })
                .OrderBy(x => x.ID);
            return query;
        }

    }

    public class Oauth_View : Oauth{
        [Display(Name = "_Admin.Name")]
        public String UserName { get; set; }

    }
}
