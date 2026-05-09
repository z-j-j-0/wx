
using Zlink.Model;


namespace Zlink.ViewModel.demo.WorkflowDemoVMs
{
    public partial class WorkflowDemoBatchVM : BaseBatchVM<WorkflowDemo, WorkflowDemo_BatchEdit>
    {
        public WorkflowDemoBatchVM()
        {
            ListVM = new WorkflowDemoListVM();
            LinkedVM = new WorkflowDemo_BatchEdit();
        }

    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class WorkflowDemo_BatchEdit : BaseVM
    {

        protected override void InitVM()
        {
        }

    }

}
