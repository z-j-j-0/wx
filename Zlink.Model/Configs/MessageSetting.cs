using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model.Configs
{
    public class MessageSetting
    {
        /// <summary>
        /// 键值之间用“|”分隔，一行一个
        /// </summary>
        [Display(Name = "短信通知配置")]
        public string Value { get; set; }
        /// <summary>
        /// 一键多值，一键单值直接去Value
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public IEnumerable<KV> Data
        {
            get
            {
                return Value.Split("\n").Where(x => !string.IsNullOrWhiteSpace(x.Trim('\r')))
                    .Select(s =>
                    {
                        var arr = s.Split("|");
                        if (arr.Length > 1)
                        {
                            return new KV { Key = arr[0].Trim(), Value = arr[1].Trim() };
                        }
                        else
                        {
                            return null;
                        }
                    }).Where(x => x != null && !string.IsNullOrWhiteSpace(x?.Value) && !string.IsNullOrWhiteSpace(x?.Key));
            }
        }
    }
}
