using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model
{
    public class KVConf : BasePoco,ITenant
    {
        [MaxLength(120, ErrorMessage = "{0}长度不能超过120")]
        public string Group { get; set; }
        [MaxLength(120, ErrorMessage = "{0}长度不能超过120")]
        public string Key { get; set; }
        public string Value { get; set; }
        public string Desc { get; set; }
        [Display(Name = "租户")]
        [StringLength(1000)]
        public string TenantCode { get; set; }
    }
}
