namespace Zlink.Extensions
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
    }
}
