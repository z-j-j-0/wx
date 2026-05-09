
using Zlink.Model.Contents;
using WalkingTec.Mvvm.Core;


namespace Zlink.ViewModel.content.ContentVMs
{
    public partial class ContentVM : BaseCRUDVM<Content>
    {
        public List<ComboSelectListItem> AllCats { get; set; }

        public ContentVM()
        {
            SetInclude(x => x.Cat);
        }

        protected override void InitVM()
        {
            AllCats = DC.Set<ContentCategory>().GetSelectListItems(Wtm, y => y.Name);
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
