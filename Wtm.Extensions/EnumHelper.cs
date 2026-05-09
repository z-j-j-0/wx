using System;
using System.Collections.Generic;
using System.Text;
using WalkingTec.Mvvm.Core;

namespace Wtm.Extensions
{
    public class EnumHelper
    {
        public static  List<ComboSelectListItem> GetEnumComboSelects<T>() where T : Enum
        {
            List<ComboSelectListItem> list = new List<ComboSelectListItem>();
            if(typeof(T).IsEnum)
            foreach (T suit in Enum.GetValues(typeof(T)))
            {
                list.Add(new ComboSelectListItem { Text = suit.GetEnumDisplayName(), Value = suit });
               // Console.WriteLine(suit + ":" + suit.GetEnumDisplayName);
            }
            return list;
        }
    }
}
