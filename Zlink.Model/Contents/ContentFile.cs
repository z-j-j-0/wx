using System;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model.Contents
{
    //继承ISubFile的附件子表
    public class ContentFile : TopBasePoco,ISubFile, ITenant
    {
        public Guid FileId { get; set; }
        public FileAttachment File { get; set; }
        public int Order { get; set; }
        public Guid ContentId { get; set; }
        public Content Content { get; set; }
        [Display(Name = "租户")]
        [StringLength(1000)]
        public string TenantCode { get; set; }
        //ISubFile定义的字段
    }
}
