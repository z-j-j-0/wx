
using Zlink.Model.Company;
using Zlink.Model.Account;
using System;
using NPOI.SS.Formula.Functions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;


namespace Zlink.ViewModel.Company.VisitsTableVMs
{
    public partial class VisitsTableListVM : BasePagedListVM<VisitsTable_View, VisitsTableSearcher>
    {
        /// <summary>
        /// 父表id
        /// </summary>
        public string ParentId { get; set; }
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                this.MakeStandardAction("VisitsTable", GridActionStandardTypesEnum.Create, Localizer["Sys.Create"],"Company", dialogWidth: 800).SetMax(true).SetQueryString($"ParentId={ParentId}"),
                this.MakeStandardAction("VisitsTable", GridActionStandardTypesEnum.Edit, Localizer["Sys.Edit"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("VisitsTable", GridActionStandardTypesEnum.Delete, Localizer["Sys.Delete"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("VisitsTable", GridActionStandardTypesEnum.Details, Localizer["Sys.Details"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("VisitsTable", GridActionStandardTypesEnum.BatchEdit, Localizer["Sys.BatchEdit"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("VisitsTable", GridActionStandardTypesEnum.BatchDelete, Localizer["Sys.BatchDelete"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("VisitsTable", GridActionStandardTypesEnum.Import, Localizer["Sys.Import"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("VisitsTable", GridActionStandardTypesEnum.ExportExcel, Localizer["Sys.Export"], "Company"),
            };
        }


        protected override IEnumerable<IGridColumn<VisitsTable_View>> InitGridHeader()
        {
            if (SearcherMode == ListVMSearchModeEnum.Custom5)
            {
                return new List<GridColumn<VisitsTable_View>>{
                this.MakeGridHeader(x => x.Name_view).SetWidth(120),
                this.MakeGridHeader(x => x.Name_view2).SetWidth(120),
                this.MakeGridHeader(x => x.VisitDate).SetWidth(120),
                this.MakeGridHeader(x => x.Address).SetWidth(120),
                this.MakeGridHeader(x => x.Visit_Theme),
                //this.MakeGridHeader(x => x.Name_view3).SetWidth(120),
                //this.MakeGridHeader(x => x.Actual_VisitDate).SetWidth(120),
                //this.MakeGridHeader(x => x.FeedBack).SetWidth(120),
                //this.MakeGridHeader(x => x.Next_Visit).SetWidth(120),
                this.MakeGridHeader(x => x.isFlag).SetWidth(120),
                //this.MakeGridHeader(x => x.Remark),
                this.MakeGridHeaderAction(width: 200)
            };
            }
            return new List<GridColumn<VisitsTable_View>>{
                this.MakeGridHeader(x => x.Name_view).SetWidth(120),
                this.MakeGridHeader(x => x.Name_view2).SetWidth(120),
                this.MakeGridHeader(x => x.VisitDate).SetWidth(120),
                this.MakeGridHeader(x => x.Address).SetWidth(120),
                this.MakeGridHeader(x => x.Visit_Theme),
                this.MakeGridHeader(x => x.Name_view3).SetWidth(120),
                this.MakeGridHeader(x => x.Actual_VisitDate).SetWidth(120),
                this.MakeGridHeader(x => x.FeedBack).SetWidth(120),
                this.MakeGridHeader(x => x.Next_Visit).SetWidth(120),
                this.MakeGridHeader(x => x.isFlag).SetWidth(120),
                //this.MakeGridHeader(x => x.Remark),
                this.MakeGridHeaderAction(width: 200)
            };
        }

        public override IOrderedQueryable<VisitsTable_View> GetSearchQuery()
        {
            var q = DC.Set<VisitsTable>()
                .CheckEqual(Searcher.CustomerTableId, x => x.CustomerTableId)
                .CheckBetween(Searcher.VisitDate?.GetStartTime(), Searcher.VisitDate?.GetEndTime(), x => x.VisitDate, includeMax: false)
                .CheckContain(Searcher.Visit_Theme, x => x.Visit_Theme)
                .CheckEqual(Searcher.Actual_UserId, x => x.Actual_UserId)
                .CheckBetween(Searcher.Actual_VisitDate?.GetStartTime(), Searcher.Actual_VisitDate?.GetEndTime(), x => x.Actual_VisitDate, includeMax: false);
            //首页跳转过来的待拜访列表
            if (Searcher.Today != null && Searcher.Today == true)
            {
                q = q.Where(x => DateTime.Now.AddDays(1).Date >= x.VisitDate.Date && DateTime.Now.Date <= x.VisitDate.Date);
            }
                var query = q
                .Select(x => new VisitsTable_View
                {
				    ID = x.ID,
                    Name_view = x.CustomerTable.Name,
                    Name_view2 = x.User.Name,
                    VisitDate = x.VisitDate,
                    Address = x.Address,
                    Visit_Theme = x.Visit_Theme,
                    Name_view3 = x.Actual_User.Name,
                    Actual_VisitDate = x.Actual_VisitDate,
                    FeedBack = x.FeedBack,
                    Next_Visit = x.Next_Visit,
                    Remark = x.Remark,
                    Flang = x.Flang,
                    isFlag = x.isFlag,
                })
                .OrderByDescending(x => x.VisitDate);
            return query;
        }

    }

    public class VisitsTable_View : VisitsTable{
        /// <summary>
        /// 客户
        /// </summary>
        [Display(Name = "客户")]
        public String Name_view { get; set; }
        /// <summary>
        /// 拜访人
        /// </summary>
        [Display(Name = "拜访人")]
        public String Name_view2 { get; set; }
        /// <summary>
        /// 实际拜访人
        /// </summary>
        [Display(Name = "实际拜访人")]
        public String Name_view3 { get; set; }

    }
}
