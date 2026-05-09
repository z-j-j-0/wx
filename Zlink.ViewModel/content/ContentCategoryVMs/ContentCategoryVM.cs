
using Zlink.Model.Contents;
using WalkingTec.Mvvm.Core;


namespace Zlink.ViewModel.content.ContentCategoryVMs
{
    public partial class ContentCategoryVM : BaseCRUDVM<ContentCategory>
    {
        public List<TreeSelectListItem> AllParents { get; set; }

        public ContentCategoryVM()
        {
            SetInclude(x => x.Parent);
        }

        protected override void InitVM()
        {
            AllParents = DC.Set<ContentCategory>().GetTreeSelectListItems(Wtm, y => y.Name);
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
