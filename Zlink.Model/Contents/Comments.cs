using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model.Contents
{
    public class Comments : BasePoco,ITenant
    {
        [Display(Name = "评论对象")]
        [Required(ErrorMessage = "{0}必填")]
        /// <summary>
        /// 评论对象
        /// </summary>
        public Guid TargetId { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        [Required(ErrorMessage = "{0}必填")]
        [Display(Name = "对象类型")]
        public string TargetType { get; set; }
        public Guid? ParentId { get; set; }
        public Comments Parent { get; set; }
        public Guid? UserId { get; set; }
        [Display(Name = "用户")]
        public string NickName { get; set; }
        [Display(Name = "用户头像")]

        public string AvatarId { get; set; }
        /// <summary>
        /// 评论内容
        /// </summary>
        [Required(ErrorMessage = "{0}必填")]
        [Display(Name = "内容")]

        public string Content { get; set; }
        /// <summary>
        /// 后台审核控制
        /// </summary>
        [Display(Name = "是否显示")]
        public bool IsShow { get; set; }
        public IEnumerable<Comments> Children { get; set; }
        [Display(Name = "租户")]
        [StringLength(1000)]
        public string TenantCode { get; set; }

        [NotMapped]
        [Display(Name = "评论类型")]

        public string TargetTypeTxt { 
            get {
                if(!string.IsNullOrEmpty(TargetType)&&TargetTypes.ContainsKey(TargetType)){
                    return TargetTypes[TargetType];
                }
                return string.Empty;
            } 
        }
        [NotMapped]
        public static IDictionary<string, string> TargetTypes { 
            get {
                var list=new SortedDictionary<string, string>();
                list.Add(typeof(Content).FullName, "文章资讯");
                return list;
            }
        }

    }
}
