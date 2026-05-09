using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Zlink.Model.Contents;
using Zlink.Model;


namespace Zlink.ViewModel.content.LikesVMs
{
    public partial class LikesListVM : BasePagedListVM<Likes_View, LikesSearcher>
    {
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                this.MakeStandardAction("Likes", GridActionStandardTypesEnum.Create, Localizer["Sys.Create"],"content", dialogWidth: 800),
                this.MakeStandardAction("Likes", GridActionStandardTypesEnum.Edit, Localizer["Sys.Edit"], "content", dialogWidth: 800),
                this.MakeStandardAction("Likes", GridActionStandardTypesEnum.Delete, Localizer["Sys.Delete"], "content", dialogWidth: 800),
                this.MakeStandardAction("Likes", GridActionStandardTypesEnum.Details, Localizer["Sys.Details"], "content", dialogWidth: 800),
                this.MakeStandardAction("Likes", GridActionStandardTypesEnum.BatchEdit, Localizer["Sys.BatchEdit"], "content", dialogWidth: 800),
                this.MakeStandardAction("Likes", GridActionStandardTypesEnum.BatchDelete, Localizer["Sys.BatchDelete"], "content", dialogWidth: 800),
                this.MakeStandardAction("Likes", GridActionStandardTypesEnum.Import, Localizer["Sys.Import"], "content", dialogWidth: 800),
                this.MakeStandardAction("Likes", GridActionStandardTypesEnum.ExportExcel, Localizer["Sys.Export"], "content"),
            };
        }


        protected override IEnumerable<IGridColumn<Likes_View>> InitGridHeader()
        {
            return new List<GridColumn<Likes_View>>{
                this.MakeGridHeader(x => x.TargetId),
                this.MakeGridHeader(x => x.TargetType),
                this.MakeGridHeader(x => x.Name_view),
                this.MakeGridHeaderAction(width: 200)
            };
        }

        public override IOrderedQueryable<Likes_View> GetSearchQuery()
        {
            var query = DC.Set<Likes>()
                .Select(x => new Likes_View
                {
				    ID = x.ID,
                    TargetId = x.TargetId,
                    TargetType = x.TargetType,
                    Name_view = x.User.Name,
                })
                .OrderBy(x => x.ID);
            return query;
        }

    }

    public class Likes_View : Likes{
        [Display(Name = "_Admin.Name")]
        public String Name_view { get; set; }

    }
}
