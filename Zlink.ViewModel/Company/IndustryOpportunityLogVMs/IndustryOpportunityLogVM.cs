
using Zlink.Model.Account;
using Zlink.Model.Company;
using Zlink.ViewModel.Company.IndustryOpportunityVMs;


namespace Zlink.ViewModel.Company.IndustryOpportunityLogVMs
{
    public partial class IndustryOpportunityLogVM : BaseCRUDVM<IndustryOpportunityLog>
    {
        public List<ComboSelectListItem> AllIndustryOpportunitys { get; set; }
        public List<ComboSelectListItem> AllUser { get; set; }
        /// <summary>
        /// 传List传1，获取商务类型的按钮，否则2是行业类型的
        /// </summary>
        public int Type { get; set; }
        public string ParentId { get; set; }    
        public IndustryOpportunityLogVM()
        {
            SetInclude(x => x.IndustryOpportunity);
            SetInclude(x => x.User);
            SetInclude(x => x.LogFiles);
        }

        protected override void InitVM()
        {
            //if (Type == 1)
            //{
            //    AllIndustryOpportunitys = DC.Set<IndustryOpportunity>().Where(x => x.Types == ProjectTypes.Business).GetSelectListItems(Wtm, y => y.Name);

            //}else if (Type == 2)
            //{
            //    AllIndustryOpportunitys = DC.Set<IndustryOpportunity>().Where(x => x.Types == ProjectTypes.Industry).GetSelectListItems(Wtm, y => y.Name);
            //}else
            //{
            //}
            AllUser = DC.Set<FrameworkUser>().GetSelectListItems(Wtm, y => y.Name);
            if (!string.IsNullOrEmpty(ParentId))
            {
                Entity.IndustryOpportunityId = new Guid(ParentId);
            }
                AllIndustryOpportunitys = DC.Set<IndustryOpportunity>().GetSelectListItems(Wtm, y => y.Name);
        }

        public override void DoAdd()
        {           
            base.DoAdd();
        }

        public override void DoEdit(bool updateAllFields = false)
        {
            base.DoEdit(updateAllFields);
        }

        public override void DoDelete()
        {
            base.DoDelete();
        }
    }
}
