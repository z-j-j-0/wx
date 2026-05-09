using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Zlink.Model.Contents;


namespace Zlink.ViewModel.content.CommentsVMs
{
    public partial class CommentsTemplateVM : BaseTemplateVM
    {
        [Display(Name = "评论对象")]
        public ExcelPropety TargetId_Excel = ExcelPropety.CreateProperty<Comments>(x => x.TargetId);
        [Display(Name = "对象类型")]
        public ExcelPropety TargetType_Excel = ExcelPropety.CreateProperty<Comments>(x => x.TargetType);
        public ExcelPropety Parent_Excel = ExcelPropety.CreateProperty<Comments>(x => x.ParentId);
        public ExcelPropety NickName_Excel = ExcelPropety.CreateProperty<Comments>(x => x.NickName);
        public ExcelPropety AvatarId_Excel = ExcelPropety.CreateProperty<Comments>(x => x.AvatarId);
        public ExcelPropety Content_Excel = ExcelPropety.CreateProperty<Comments>(x => x.Content);
        public ExcelPropety IsShow_Excel = ExcelPropety.CreateProperty<Comments>(x => x.IsShow);

	    protected override void InitVM()
        {
            Parent_Excel.DataType = ColumnDataType.ComboBox;
            Parent_Excel.ListItems = DC.Set<Comments>().GetSelectListItems(Wtm, y => y.NickName);
        }

    }

    public class CommentsImportVM : BaseImportVM<CommentsTemplateVM, Comments>
    {

    }

}
