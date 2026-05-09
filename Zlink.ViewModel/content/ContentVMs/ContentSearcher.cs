
using Zlink.Model.Contents;
using System;


namespace Zlink.ViewModel.content.ContentVMs
{
    public partial class ContentSearcher : BaseSearcher
    {
        [Display(Name = "标题")]
        public String Title { get; set; }
        [Display(Name = "置顶")]
        public Boolean? OnTop { get; set; }
        [Display(Name = "首页展示")]
        public Boolean? OnHoePage { get; set; }
        [Display(Name = "发布时间")]
        public DateRange PublishedTime { get; set; }
        [Display(Name = "已发布")]
        public bool? Published { get; set; }
        protected override void InitVM()
        {
        }

    }
}
