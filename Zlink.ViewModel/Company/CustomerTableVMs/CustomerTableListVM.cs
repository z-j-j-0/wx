
using Zlink.Model.Company;
using System;


namespace Zlink.ViewModel.Company.CustomerTableVMs
{
    public partial class CustomerTableListVM : BasePagedListVM<CustomerTable_View, CustomerTableSearcher>
    {
        /// <summary>
        /// 父表id
        /// </summary>
        public string ParentId { get; set; }
        /// <summary>
        /// 1标识用户列表，2管理员、领导列表
        /// </summary>
        public int List { get; set; }
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                this.MakeStandardAction("CustomerTable", GridActionStandardTypesEnum.Create, Localizer["Sys.Create"],"Company", dialogWidth: 800).SetQueryString($"ParentId={ParentId}").SetMax(true),
                this.MakeStandardAction("CustomerTable", GridActionStandardTypesEnum.Edit, Localizer["Sys.Edit"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("CustomerTable", GridActionStandardTypesEnum.Delete, Localizer["Sys.Delete"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("CustomerTable", GridActionStandardTypesEnum.Details, Localizer["Sys.Details"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("CustomerTable", GridActionStandardTypesEnum.BatchEdit, Localizer["Sys.BatchEdit"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("CustomerTable", GridActionStandardTypesEnum.BatchDelete, Localizer["Sys.BatchDelete"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("CustomerTable", GridActionStandardTypesEnum.Import, Localizer["Sys.Import"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("CustomerTable", GridActionStandardTypesEnum.ExportExcel, Localizer["Sys.Export"], "Company"),
            };
        }


        protected override IEnumerable<IGridColumn<CustomerTable_View>> InitGridHeader()
        {
            if (SearcherMode == ListVMSearchModeEnum.Custom1)
            {
                return new List<GridColumn<CustomerTable_View>>{
                    this.MakeGridHeader(x => x.Name_view),
                    this.MakeGridHeader(x => x.Name),
                    this.MakeGridHeader(x => x.Phone),
                    this.MakeGridHeader(x => x.Department),
                    this.MakeGridHeader(x => x.Position),
                    this.MakeGridHeader(x => x.Customer_level),
                    this.MakeGridHeader(x => x.CustomersType),
                    this.MakeGridHeader(x => x.Remark),
                    this.MakeGridHeaderAction(width: 200)
                };
            }
            return new List<GridColumn<CustomerTable_View>>{
                this.MakeGridHeader(x => x.Name_view),
                this.MakeGridHeader(x => x.Name),
                this.MakeGridHeader(x => x.Phone),
                this.MakeGridHeader(x => x.Department),
                this.MakeGridHeader(x => x.Position),
                this.MakeGridHeader(x => x.Customer_level),
                this.MakeGridHeader(x => x.CustomersType),
                this.MakeGridHeader(x => x.Name_view2),
                this.MakeGridHeader(x => x.Remark),
                this.MakeGridHeaderAction(width: 200) 
            };
        }

        public override IOrderedQueryable<CustomerTable_View> GetSearchQuery()
        {
            var query = DC.Set<CustomerTable>()
                .CheckEqual(Searcher.CompanyInfoId, x=>x.CompanyInfoId)
                .CheckContain(Searcher.Name, x=>x.Name)
                .CheckContain(Searcher.Position, x=>x.Position)
                .CheckEqual(Searcher.UserId, x => x.UserId)
                .Select(x => new CustomerTable_View
                {
				    ID = x.ID,
                    Name_view = x.CompanyInfo.Name,
                    CompanyInfoId = x.CompanyInfoId,
                    Name = x.Name,
                    Phone = x.Phone,
                    Department = x.Department,
                    Position = x.Position,
                    Customer_level = x.Customer_level,
                    CustomersType = x.CustomersType,
                    Remark = x.Remark,
                    CreateBy = x.CreateBy,
                    CreateTime = x.CreateTime,
                    UserId = x.UserId,
                    Name_view2 = x.User.Name,
                })
                .OrderBy(x => x.ID);
            return query;
        }

    }

    public class CustomerTable_View : CustomerTable{
        [Display(Name = "单位名称")]
        public String Name_view { get; set; }
        /// <summary>
        /// 客户来源
        /// </summary>
        [Display(Name = "客户来源")]
        public String Name_view2 { get; set; }

    }
}
