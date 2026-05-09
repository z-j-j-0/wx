namespace Zlink.Extensions
{
    /// <summary>
    /// 获取当前用户类型，
    /// 在VM、Controller、Searcher中调用 this.GetCurrentUser<T>() 获取当前登录的用户
    /// </summary>
    public static class ZlinkVMExtentsion
    {
        public static T GetCurrentUser<T>(this BaseVM self) where T : FrameworkUserBase
        {
            if (self.Wtm.LoginUserInfo != null)
                return self.Wtm.DC.Set<T>().AsNoTracking().FirstOrDefault(x => x.ID == new Guid(self.Wtm.LoginUserInfo.UserId));
            return null;
        }
        public static T GetCurrentUser<T>(this BaseSearcher self) where T : FrameworkUserBase
        {
            if (self.Wtm.LoginUserInfo != null)
                return self.Wtm.DC.Set<T>().AsNoTracking().FirstOrDefault(x => x.ID == new Guid(self.Wtm.LoginUserInfo.UserId));
            return null;
        }
        public static T GetCurrentUser<T>(this BaseApiController self) where T : FrameworkUserBase
        {
            if (self.Wtm.LoginUserInfo != null)
                return self.Wtm.DC.Set<T>().AsNoTracking().FirstOrDefault(x => x.ID == new Guid(self.Wtm.LoginUserInfo.UserId));
            return null;
        }
        public static T GetCurrentUser<T>(this BaseController self) where T : FrameworkUserBase
        {
            if (self.Wtm.LoginUserInfo != null)
                return self.Wtm.DC.Set<T>().AsNoTracking().FirstOrDefault(x => x.ID == new Guid(self.Wtm.LoginUserInfo.UserId));
            return null;
        }
      
    }
}
