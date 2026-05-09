using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zlink.Model.Company;

namespace Zlink.ViewModel.Company.CustomerHistoryDataVMs
{
    public class CustomerHistoryDataListVM : BasePagedListVM<CustomerHistoryData, BaseSearcher>
    {
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction> {
                this.MakeAction("CustomerTable", "CustomerHistoryDataInfo", "详情", "详情", GridActionParameterTypesEnum.SingleId, "Company").SetHideOnToolBar().SetShowInRow()
            };
        }
        protected override IEnumerable<IGridColumn<CustomerHistoryData>> InitGridHeader()
        {
            return new List<GridColumn<CustomerHistoryData>>()
            {
                this.MakeGridHeader(x => x.CreateTime).SetTitle("操作时间"),
                this.MakeGridHeader(x => x.CreateBy).SetTitle("操作人"),
                this.MakeGridHeaderAction(width: 100)
            };
        }
        public override IOrderedQueryable<CustomerHistoryData> GetSearchQuery()
        {
            var EmtityHistoriyData = DC.Set<CustomerHistoryData>().AsNoTracking()
                .Select(x => new CustomerHistoryDataEmtity { CreateTime = x.CreateTime, CreateBy = x.CreateBy, Id = x.ID, Data = x.GetDataEntity<CustomerHistoryData>(), NewData = x.GetDataNewEntity<CustomerHistoryData>() });
            var query = EmtityHistoriyData.Select(x => new CustomerHistoryData
            {
                ID = x.Id,
                CreateTime = x.CreateTime,
                CreateBy = x.CreateBy,
            }).OrderByDescending(x => x.CreateTime);
            return query;
        }
        public override void AfterDoSearcher()
        {
            base.AfterDoSearcher();
        }
    }
    /// <summary>
    /// 修改留痕记录
    /// </summary>
    public class CustomerHistoryDataEmtity
    {
        public DateTime? CreateTime { get; set; }
        public string CreateBy { get; set; }
        public Guid Id { get; set; }
        /// <summary>
        /// 老的数据
        /// </summary>
        public CustomerHistoryData Data { get; set; }
        /// <summary>
        /// 新的数据
        /// </summary>
        public CustomerHistoryData NewData { get; set; }
    }
}
