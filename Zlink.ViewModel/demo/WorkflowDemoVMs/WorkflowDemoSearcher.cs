
using Zlink.Model;
using WalkingTec.Mvvm.Core;
using System;


namespace Zlink.ViewModel.demo.WorkflowDemoVMs
{
    public partial class WorkflowDemoSearcher : BaseSearcher
    {
        public List<ComboSelectListItem> AllUserGroups { get; set; }
        [Display(Name = "部门")]

        public Guid? UserGroupId { get; set; }
        [Display(Name = "姓名")]
        public String UserName { get; set; }
        [Display(Name = "手机号码")]
        public String Phone { get; set; }

        protected override void InitVM()
        {
            AllUserGroups = DC.Set<FrameworkGroup>().GetSelectListItems(Wtm, y => y.GroupName);
        }

    }
}
