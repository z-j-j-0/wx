using System.Collections.Generic;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Zlink.Model.Services;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Wtm.Extensions
{
    public static class ZlinkListVMExtentsion
    {
        /// <summary>
        /// Get json format string of ListVM's search result
        /// </summary>
        /// <typeparam name="T">Model type</typeparam>
        /// <param name="self">a listvm</param>
        /// <param name="PlainText">true to return plain text, false to return formated html, such as checkbox,buttons ...</param>
        /// <returns>json string</returns>
        public static ResultPaged<Dictionary<string, object>> GetApiResult<T>(this IBasePagedListVM<T, BaseSearcher> self, bool PlainText = true) where T : TopBasePoco, new()
        {
            var list = self.GetEntityList();
            var header = self.GetHeaders().Select(x => x.FieldName) ;
            List<Dictionary<string, object>> values = new List<Dictionary<string, object>>();
            var fields = typeof(T).GetProperties();
            var idfield = fields.FirstOrDefault(x => x.Name == "ID");
            foreach (var item in list)
            {
                var dict = new Dictionary<string, object>();
                if(idfield!=null)
                    dict["ID"] = idfield.GetValue(item);
                foreach (var field in fields)
                {
                    if (header.Contains(field.Name))
                    {
                        if(field.PropertyType.IsEnumOrNullableEnum())
                        {
                            dict[field.Name+ "Txt"] = PropertyHelper.GetEnumDisplayName(field.PropertyType, field.GetValue(item).ToString()) ;
                        }
                        dict[field.Name] = field.GetValue(item);
                    }
                }
                values.Add(dict);
            }
            return new ResultPaged<Dictionary<string, object>>
            {
                Count = self.Searcher.Count,
                Page = self.Searcher.Page,
                PageCount = self.Searcher.PageCount,
                Data = values
            };
        }
    }
}
