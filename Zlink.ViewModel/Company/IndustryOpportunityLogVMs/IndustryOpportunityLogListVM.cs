
using Zlink.Model.Company;
using System;
using NPOI.POIFS.Properties;


namespace Zlink.ViewModel.Company.IndustryOpportunityLogVMs
{
    public partial class IndustryOpportunityLogListVM : BasePagedListVM<IndustryOpportunityLog_View, IndustryOpportunityLogSearcher>
    {
        public int tp { get; set; }
        public string ParentId { get; set; }
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                this.MakeStandardAction("IndustryOpportunityLog", GridActionStandardTypesEnum.Create, Localizer["Sys.Create"],"Company", dialogWidth: 800).SetQueryString($"Type={tp}&ParentId={ParentId}").SetMax(true),
                this.MakeStandardAction("IndustryOpportunityLog", GridActionStandardTypesEnum.Edit, Localizer["Sys.Edit"], "Company", dialogWidth: 800).SetQueryString($"Type={tp}&ParentId={ParentId}").SetMax(true),
                this.MakeStandardAction("IndustryOpportunityLog", GridActionStandardTypesEnum.Delete, Localizer["Sys.Delete"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("IndustryOpportunityLog", GridActionStandardTypesEnum.Details, Localizer["Sys.Details"], "Company", dialogWidth: 800).SetMax(true),
                //this.MakeStandardAction("IndustryOpportunityLog", GridActionStandardTypesEnum.BatchEdit, Localizer["Sys.BatchEdit"], "Company", dialogWidth: 800),
                //this.MakeStandardAction("IndustryOpportunityLog", GridActionStandardTypesEnum.BatchDelete, Localizer["Sys.BatchDelete"], "Company", dialogWidth: 800),
                this.MakeStandardAction("IndustryOpportunityLog", GridActionStandardTypesEnum.Import, Localizer["Sys.Import"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("IndustryOpportunityLog", GridActionStandardTypesEnum.ExportExcel, Localizer["Sys.Export"], "Company"),
            };
        }


        protected override IEnumerable<IGridColumn<IndustryOpportunityLog_View>> InitGridHeader()
        {
            return new List<GridColumn<IndustryOpportunityLog_View>>{
                this.MakeGridHeader(x => x.Name_view).SetWidth(120),
                this.MakeGridHeader(x => x.UserName).SetWidth(120),
                this.MakeGridHeader(x => x.RecordTheme).SetWidth(120),
                this.MakeGridHeader(x => x.RecordTime).SetWidth(120),
                this.MakeGridHeader(x => x.Effect).SetWidth(120),
                this.MakeGridHeader(x => x.FeedBack).SetWidth(120),
                this.MakeGridHeader(x => x.isFlag).SetWidth(120),
                this.MakeGridHeader(x => x.Remark),
                //this.MakeGridHeader(x => x.UpdateBy),
                //this.MakeGridHeader(x => x.UpdateTime),
                this.MakeGridHeaderAction(width: 200)
            };
        }

        public override IOrderedQueryable<IndustryOpportunityLog_View> GetSearchQuery()
        {
            var query = DC.Set<IndustryOpportunityLog>()
                .CheckEqual(Searcher.IndustryOpportunityId, x => x.IndustryOpportunityId)
                .CheckEqual(Searcher.UserId, x => x.UserId)
                .CheckContain(Searcher.RecordTheme, x => x.RecordTheme)
                .CheckEqual(Searcher.RecordTime, x => x.RecordTime)
                .Select(x => new IndustryOpportunityLog_View
                {
				    ID = x.ID,
                    RecordTheme = x.RecordTheme,
                    RecordTime = x.RecordTime,
                    UserName = x.User.Name,
                    Effect = x.Effect,
                    FeedBack = x.FeedBack,
                    Name_view = x.IndustryOpportunity.Name,
                    CreateBy = x.CreateBy,
                    CreateTime = x.CreateTime,
                    UpdateBy = x.UpdateBy,
                    UpdateTime = x.UpdateTime,
                    Remark = x.Remark,
                    isFlag = x.isFlag,
                })
                .OrderByDescending(x => x.CreateTime);
            return query;
        }

    }

    public class IndustryOpportunityLog_View : IndustryOpportunityLog{
        /// <summary>
        /// 所属名称
        /// </summary>
        [Display(Name = "所属名称")]
        public string Name_view { get; set; }
        /// <summary>
        /// 推进人
        /// </summary>
        [Display(Name = "推进人")]
        public string UserName { get; set; }
    }
}
