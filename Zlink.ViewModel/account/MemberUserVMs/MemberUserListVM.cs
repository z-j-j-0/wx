
using Zlink.Model.Accounts;
using System;
using WalkingTec.Mvvm.Core;


namespace Zlink.ViewModel.account.MemberUserVMs
{
    public partial class MemberUserListVM : BasePagedListVM<MemberUser_View, MemberUserSearcher>
    {
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                this.MakeStandardAction("MemberUser", GridActionStandardTypesEnum.Create, Localizer["Sys.Create"],"account", dialogWidth: 800),
                this.MakeStandardAction("MemberUser", GridActionStandardTypesEnum.Edit, Localizer["Sys.Edit"], "account", dialogWidth: 800),
                this.MakeStandardAction("MemberUser", GridActionStandardTypesEnum.Delete, Localizer["Sys.Delete"], "account", dialogWidth: 800),
                this.MakeStandardAction("MemberUser", GridActionStandardTypesEnum.Details, Localizer["Sys.Details"], "account", dialogWidth: 800),
                this.MakeStandardAction("MemberUser", GridActionStandardTypesEnum.Import, Localizer["Sys.Import"], "account", dialogWidth: 800),
                this.MakeStandardAction("MemberUser", GridActionStandardTypesEnum.ExportExcel, Localizer["Sys.Export"], "account"),
            };
        }


        protected override IEnumerable<IGridColumn<MemberUser_View>> InitGridHeader()
        {
            return new List<GridColumn<MemberUser_View>>{
                this.MakeGridHeader(x => x.Points),
                this.MakeGridHeader(x => x.Balance),
                this.MakeGridHeader(x => x.CommissionAmount),
                this.MakeGridHeader(x => x.GiveBalance),
                this.MakeGridHeader(x => x.PayPassword),
                this.MakeGridHeader(x => x.NickName),
                this.MakeGridHeader(x => x.Src),
                this.MakeGridHeader(x => x.ITCode),
                this.MakeGridHeader(x => x.Password),
                this.MakeGridHeader(x => x.Name),
                this.MakeGridHeader(x => x.IsValid),
                this.MakeGridHeader(x => x.PhotoId).SetFormat(PhotoIdFormat),
                this.MakeGridHeaderAction(width: 200)
            };
        }
        private List<ColumnFormatInfo> PhotoIdFormat(MemberUser_View entity, object val)
        {
            return new List<ColumnFormatInfo>
            {
                ColumnFormatInfo.MakeDownloadButton(ButtonTypesEnum.Button,entity.PhotoId),
                ColumnFormatInfo.MakeViewButton(ButtonTypesEnum.Button,entity.PhotoId,640,480),
            };
        }


        public override IOrderedQueryable<MemberUser_View> GetSearchQuery()
        {
            var query = DC.Set<MemberUser>()
                .CheckContain(Searcher.ITCode, x=>x.ITCode)
                .CheckContain(Searcher.Name, x=>x.Name)
                .Select(x => new MemberUser_View
                {
				    ID = x.ID,
                    Points = x.Points,
                    Balance = x.Balance,
                    CommissionAmount = x.CommissionAmount,
                    GiveBalance = x.GiveBalance,
                    PayPassword = x.PayPassword,
                    NickName = x.NickName,
                    Src = x.Src,
                    ITCode = x.ITCode,
                    Password = x.Password,
                    Name = x.Name,
                    IsValid = x.IsValid,
                    PhotoId = x.PhotoId,
                    TenantCode = x.TenantCode,
                })
                .OrderBy(x => x.ID);
            return query;
        }

    }

    public class MemberUser_View : MemberUser{

    }
}
