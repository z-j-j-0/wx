using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zlink.Model.Company;
using Zlink.ViewModel.Company.CustomerTableVMs;

namespace Zlink.ViewModel.Company.CustomerVisitsTableVMs
{
    public partial class CustomerVisitsTableListVM : BasePagedListVM<CustomerTable_View, CustomerTableSearcher>
    {
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                this.MakeStandardAction("VisitsTable", GridActionStandardTypesEnum.Create, Localizer["Sys.Create"],"Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("CustomerVisitsTable", GridActionStandardTypesEnum.Edit, Localizer["Sys.Edit"], "Company", dialogWidth: 800).SetMax(true),
                this.MakeStandardAction("CustomerVisitsTable", GridActionStandardTypesEnum.Details, Localizer["Sys.Details"], "Company", dialogWidth: 800).SetMax(true),
            };
        }
        protected override IEnumerable<IGridColumn<CustomerTable_View>> InitGridHeader()
        {
            return new List<GridColumn<CustomerTable_View>>{
                //this.MakeGridHeader(x => x.Company),
                this.MakeGridHeader(x => x.Name),
                this.MakeGridHeader(x => x.Phone),
                //this.MakeGridHeader(x => x.Email),
                //this.MakeGridHeader(x => x.Type),
                this.MakeGridHeader(x => x.CustomersType),
                //this.MakeGridHeader(x => x.Address),
                //this.MakeGridHeader(x => x.CompanyPhone),
                //this.MakeGridHeader(x => x.Remark),
                this.MakeGridHeader(x => x.CreateTime).SetHide(),
                this.MakeGridHeader(x => x.CreateBy).SetHide(),
                this.MakeGridHeaderAction(width: 200)
            };
        }
        public override IOrderedQueryable<CustomerTable_View> GetSearchQuery()
        {
            var query = DC.Set<CustomerTable>()
                .CheckEqual(Searcher.UserId, x => x.UserId)
                .CheckContain(Searcher.Name, x => x.Name);
                //.CheckEqual(Searcher.Type, x => x.Type)
                //.CheckContain(Searcher.Company, x => x.Company);

            var CustomerTableIds = DC.Set<VisitsTable>().GroupBy(x => x.CustomerTableId).Select(x => x.Key);
            //首页跳转过来的待拜访列表
            if (Searcher.Today != null && Searcher.Today == true)
            {
                //待拜访：建了拜访计划，但还没有拜访记录，拜访没有完成
                query = query.Where(x => x.VisitsTableLog.Count() <= 0 || x.VisitsTableLog.Where(xc => xc.isFlag != true).Select(xc => xc.CustomerTableId).Contains(x.ID));
            }
            else
            {
                query = query.Where(x => CustomerTableIds.Contains(x.ID));

            }
            var q = query
                .Select(x => new CustomerTable_View
                {
                    ID = x.ID,
                    Name = x.Name,
                    Phone = x.Phone,
                    //Email = x.Email,
                    //Type = x.Type,
                    CustomersType = x.CustomersType,
                    Position = x.Position,
                    //Address = x.Address,
                    //CompanyPhone = x.CompanyPhone,
                    Remark = x.Remark,
                    CreateTime = x.CreateTime,
                    CreateBy = x.CreateBy
                })
                .OrderBy(x => x.ID);
            return q;
        }
    }
}
