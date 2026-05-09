
using Zlink.Model.Contents;


namespace Zlink.ViewModel.content.ContentCategoryVMs
{
    public partial class ContentCategoryBatchVM : BaseBatchVM<ContentCategory, ContentCategory_BatchEdit>
    {
        public ContentCategoryBatchVM()
        {
            ListVM = new ContentCategoryListVM();
            LinkedVM = new ContentCategory_BatchEdit();
        }

    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class ContentCategory_BatchEdit : BaseVM
    {

        protected override void InitVM()
        {
        }

    }

}
