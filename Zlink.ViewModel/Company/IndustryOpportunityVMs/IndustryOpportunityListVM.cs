
using Zlink.Model.Company;
using System;
using Jint.Runtime;
using static System.Runtime.InteropServices.JavaScript.JSType;
using AutoMapper.Execution;
using NStandard;


namespace Zlink.ViewModel.Company.IndustryOpportunityVMs
{
    public partial class IndustryOpportunityListVM : BasePagedListVM<IndustryOpportunity_View, IndustryOpportunitySearcher>
    {
        /// <summary>
        /// 传List传1，获取商务类型的按钮，否则是行业类型的
        /// </summary>
        public int List { get; set; } = 0;
        protected override List<GridAction> InitGridAction()
        {
            if (List == 1)
            {
                //商务
                return new List<GridAction>
                {
                this.MakeStandardAction("BusinessOpportunity", GridActionStandardTypesEnum.Create, Localizer["Sys.Create"],"Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("BusinessOpportunity", GridActionStandardTypesEnum.Edit, Localizer["Sys.Edit"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("BusinessOpportunity", GridActionStandardTypesEnum.Delete, Localizer["Sys.Delete"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("BusinessOpportunity", GridActionStandardTypesEnum.Details, Localizer["Sys.Details"], "Company", dialogWidth: 800,dialogHeight:800).SetMax(true),
                this.MakeStandardAction("BusinessOpportunity", GridActionStandardTypesEnum.BatchEdit, Localizer["Sys.BatchEdit"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("BusinessOpportunity", GridActionStandardTypesEnum.BatchDelete, Localizer["Sys.BatchDelete"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("BusinessOpportunity", GridActionStandardTypesEnum.Import, Localizer["Sys.Import"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("BusinessOpportunity", GridActionStandardTypesEnum.ExportExcel, Localizer["Sys.Export"], "Company"),
                };
            }
            //行业
            return new List<GridAction>
            {
                this.MakeStandardAction("IndustryOpportunity", GridActionStandardTypesEnum.Create, Localizer["Sys.Create"],"Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("IndustryOpportunity", GridActionStandardTypesEnum.Edit, Localizer["Sys.Edit"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("IndustryOpportunity", GridActionStandardTypesEnum.Delete, Localizer["Sys.Delete"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("IndustryOpportunity", GridActionStandardTypesEnum.Details, Localizer["Sys.Details"], "Company", dialogWidth: 800,dialogHeight:800).SetMax(true),
                this.MakeStandardAction("IndustryOpportunity", GridActionStandardTypesEnum.BatchEdit, Localizer["Sys.BatchEdit"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("IndustryOpportunity", GridActionStandardTypesEnum.BatchDelete, Localizer["Sys.BatchDelete"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("IndustryOpportunity", GridActionStandardTypesEnum.Import, Localizer["Sys.Import"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("IndustryOpportunity", GridActionStandardTypesEnum.ExportExcel, Localizer["Sys.Export"], "Company"),
            };
        }


        protected override IEnumerable<IGridColumn<IndustryOpportunity_View>> InitGridHeader()
        {
            return new List<GridColumn<IndustryOpportunity_View>>{
                this.MakeGridHeader(x => x.Name),
                this.MakeGridHeader(x => x.IndustryType),
                this.MakeGridHeader(x => x.Source),
                this.MakeGridHeader(x => x.Type),
                this.MakeGridHeader(x => x.CompanyInfoName),
                this.MakeGridHeader(x => x.CompanyName),
                this.MakeGridHeader(x => x.Phone),
                this.MakeGridHeader(x => x.Members),
                this.MakeGridHeader(x => x.UserName),
                this.MakeGridHeader(x => x.Actual_UserName),
                this.MakeGridHeader(x => x.LastUpdated),
                this.MakeGridHeader(x => x.Remark),
                this.MakeGridHeader(x => x.CreateBy),
                this.MakeGridHeader(x => x.CreateTime),
                this.MakeGridHeaderAction(width: 200)
            };
        }

        public override IOrderedQueryable<IndustryOpportunity_View> GetSearchQuery()
        {
            var q = DC.Set<IndustryOpportunity>()
                .CheckContain(Searcher.Name, x => x.Name)
                //.CheckEqual(Searcher.Types, x => x.Types)
                .CheckEqual(Searcher.Type, x => x.Type);
            if (Searcher.UserId !=null)
            {
                q = q.Where(x => x.UserId == Searcher.UserId);
            }
            #region 首页---待推进
            //建了推进计划，但是还没有推进记录，推进记录没有标志完成
            if (Searcher.Flag != null && Searcher.Flag == 4)
            {
                q = q.Where(x => x.Log.Count() <= 0 || x.Log.Where(xc => xc.isFlag != true).Select(xc => xc.IndustryOpportunityId).Contains(x.ID));
            }
            #endregion
            #region 首页---未来机会
            //预计开始时间（前三个月提醒）20241030--机会阶段为未来机会，且预计开始时间在当前时间的3个月内
            if (Searcher.Flag != null && Searcher.Flag == 3)
            {
                q = q.Where(x => x.LastUpdated != null && x.LastUpdated.Value.Date <= DateTime.Now.AddDays(90) && x.LastUpdated.Value.Date >= DateTime.Now.Date);
            }
            #endregion
            #region //首页---未计划
            //（可争取、可跟进、可落地这个三个类型的项目，没有做推进记录，或者推进记录已过期的）
            //20241030--机会阶段不是待调查和已落地，且没有未执行的推进计划
            if (Searcher.Flag != null && Searcher.Flag == 1)
            {
                q = q.Where(x => x.Type != ProjectStatic.Objective && x.Type != ProjectStatic.Landed && 
                (x.Log.Count()<=0 || x.Log.Count(xc => xc.RecordTime != null && xc.RecordTime.Value.Date >= DateTime.Now.Date) <= 0));
            }
            #endregion
            var query = q
                .Select(x => new IndustryOpportunity_View
                {
                    ID = x.ID,
                    Name = x.Name,
                    Source = x.Source,
                    Type = x.Type,
                    Types = x.Types,
                    CompanyInfoName = x.CompanyInfo.Name,
                    CompanyName = x.CompanyName,
                    Phone = x.Phone,
                    Members = x.Members,
                    UserName = x.User.Name,
                    Actual_UserName = x.Actual_User.Name,
                    Remark = x.Remark,
                    Log = x.Log == null ? null : x.Log.Take(3).ToList(),
                    CreateBy = x.CreateBy,
                    CreateTime = x.CreateTime,
                    UpdateBy = x.UpdateBy,
                    UpdateTime = x.UpdateTime,
                    LastUpdated = x.LastUpdated,
                    IndustryType = x.IndustryType,
                })
                .OrderBy(x => x.IndustryType);
            if (Searcher.ASCDESC != null)
            {
                if (Searcher.ASCDESC.Value == true)
                {
                    query = query.OrderBy(x => x.CreateTime);// 升序排列
                }
                else
                {
                    query = query.OrderByDescending(x => x.CreateTime);//降序排列
                }
            }
            return query;
        }

    }

    public class IndustryOpportunity_View : IndustryOpportunity
    {
        /// <summary>
        /// 单位管理表
        /// </summary>
        [Display(Name = "单位名称")]
        public string CompanyInfoName { get; set; }
        /// <summary>
        /// 机会负责人
        /// </summary>
        [Display(Name = "机会负责人")]
        public string UserName { get; set; }
        /// <summary>
        /// 实际负责人
        /// </summary>
        [Display(Name = "实际负责人")]
        public string Actual_UserName { get; set; }
    }
}
