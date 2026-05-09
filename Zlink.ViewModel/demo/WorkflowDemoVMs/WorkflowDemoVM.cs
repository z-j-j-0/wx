
using Zlink.Model;
using WalkingTec.Mvvm.Core;
using Microsoft.Extensions.DependencyInjection;
using Elsa.Persistence;

namespace Zlink.ViewModel.demo.WorkflowDemoVMs
{
    public partial class WorkflowDemoVM : BaseCRUDVM<WorkflowDemo>
    {
        public List<ComboSelectListItem> AllUserGroups { get; set; }

        public WorkflowDemoVM()
        {
            SetInclude(x => x.UserGroup);
        }

        protected override void InitVM()
        {
            AllUserGroups = DC.Set<FrameworkGroup>().GetSelectListItems(Wtm, y => y.GroupName);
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
