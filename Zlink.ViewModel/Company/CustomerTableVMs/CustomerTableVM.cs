
using System.Text.Json;
using Zlink.Model.Account;
using Zlink.Model.Company;
using Zlink.ViewModel.Company.CustomerHistoryDataVMs;
using Zlink.ViewModel.Company.VisitsTableVMs;


namespace Zlink.ViewModel.Company.CustomerTableVMs
{
    public partial class CustomerTableVM : BaseCRUDVM<CustomerTable>
    {
        public List<ComboSelectListItem> AllCompanyInfos { get; set; }
        public List<ComboSelectListItem> AllUserNames { get; set; }
        public VisitsTableListVM VisitsTableList { get; set; }
        /// <summary>
        /// 修改留痕记录Vm
        /// </summary>
        public CustomerHistoryDataListVM CustomerHistoryDataListVm { get; set; }
        /// <summary>
        /// 本表id，给子表的当作父表id
        /// </summary>
        public string ParentId { get; set; }
        /// <summary>
        /// 定义一个变量，判断网页隐藏
        /// </summary>
        public bool school { get; set; } = false;
        public CustomerTableVM()
        {
            SetInclude(x => x.CompanyInfo);
            SetInclude(x => x.User);
        }

        protected override void InitVM()
        {
            AllCompanyInfos = DC.Set<CompanyInfo>().GetSelectListItems(Wtm, y => y.Name);
            AllUserNames = DC.Set<FrameworkUser>().GetSelectListItems(Wtm, y => y.Name);
            VisitsTableList = Wtm.CreateVM<VisitsTableListVM>();
            VisitsTableList.Searcher.CustomerTableId = Entity.ID;
            VisitsTableList.ParentId = Entity.ID.ToString();
            //留痕记录的获取列表
            CustomerHistoryDataListVm = Wtm.CreateVM<CustomerHistoryDataListVM>();
            CustomerHistoryDataListVm.DoSearch();
            if (Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "003" && Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "001")
            {
                school = false;

            }
            else
            {
                school = true;

            }
        }

        public override void DoAdd()
        {
            //在列表上做权限判断，就不用角色来了?，毕竟人少
            if (Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "003" && Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "001")
            {
                Entity.UserId = new Guid(Wtm.LoginUserInfo.UserId);


            }
            base.DoAdd();
        }

        public override void DoEdit(bool updateAllFields = false)
        {
            //在列表上做权限判断，就不用角色来了?，毕竟人少
            if (Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "003" && Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "001")
            {
                Entity.UserId = new Guid(Wtm.LoginUserInfo.UserId);


            }
            var item = DC.Set<CustomerTable>().FirstOrDefault(x => x.ID == Entity.ID);
            var OldItem = JsonSerializer.Serialize(item);
            base.DoEdit(updateAllFields);
            item.CompanyInfoId = Entity.CompanyInfoId;
            item.Name = Entity.Name;
            item.Phone = Entity.Phone;
            item.Department = Entity.Department;
            item.Position = Entity.Position;
            item.CustomersType = Entity.CustomersType;
            item.Customer_level = Entity.Customer_level;
            item.UserId = Entity.UserId;
            item.Remark = Entity.Remark;
            var old = JsonSerializer.Deserialize<CustomerTable>(OldItem);
            var log2 = CustomerHistoryData.GetHistoryData(item.ID, old, item, Wtm.LoginUserInfo.Name);
            DC.AddEntity(log2);
            DC.SaveChanges();
        }

        public override void DoDelete()
        {
            base.DoDelete();
        }
    }
}
