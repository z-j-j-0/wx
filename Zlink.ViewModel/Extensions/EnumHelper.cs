
namespace Zlink.Extensions
{
    public class EnumHelper
    {
        public static List<ComboSelectListItem> GetEnumComboSelects<T>() where T : Enum
        {
            List<ComboSelectListItem> list = new List<ComboSelectListItem>();
            if (typeof(T).IsEnum)
                foreach (T suit in Enum.GetValues(typeof(T)))
                {
                    list.Add(new ComboSelectListItem { Text = suit.GetEnumDisplayName(), Value = suit.ToString() });
                    // Console.WriteLine(suit + ":" + suit.GetEnumDisplayName);
                }
            return list;
        }
    }
}
