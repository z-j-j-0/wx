using Zlink.Model.Contents;


namespace Zlink.ViewModel.content.LikesVMs
{
    public partial class LikesVM : BaseCRUDVM<Likes>
    {
        public LikesVM()
        {
        }

        protected override void InitVM()
        {
        }

        public override void DoAdd()
        {
            Entity.UserAvatarId = LoginUserInfo.PhotoId;
            Entity.UserId =new Guid(LoginUserInfo.UserId);
            base.DoAdd();
        }


        public override void DoEdit(bool updateAllFields = false)
        {
            //base.DoEdit(updateAllFields);
        }

        public override void DoDelete()
        {
            base.DoDelete();
        }

        public IQueryable<Likes> GetLikesByTarget(Guid targetId, string targetType) => DC.Set<Likes>().Where(x => x.TargetId == targetId && x.TargetType == targetType);
    }
}
