using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model.Contents
{
    public class ContentCategory : TreePoco<ContentCategory>, ITenant
    {

        [Required(ErrorMessage = "{0}必填")]
        [Display(Name = "类目名称")]
        public string Name { get; set; }
        [Display(Name = "排序")]
        public int SortOrder { get; set; }
        [Display(Name = "路径")]
        public string Path { get; set; }
        [Display(Name = "封面")]
        public Guid? PictureId { get; set; }
        public virtual FileAttachment Picture { get; set; }
        public string TenantCode { get; set; }
    }
}
