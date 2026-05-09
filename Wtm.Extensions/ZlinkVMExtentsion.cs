using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WalkingTec.Mvvm.Mvc;
using Zlink.Model;
using Zlink.Model.Intership;

namespace Wtm.Extensions
{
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

        public static OrganizationUser MyOrganization(this BaseVM self)
        {
            if (self.Wtm.LoginUserInfo != null)
                return self.Wtm.DC.Set<OrganizationUser>().AsNoTracking().Include(x => x.Organization).FirstOrDefault(x => x.ID == new Guid(self.Wtm.LoginUserInfo.UserId));
            return null;
        }
        public static OrganizationUser MyOrganization(this BaseSearcher self)
        {
            if (self.Wtm.LoginUserInfo != null)
                return self.Wtm.DC.Set<OrganizationUser>().AsNoTracking().Include(x => x.Organization).FirstOrDefault(x => x.ID == new Guid(self.Wtm.LoginUserInfo.UserId));
            return null;
        }
        public static OrganizationUser MyOrganization(this BaseApiController self)
        {
            if (self.Wtm.LoginUserInfo != null)
                return self.Wtm.DC.Set<OrganizationUser>().AsNoTracking().Include(x => x.Organization).FirstOrDefault(x => x.ID == new Guid(self.Wtm.LoginUserInfo.UserId));
            return null;
        }
        public static OrganizationUser MyOrganization(this BaseController self)
        {
            if (self.Wtm.LoginUserInfo != null)
                return self.Wtm.DC.Set<OrganizationUser>().AsNoTracking().Include(x => x.Organization).FirstOrDefault(x => x.ID == new Guid(self.Wtm.LoginUserInfo.UserId));
            return null;
        }
        public static List<Guid> GetMySchools(this BaseVM self)
        {
            if (self.Wtm.LoginUserInfo == null)
                return null;
            var str = self.Cache.Get<string>($"{self.Wtm.LoginUserInfo.ITCode}_eduuserconfig");
            if (string.IsNullOrWhiteSpace(str))
            {
                str = self.DC.Set<EduUserConfig>().FirstOrDefault(x => x.UserId == new Guid(self.Wtm.LoginUserInfo.UserId))?.Organizations;
                if (!string.IsNullOrWhiteSpace(str))
                {
                    self.Cache.Add($"{self.Wtm.LoginUserInfo.ITCode}_eduuserconfig", str);
                }
            }
            var organizationLsit = string.IsNullOrWhiteSpace(str) ? null : str.Split(",").Select(x => new Guid(x)).ToList();
            return organizationLsit;
        }
        /**20221115 判断学校类型---lsl
        * 1.当前类型是二级学院---高职学校
        * 2.当前类型是学校
        * 2.1-高职机构---高职学校
        * 2.2-中职机构
        * 2.2.1上级是教育厅-直属学校
        * 2.2.2否则上级不是教育厅-非直属学校
        * */
        public static OrganizationSchoolTypes? GetSchoolsType(this BaseSearcher self)
        {
            if (self.Wtm.LoginUserInfo == null)
            {
                return null;
            }
            else {
                var type = OrganizationSchoolTypes.fzsSchool;
                if (self.Wtm.LoginUserInfo.Organization == OrganizationEnum.HighSchool)
                {
                    //1.高职
                    type = OrganizationSchoolTypes.HightSchool;
                }
                else if (self.Wtm.LoginUserInfo.Organization == OrganizationEnum.SubSchool)
                {
                    //2.二级学院所属的学校为高职
                    type = OrganizationSchoolTypes.HightSchool;
                }
                else {
                    //中职学校
                    //教育厅(第一级)的id为：
                    var topId = self.DC.Set<Organization>().AsNoTracking().CheckNull(x => x.ParentId).Select(x => x.ID).FirstOrDefault();
                    if (self.Wtm.LoginUserInfo.ParentOrganizationId == topId)
                    {
                        //说明由教育厅管辖--直属中职
                        type = OrganizationSchoolTypes.zsSchool;
                    }
                    else {
                        //非直属中职
                        type = OrganizationSchoolTypes.fzsSchool;
                    }
                }
                return type;
            }
               
        }
        public static OrganizationSchoolTypes? GetSchoolsType(this BaseVM self)
        {
            if (self.Wtm.LoginUserInfo == null)
            {
                return null;
            }
            else
            {
                var type = OrganizationSchoolTypes.fzsSchool;
                if (self.Wtm.LoginUserInfo.Organization == OrganizationEnum.HighSchool)
                {
                    //1.高职
                    type = OrganizationSchoolTypes.HightSchool;
                }
                else if (self.Wtm.LoginUserInfo.Organization == OrganizationEnum.SubSchool)
                {
                    //2.二级学院所属的学校为高职
                    type = OrganizationSchoolTypes.HightSchool;
                }
                else
                {
                    //中职学校
                    //教育厅(第一级)的id为：
                    var topId = self.DC.Set<Organization>().AsNoTracking().CheckNull(x => x.ParentId).Select(x => x.ID).FirstOrDefault();
                    if (self.Wtm.LoginUserInfo.ParentOrganizationId == topId)
                    {
                        //说明由教育厅管辖--直属中职
                        type = OrganizationSchoolTypes.zsSchool;
                    }
                    else
                    {
                        //非直属中职
                        type = OrganizationSchoolTypes.fzsSchool;
                    }
                }
                return type;
            }

        }
    }
}
