namespace Zlink.ViewModel.content.CommentsVMs
{
    public partial class CommentsSearcher : BaseSearcher
    {
        public String NickName { get; set; }
        [Display(Name = "是否显示")]
        public Boolean? IsShow { get; set; }
        public Guid? TargetId { get; set; }
        [Display(Name = "类型")]
        public string TargetType { get; set; }
        public Guid? UserId { get; set; }
        [Display(Name = "发表时间")]
        public DateRange CreateTime { get; set; }
        protected override void InitVM()
        {
        }

    }
}
