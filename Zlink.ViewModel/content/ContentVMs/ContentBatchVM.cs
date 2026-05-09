
using Zlink.Model.Contents;


namespace Zlink.ViewModel.content.ContentVMs
{
    public partial class ContentBatchVM : BaseBatchVM<Content, Content_BatchEdit>
    {
        public ContentBatchVM()
        {
            ListVM = new ContentListVM();
            LinkedVM = new Content_BatchEdit();
        }

    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class Content_BatchEdit : BaseVM
    {

        protected override void InitVM()
        {
        }

    }

}
