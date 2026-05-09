
using Zlink.Model.Company;
using System;


namespace Zlink.ViewModel.Company.CompanyInfoVMs
{
    public partial class CompanyInfoListVM : BasePagedListVM<CompanyInfo_View, CompanyInfoSearcher>
    {
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                this.MakeStandardAction("CompanyInfo", GridActionStandardTypesEnum.Create, Localizer["Sys.Create"],"Company").SetMax(true),
                this.MakeStandardAction("CompanyInfo", GridActionStandardTypesEnum.Edit, Localizer["Sys.Edit"], "Company").SetMax(true),
                this.MakeStandardAction("CompanyInfo", GridActionStandardTypesEnum.Delete, Localizer["Sys.Delete"], "Company").SetMax(true),
                this.MakeStandardAction("CompanyInfo", GridActionStandardTypesEnum.Details, Localizer["Sys.Details"], "Company").SetMax(true),
                this.MakeStandardAction("CompanyInfo", GridActionStandardTypesEnum.BatchEdit, Localizer["Sys.BatchEdit"], "Company").SetMax(true),
                this.MakeStandardAction("CompanyInfo", GridActionStandardTypesEnum.BatchDelete, Localizer["Sys.BatchDelete"], "Company").SetMax(true),
                this.MakeStandardAction("CompanyInfo", GridActionStandardTypesEnum.Import, Localizer["Sys.Import"], "Company", dialogWidth: 800),
                this.MakeStandardAction("CompanyInfo", GridActionStandardTypesEnum.ExportExcel, Localizer["Sys.Export"], "Company"),
            };
        }


        protected override IEnumerable<IGridColumn<CompanyInfo_View>> InitGridHeader()
        {
            return new List<GridColumn<CompanyInfo_View>>{
                this.MakeGridHeader(x => x.Name),
                this.MakeGridHeader(x => x.Address),
                this.MakeGridHeader(x => x.Type),
                this.MakeGridHeaderAction(width: 200)
            };
        }

        public override IOrderedQueryable<CompanyInfo_View> GetSearchQuery()
        {
            var query = DC.Set<CompanyInfo>()
                .CheckContain(Searcher.Name, x=>x.Name)
                .CheckContain(Searcher.Address, x=>x.Address)
                .CheckEqual(Searcher.Type, x=>x.Type)
                .Select(x => new CompanyInfo_View
                {
				    ID = x.ID,
                    Name = x.Name,
                    Address = x.Address,
                    Type = x.Type,
                })
                .OrderBy(x => x.Name);
            return query;
        }

    }

    public class CompanyInfo_View : CompanyInfo{

    }
}
