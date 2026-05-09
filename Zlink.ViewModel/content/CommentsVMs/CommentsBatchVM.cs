using Zlink.Model.Contents;


namespace Zlink.ViewModel.content.CommentsVMs
{
    public partial class CommentsBatchVM : BaseBatchVM<Comments, Comments_BatchEdit>
    {
        public CommentsBatchVM()
        {
            ListVM = new CommentsListVM();
            LinkedVM = new Comments_BatchEdit();
        }

    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class Comments_BatchEdit : BaseVM
    {
        [Display(Name = "是否显示")]
        public bool? IsShow { get; set; }
        protected override void InitVM()
        {
        }

    }

}
