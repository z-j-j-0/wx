using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Zlink.Model.Company;
using Zlink.ViewModel.Company.CustomerTableVMs;

namespace Zlink.ViewModel.ProjectManager.HomeDaiBanManager
{
    /// <summary>
    /// 首页拜访记录待办Api接口,今天跟未来一天
    /// </summary>
    public partial class HomeDaiBanListVM : BasePagedListVM<HomeDaiBan_View, HomeDaiBanSearcher>
    {
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {

            };
        }
        protected override IEnumerable<IGridColumn<HomeDaiBan_View>> InitGridHeader()
        {
            return new List<GridColumn<HomeDaiBan_View>>{
                this.MakeGridHeader(x => x.CustomerTable_Name),
                this.MakeGridHeader(x => x.Phone),
                this.MakeGridHeader(x => x.Department),
                this.MakeGridHeader(x => x.Remark),
                this.MakeGridHeaderAction(width: 200)
            };
        }
        public override IOrderedQueryable<HomeDaiBan_View> GetSearchQuery()
        {
            var query = DC.Set<CustomerTable>()
                .CheckEqual(Searcher.UserId, x => x.UserId)
                //.Where(x => DateTime.Now.AddDays(1).Date >= x.VisitDate.Date && DateTime.Now.Date <= x.VisitDate.Date)
                .Where(x => x.VisitsTableLog.Count() <= 0 || x.VisitsTableLog.Where(xc => xc.isFlag != true).Select(xc => xc.CustomerTableId).Contains(x.ID) )
                .Select(x => new HomeDaiBan_View
                {
                    ID = x.ID,
                    CustomerTable_Name = x.Name,
                    Phone = x.Phone,
                    Department = x.Department,
                    Remark = x.Remark,
                })
                .OrderBy(x => x.ID);
            return query;
        }
    }
    public class HomeDaiBan_View : CustomerTable
    {
        /// <summary>
        /// 客户名称
        /// </summary>
        public string CustomerTable_Name { get; set; }
    }
    public class HomeDaiBanSearcher : BaseSearcher
    {
        public Guid? UserId { get; set; }
    }
}
