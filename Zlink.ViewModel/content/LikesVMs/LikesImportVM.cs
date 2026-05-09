using Zlink.Model.Contents;
using Zlink.Model.Account;

namespace Zlink.ViewModel.content.LikesVMs
{
    public partial class LikesTemplateVM : BaseTemplateVM
    {
        public ExcelPropety TargetId_Excel = ExcelPropety.CreateProperty<Likes>(x => x.TargetId);
        public ExcelPropety TargetType_Excel = ExcelPropety.CreateProperty<Likes>(x => x.TargetType);
        public ExcelPropety User_Excel = ExcelPropety.CreateProperty<Likes>(x => x.UserId);

	    protected override void InitVM()
        {
            User_Excel.DataType = ColumnDataType.ComboBox;
            User_Excel.ListItems = DC.Set<FrameworkUser>().GetSelectListItems(Wtm, y => y.Name);
        }

    }

    public class LikesImportVM : BaseImportVM<LikesTemplateVM, Likes>
    {

    }

}
