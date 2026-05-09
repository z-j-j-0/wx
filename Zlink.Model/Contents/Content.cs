using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model.Contents
{
    public class Content : BasePoco,ITenant
    {
        public Content()
        {
            Published = true;
            View = 1;
        }
        [Required(ErrorMessage = "{0}必填")]
        [Display(Name = "标题")]
        public string Title { get; set; }
        [Display(Name = "副标题")]
        public string SubTitle { get; set; }
        [Display(Name = "简述")]
        public string Intro { get; set; }
        [Display(Name = "内容")]
        public string Contents { get; set; }
        [Display(Name = "类别")]
        public Guid CatId { get; set; }
        [Display(Name = "类别")]
        public ContentCategory Cat { get; set; }
        [Display(Name = "已发布")]
        public bool Published { get; set; }
        [Display(Name = "排序")]
        public int SortOrder { get; set; }
        [Display(Name = "置顶")]
        public bool OnTop { get; set; }
        [Display(Name = "首页展示")]
        public bool OnHoePage { get; set; }
        [Display(Name = "封面")]
        public Guid? PictureId { get; set; }
        public virtual FileAttachment Picture { get; set; }
        [Display(Name = "浏览量")]

        public int View { get; set; }
        //定义附件列表
        [Display(Name = "附件")]
        public List<ContentFile> ContentFiles { get; set; }

        //新增
        [Display(Name = "来源")]
        [StringLength(1000)]
        public string ContentFrom { get; set; }
        
        [StringLength(200)]
        [Display(Name = "编辑人")]
        public string Editor { get; set; }
        
        [Display(Name = "发布时间")]
        public DateTime? PublishedTime { get; set; }
        [Display(Name = "租户")]
        [StringLength(1000)]
        public string TenantCode { get; set; }


    }
}
