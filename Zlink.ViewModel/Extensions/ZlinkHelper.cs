



namespace Zlink.Extensions
{
    public class ZlinkHelper
    {
       
        ///// <summary>
        ///// 小程序页面的二维码
        ///// </summary>
        ///// <param name="wxAppid"></param>
        ///// <param name="wxSecret"></param>
        ///// <param name="path"></param>
        ///// <returns></returns>
        //public static async Task<byte[]> WxAppCode(string wxAppid, string wxSecret, string path)
        //{

        //    var fileName = Utils.GetMD5String($"{wxAppid}{path}") + ".jpg";
        //    var qrpath = Path.Combine(Directory.GetCurrentDirectory(), "wxqrcode");
        //    var filePath = Path.Combine(qrpath, fileName);
        //    if (File.Exists(filePath))
        //    {
        //        var data = await File.ReadAllBytesAsync(filePath);
        //        return data;
        //    }

        //    HttpClient httpClient = new HttpClient();
        //    string result1 = await httpClient.GetStringAsync($"https://api.weixin.qq.com/cgi-bin/token?grant_type=client_credential&appid={wxAppid}&secret={wxSecret}");
        //    var dictionary = JsonSerializer.Deserialize<Dictionary<string, object>>(result1);
        //    if (!dictionary.ContainsKey("access_token"))
        //        return new byte[0];
        //    var req = new Dictionary<string, string>();
        //    req.Add("path", path);
        //    HttpResponseMessage result2 = await httpClient.PostAsync($"https://api.weixin.qq.com/wxa/getwxacode?access_token={dictionary["access_token"]}", new StringContent(JsonSerializer.Serialize(req)));
        //    if (result2.StatusCode == HttpStatusCode.OK)
        //    {
        //        Stream result3 = result2.Content.ReadAsStreamAsync().Result;
        //        using (MemoryStream memoryStream = new MemoryStream())
        //        {
        //            if (!Directory.Exists(qrpath))
        //                Directory.CreateDirectory(qrpath);
        //            result3.CopyTo(memoryStream);
        //            byte[] array = memoryStream.ToArray();
        //            Image.Load(array).Save(filePath);
        //            return array;
        //        }
        //    }
        //    else
        //    {
        //        Console.WriteLine(result2);
        //        return new byte[0];
        //    }
        //}
    }
}
