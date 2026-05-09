
using Microsoft.AspNetCore.Mvc.Rendering;
using NPOI.SS.Formula.Functions;
using Zlink.Model.Account;
using Zlink.Model.Company;
using Zlink.Model.Services;
using Zlink.ViewModel.Company.IndustryOpportunityLogVMs;


namespace Zlink.ViewModel.Company.IndustryOpportunityVMs
{
    public partial class IndustryOpportunityVM : BaseCRUDVM<IndustryOpportunity>
    {
        public IndustryOpportunityLogListVM LogVm { get; set; }
        public List<ComboSelectListItem> AllCompanyInfos { get; set; }
        public List<ComboSelectListItem> AllUser { get; set; }
        public List<ComboSelectListItem> AllSource { get; set; }
        /// <summary>
        /// 传List传1，获取商务类型的按钮，否则2是行业类型的
        /// </summary>
        public int Types { get; set; }
        /// <summary>
        /// 父表id
        /// </summary>
        public string ParentId { get; set; }
        public IndustryOpportunityVM()
        {
            SetInclude(x => x.CompanyInfo);
            SetInclude(x => x.User);
            SetInclude(x => x.Actual_User);
            SetInclude(x => x.Log);
            SetInclude(x => x.Files);
        }

        protected override void InitVM()
        {
            AllCompanyInfos = DC.Set<CompanyInfo>().GetSelectListItems(Wtm, y => y.Name);
            AllUser = DC.Set<FrameworkUser>().GetSelectListItems(Wtm, y => y.Name);
            LogVm = Wtm.CreateVM<IndustryOpportunityLogListVM>();
            LogVm.Searcher.IndustryOpportunityId = Entity.ID;
            LogVm.tp = Types;
            LogVm.ParentId = ParentId;
            //在列表上做权限判断，就不用角色来了?，毕竟人少
            if (Wtm?.LoginUserInfo?.Roles.FirstOrDefault()?.RoleCode != "003" && Wtm?.LoginUserInfo?.Roles.FirstOrDefault()?.RoleCode != "001")
            {
                AllSource = DC.Set<CustomerTable>().Where(x => x.UserId == new Guid(Wtm.LoginUserInfo.UserId)).GetSelectListItems(Wtm, y => y.Name);
            }
            else
            {
                AllSource = DC.Set<CustomerTable>().GetSelectListItems(Wtm, y => y.Name);
            }
            //LogVm.DoSearch();
        }

        public override void DoAdd()
        {
            if(Entity.Type == ProjectStatic.End && Entity.LastUpdated == null)
            {
                MSD.AddModelError(Entity.ID.ToString(),"预计开始时间必填");
                return ;
            }else if (Entity.Type != ProjectStatic.End)
            {
                Entity.LastUpdated = null;
            }
            base.DoAdd();
            //if (!string.IsNullOrEmpty(Remark))
            //{
            //    var log = new IndustryOpportunityLog
            //    {
            //        IndustryOpportunityId = Entity.ID,
            //        Remark = Remark,
            //        CreateBy = Wtm.LoginUserInfo.Name,
            //        CreateTime = DateTime.Now,
            //    };
            //    DC.AddEntity(log);
            //    DC.SaveChanges();
            //}
        }

        public override void DoEdit(bool updateAllFields = false)
        {
            if (Entity.Type == ProjectStatic.End && Entity.LastUpdated == null)
            {
                MSD.AddModelError(Entity.ID.ToString(), "预计开始时间必填");
                return;
            }
            else if (Entity.Type != ProjectStatic.End)
            {
                Entity.LastUpdated = null;
            }
            //var it = DC.Set<IndustryOpportunity>().FirstOrDefault(x => x.ID == Entity.ID);
            //if (it.Type != Entity.Type)
            //{
            //    if (Wtm.LoginUserInfo?.Roles?.FirstOrDefault()?.RoleCode == "001")//超级管理员有权限，默认为胡总
            //    {
            //    }
            //    else
            //    {
            //        MSD.AddModelError("", "无权限修改状态");
            //        return;
            //    }
            //}
            //Entity.Files = Entity.Files;
            base.DoEdit(updateAllFields);
            //if (!string.IsNullOrEmpty(Remark))
            //{
            //    var log = new IndustryOpportunityLog
            //    {
            //        IndustryOpportunityId = Entity.ID,
            //        Remark = Remark,
            //        CreateBy = Wtm.LoginUserInfo.Name,
            //        CreateTime = DateTime.Now,
            //    };
            //    DC.AddEntity(log);
            //    DC.SaveChanges();
            //}

        }

        public override void DoDelete()
        {
            base.DoDelete();
        }
    }
}
