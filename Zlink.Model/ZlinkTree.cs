using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model
{
    public class ZlinkTree
    {
        //public static void GetCombos<T>(IDataContext dc, List<ComboSelectListItem> list, Guid? pid, int level = 0) where T :  TreePoco
        //{
        //    if (list == null)
        //        throw new ArgumentNullException("list 不能为空");

        //    var items = dc.Set<T>().Where(x => x.ParentId == pid).AsNoTracking().ToList();
        //    foreach (var item in items)
        //    {
        //        list.Add(new ComboSelectListItem { ParentId = pid?.ToString(), Text = item.Name.PadLeft(item.Name.Length + level * 2, '-'), Value = item.ID });
        //        GetCombos<T>(dc, list, item.ID, level + 1);
        //    }
        //}

        //public static List<TreeSelectListItem> GetTrees<T>(IDataContext dc, Guid? pid, string urlBase = "") where T : TreePoco
        //{
        //    var items = dc.Set<T>().Where(x => x.ParentId == pid).AsNoTracking().ToList();
        //    return items.Select(x => new TreeSelectListItem
        //    {
        //        Value = x.ID.ToString(),
        //        ParentId = pid?.ToString(),
        //        Text = x.Name,
        //        Url = urlBase + x.ID,
        //        Children = GetTrees<T>(dc, x.ID, urlBase)
        //    }).ToList();
        //}
    }
}
