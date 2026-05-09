
using Elsa.Models;
using Zlink.Model.Company;
using Zlink.ViewModel.Company.IndustryOpportunityLogVMs;


namespace Zlink.ViewModel.Company.IndustryOpportunityVMs
{
    public  class IndustryOpportunityBatchVM : BaseBatchVM<IndustryOpportunity, IndustryOpportunity_BatchEdit>
    {
        /// <summary>
        /// 传List传1，获取商务类型的按钮，否则是行业类型的
        /// </summary>
        public int List = 0;
        //public IndustryOpportunityListVM ListVM { get; set; }
        public IndustryOpportunityBatchVM()
        {
            //var vm = Wtm.CreateVM<IndustryOpportunityListVM>();
            //vm.Searcher.Types = ProjectTypes.Industry;
            ListVM =   new IndustryOpportunityListVM();
            LinkedVM = new IndustryOpportunity_BatchEdit();
            
        }
        protected override void InitVM()
        {
            base.InitVM();
            //var its = Ids.ToList();
            //var vmlist = Wtm.CreateVM<IndustryOpportunityListVM>();
            //vmlist.List = List;
            //vmlist.Ids = its;
            //vmlist.DoSearch();

        }
    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class IndustryOpportunity_BatchEdit : BaseVM
    {
        [Display(Name = "状态")]
        public ProjectStatic? Type { get; set; }

        protected override void InitVM()
        {
        }

    }

}
