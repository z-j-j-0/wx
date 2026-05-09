using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zlink.Model.Company;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Zlink.ViewModel.Company.CustomerHistoryDataVMs
{
    /// <summary>
    /// 留痕记录详情,传Id
    /// </summary>
    public class CustomerHistoryDataVM : BaseCRUDVM<CustomerHistoryDataNewView>
    {
        protected override CustomerHistoryDataNewView GetById(object Id)
        {
            var id = new Guid(Id.ToString());
            var data = DC.Set<CustomerHistoryData>().AsNoTracking().FirstOrDefault(x => id == x.ID);
            //补正前的去向信息
            var item = data?.GetDataEntity<CustomerTable>();
            //补正后的去向信息
            var item3 = data?.GetDataNewEntity<CustomerTable>();
            var date = new CustomerHistoryDataNewView
            {
                //老数据的登记表
                OldData = item,
                OldCompanyInfoName = DC.Set<CompanyInfo>().FirstOrDefault(x => x.ID == item.CompanyInfoId)?.Name,
                //新数据的登记表
                NewData = item3,
                NewCompanyInfoName = DC.Set<CompanyInfo>().FirstOrDefault(x => x.ID == item3.CompanyInfoId)?.Name,
                //字体颜色
                #region - **就业管理人员需导入数据**
                CompanyInfoIdColor = (!string.IsNullOrEmpty(item.CompanyInfoId.ToString()) || !string.IsNullOrEmpty(item3.CompanyInfoId.ToString())) && item.CompanyInfoId != item3.CompanyInfoId ? "color:#f00;" : "",
                NameColor = (!string.IsNullOrEmpty(item.Name) || !string.IsNullOrEmpty(item3.Name)) && item.Name != item3.Name ? "color:#f00;" : "",
                PhoneColor = (!string.IsNullOrEmpty(item.Phone) || !string.IsNullOrEmpty(item3.Phone)) && item.Phone != item3.Phone ? "color:#f00;" : "",
                DepartmentColor = (!string.IsNullOrEmpty(item.Department) || !string.IsNullOrEmpty(item3.Department)) && item.Department != item3.Department ? "color:#f00;" : "",
                PositionColor = (!string.IsNullOrEmpty(item.Position) || !string.IsNullOrEmpty(item3.Position)) && item.Position != item3.Position ? "color:#f00;" : "",
                Customer_levelColor = (!string.IsNullOrEmpty(item.Customer_level) || !string.IsNullOrEmpty(item3.Customer_level)) && item.Customer_level != item3.Customer_level ? "color:#f00;" : "",
                CustomersTypeColor = (!string.IsNullOrEmpty(item.CustomersType.ToString()) || !string.IsNullOrEmpty(item3.CustomersType.ToString())) && item.CustomersType != item3.CustomersType ? "color:#f00;" : "",
                RemarkColor = (!string.IsNullOrEmpty(item.Remark) || !string.IsNullOrEmpty(item3.Remark)) && item.Remark != item3.Remark ? "color:#f00;" : "",
                UserIdColor = (item.UserId != null || item3.UserId != null) && item.UserId != item3.UserId ? "color:#f00;" : "",
                #endregion
            };
            return date;
        }
    }
    public class CustomerHistoryDataNewView: CustomerHistoryData
    {
        /// <summary>
        /// 老数据的登记表
        /// </summary>
        public CustomerTable OldData { get; set; }
        /// <summary>
        /// 新数据的登记表
        /// </summary>
        public CustomerTable NewData { get; set; }
        /// <summary>
        /// 单位管理表
        /// </summary>
        [Display(Name = "单位名称")]
        public string OldCompanyInfoName { get; set; }
        /// <summary>
        /// 单位管理表
        /// </summary>
        [Display(Name = "单位名称")]
        public string NewCompanyInfoName { get; set; }
        #region **字体原色***
        /// <summary>
        /// 单位名称
        /// </summary>
        public string CompanyInfoIdColor { get; set; }
        /// <summary>
        /// 联系人
        /// </summary>
        public string NameColor { get; set; }
        /// <summary>
        /// 联系方式
        /// </summary>
        public string PhoneColor { get; set; }
        /// <summary>
        /// 所在部门
        /// </summary>
        public string DepartmentColor { get; set; }
        /// <summary>
        /// 职位
        /// </summary>
        public string PositionColor { get; set; }
        /// <summary>
        /// 客户档案
        /// </summary>
        public string Customer_levelColor { get; set; }
        /// <summary>
        /// 客户档级
        /// </summary>
        public string CustomersTypeColor { get; set; }
        /// <summary>
        /// 客户来源
        /// </summary>
        public string UserIdColor { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string RemarkColor { get; set; }
        #endregion
    }
}
