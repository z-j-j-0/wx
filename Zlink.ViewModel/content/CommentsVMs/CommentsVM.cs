using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Zlink.Model.Contents;


namespace Zlink.ViewModel.content.CommentsVMs
{
    public partial class CommentsVM : BaseCRUDVM<Comments>
    {
       // public List<ComboSelectListItem> AllParents { get; set; }

        public CommentsVM()
        {
            SetInclude(x => x.Parent);
        }

        protected override void InitVM()
        {
            //AllParents = DC.Set<Comments>().GetSelectListItems(Wtm, y => y.NickName);
        }

        public override void DoAdd()
        {           
            base.DoAdd();
        }

        public override void DoEdit(bool updateAllFields = false)
        {
            base.DoEdit(updateAllFields);
        }

        public override void DoDelete()
        {
            base.DoDelete();
        }
    }
}
