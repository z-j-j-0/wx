using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Zlink.Model.Contents;


namespace Zlink.ViewModel.content.LikesVMs
{
    public partial class LikesBatchVM : BaseBatchVM<Likes, Likes_BatchEdit>
    {
        public LikesBatchVM()
        {
            ListVM = new LikesListVM();
            LinkedVM = new Likes_BatchEdit();
        }

    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class Likes_BatchEdit : BaseVM
    {

        protected override void InitVM()
        {
        }

    }

}
