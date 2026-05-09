using System;
using System.Collections.Generic;
using System.Linq;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WalkingTec.Mvvm.Mvc;
using Zlink.Model.Intership;

namespace Wtm.Extensions
{
    public static class BaseControllerExtension
    {
        public static FResult FRModelStateInvalid(this BaseController self)
        {
            List<string> stringList = new List<string>();
            ErrorObj errorJson = self.ModelState.GetErrorJson();
            if (errorJson.Message != null)
                stringList.AddRange(errorJson.Message);
            if (errorJson.Form != null)
                stringList.AddRange(errorJson.Form.Select(x => x.Value));
            FResult fresult = self.FFResult();
            fresult.ContentBuilder.Append("layer.alert('',{title:'表单校验失败',content:'" + string.Join("<br/>", stringList) + "'});");
            return fresult;
        }

        public static FResult RefreshPage(this FResult self)
        {
            self.ContentBuilder.Append("$('.layui-icon-refresh-3').click();");
            return self;
        }
        public static List<Guid> GetMySchools(this BaseController self)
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
    }
}
