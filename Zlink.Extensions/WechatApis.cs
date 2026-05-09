using WalkingTec.Mvvm.Core;
using SixLabors.ImageSharp;
using System.Collections;
using System.Collections.Generic;

namespace Zlink.Extensions
{
    public class WechatApis
    {
        private const string cacheKeyPrefix = "wechat_api";
        private static object logLock = new object();
        private static void Log(string content)
        {
            Task.Run(() =>
            {
                lock (logLock)
                {
                    try
                    {
                        string str1 = Path.Combine(Directory.GetCurrentDirectory(), "WechatApisLogs");
                        if (!Directory.Exists(str1))
                            Directory.CreateDirectory(str1);
                        string path = Path.Combine(str1, DateTime.Now.ToString("yyyMMdd") + ".log");
                        if (!File.Exists(path))
                        {
                            FileStream fileStream = File.Create(path);
                            var bytes = Encoding.UTF8.GetBytes($"{DateTime.Now}:{content}\n");
                            fileStream.Write(bytes);
                            fileStream.Flush();
                            fileStream.Close();
                            fileStream.Dispose();
                        }
                        else
                        {
                            StreamWriter streamWriter = File.AppendText(path);
                            string str2 = content;
                            streamWriter.WriteLine($"{DateTime.Now}:{content}\n");
                            streamWriter.Flush();
                            streamWriter.Close();
                            streamWriter.Dispose();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                    }
                }
            });
        }
        private static HttpClient _httpClient;
        private static HttpClient Client
        {
            get
            {
                if(_httpClient == null)
                {
                    _httpClient = new HttpClient();
                }
                return _httpClient;
            }
        }
        /// <summary>
        /// 获取公众号或者小程序 的access_token
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="secret"></param>
        /// <param name="cache">缓存实例</param>
        /// <returns></returns>
        public static async Task<string> GetAccessToken(string appId, string secret, IDistributedCache cache = null)
        {
            var cache_key = $"{cacheKeyPrefix}access_token{appId}";
            var token = "";
            if(cache != null)
            {
                var bytes= cache.Get(cache_key);
                if(bytes != null)
                {
                    token = Encoding.UTF8.GetString(bytes);
                }
            }
            if(string.IsNullOrEmpty(token))
            {
                try
                {
                    string result1 = await Client.GetStringAsync($"https://api.weixin.qq.com/cgi-bin/token?grant_type=client_credential&appid={appId}&secret={secret}");
                    var dictionary = JsonSerializer.Deserialize<Dictionary<string, object>>(result1);
                    if (!dictionary.ContainsKey("access_token"))
                    {
                        return "";
                    }
                    token = dictionary["access_token"].ToString();
                    if (cache != null&& !string.IsNullOrWhiteSpace(token))
                    {
                        var bytes = Encoding.UTF8.GetBytes(token);
                        cache.Set(cache_key, bytes, new DistributedCacheEntryOptions { AbsoluteExpiration = DateTimeOffset.Now.AddSeconds(3600) });
                    }
                }
                catch (Exception ex)
                {
                    Log($"{ex.Message}\n{ex.StackTrace}");
                }
               
            }
            return token;
        }

        /// <summary>
        /// 获得jsapi_ticket
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="secret"></param>
        /// <param name="cache"></param>
        /// <param name="ticketType">ticket类型默认 jsapi</param>
        /// <returns></returns>
        public static async Task<string> GetTicket(string appId, string secret, IDistributedCache cache = null,string ticketType="jsapi")
        {
            try
            {
                var cache_key = $"{cacheKeyPrefix}_ticket_{appId}";
                var ticket = "";
                if (cache != null)
                {
                    var bytes = cache.Get(cache_key);
                    if (bytes != null)
                    {
                        ticket = Encoding.UTF8.GetString(bytes);
                    }
                }
                if (string.IsNullOrEmpty(ticket))
                {
                    var token = await GetAccessToken(appId, secret, cache);
                    if (!string.IsNullOrWhiteSpace(token))
                    {
                        string result1 = await Client.GetStringAsync($"https://api.weixin.qq.com/cgi-bin/ticket/getticket?access_token={token}&type={ticketType}");
                        var dictionary = JsonSerializer.Deserialize<Dictionary<string, object>>(result1);
                        if (!dictionary.ContainsKey("ticket"))
                        {
                            return "";
                        }
                        ticket = dictionary["ticket"].ToString();
                        if (cache != null && !string.IsNullOrWhiteSpace(ticket))
                        {
                            var bytes = Encoding.UTF8.GetBytes(ticket);
                            cache.Set(cache_key, bytes, new DistributedCacheEntryOptions { AbsoluteExpiration = DateTimeOffset.Now.AddSeconds(3600) });
                        }
                    }

                }
                return ticket;
            }
            catch (Exception ex)
            {
                Log($"{ex.Message}\n{ex.StackTrace}");
                return string.Empty;
            }
        }
        /// <summary>
        /// 生成小程序二维码
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="secret"></param>
        /// <param name="path">小程序的路径</param>
        /// <param name="cache">缓存实例</param>
        /// <returns></returns>
        public static async Task<byte[]> WxAppCode(string appId, string secret, string path, IDistributedCache cache=null)
        {
            try
            {
                if (string.IsNullOrEmpty(appId) || string.IsNullOrEmpty(secret))
                {
                    return new byte[0];
                }
                //判断以前是否已经生成过了。
                var fileName = Utils.GetMD5String($"{appId}{path}") + ".jpg";
                var qrpath = Path.Combine(Directory.GetCurrentDirectory(), "wxqrcode");
                var filePath = Path.Combine(qrpath, fileName);
                if (File.Exists(filePath))
                {
                    var data = await File.ReadAllBytesAsync(filePath);
                    return data;
                }
                var token = await GetAccessToken(appId, secret, cache);
                if (string.IsNullOrWhiteSpace(token))
                {
                    return new byte[0];
                }
                var req = new Dictionary<string, string>
                {
                    { "path", path }
                };
                HttpResponseMessage result2 = await Client.PostAsync($"https://api.weixin.qq.com/wxa/getwxacode?access_token={token}", new StringContent(JsonSerializer.Serialize(req)));
                if (result2.StatusCode == HttpStatusCode.OK)
                {
                    Stream result3 = result2.Content.ReadAsStreamAsync().Result;
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        if (!Directory.Exists(qrpath))
                            Directory.CreateDirectory(qrpath);
                        result3.CopyTo(memoryStream);
                        byte[] array = memoryStream.ToArray();
                        Image.Load(array).Save(filePath);
                        return array;
                    }
                }
                else
                {
                    Console.WriteLine(result2);
                    return new byte[0];
                }
            }
            catch (Exception ex)
            {
                Log($"{ex.Message}\n{ex.StackTrace}");
                return new byte[0];
            }
        }

        /// <summary>
        /// 获取公众号JSSDK 的url授权，在公众号网页中要使用微信的接口时需要先调用url授权
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="secret"></param>
        /// <param name="url"></param>
        /// <param name="cache"></param>
        /// <returns></returns>
        public static async Task<Dictionary<string, string>> GetJsSdkPackage(string appId, string secret, string url, IDistributedCache cache= null)
        {
            var ticket =await GetTicket(appId, secret, cache);
            if (ticket == null)
                return null;
            var result = new Dictionary<string, string>();
            var timestamp=DateTime.Now.GetTimeStamp().ToString();
            var nonceStr = DateTime.Now.Ticks.ToString();
            var parameters = new Hashtable
            {
                { "jsapi_ticket", ticket },
                { "noncestr", nonceStr },
                { "timestamp", timestamp },
                { "url", url }
            };
            var signature = CreateSha1(parameters);
            var dict = new System.Collections.Generic.Dictionary<string, string>
            {
                { "AppId", appId },
                { "Timestamp", timestamp },
                { "NonceStr", nonceStr },
                { "Signature", signature }
            };
            return dict; 


        }

        public static async Task<Dictionary<string, dynamic>> GetOauthAccessToken(string appId, string secret, string code)
        {
            var url = $"https://api.weixin.qq.com/sns/oauth2/access_token?appid={appId}&secret={secret}&code={code}&grant_type=authorization_code";
            var rsp=await Client.GetStringAsync(url);
            try
            {
                return JsonSerializer.Deserialize<Dictionary<string, dynamic>>(rsp);
            }
            catch (Exception ex)
            {
                Log($"{ex.Message}\n{ex.StackTrace}");
                return new Dictionary<string, dynamic>();
            }
        }


        /// <summary>
        /// sha1加密
        /// </summary>
        /// <returns></returns>
        private static string CreateSha1(Hashtable parameters)
        {
            var sb = new StringBuilder();
            var akeys = new ArrayList(parameters.Keys);
            akeys.Sort(ASCIISort.Create());

            foreach (var k in akeys)
            {
                if (parameters[k] != null)
                {
                    var v = (string)parameters[k];

                    if (sb.Length == 0)
                    {
                        sb.Append(k + "=" + v);
                    }
                    else
                    {
                        sb.Append("&" + k + "=" + v);
                    }
                }
            }
            var bytes=SHA1.Create().ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()));
            return string.Join("", bytes.Select(x => x.ToString("x2")));
        }
    }

    //
    // 摘要:
    //     ASCII字典排序
    public class ASCIISort : IComparer
    {
        //
        // 摘要:
        //     创建新的ASCIISort实例
        public static ASCIISort Create()
        {
            return new ASCIISort();
        }

        public int Compare(object x, object y)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(x.ToString());
            byte[] bytes2 = Encoding.ASCII.GetBytes(y.ToString());
            int num = bytes.Length;
            int num2 = bytes2.Length;
            int num3 = Math.Min(num, num2);
            for (int i = 0; i < num3; i++)
            {
                byte b = bytes[i];
                byte b2 = bytes2[i];
                if (b > b2)
                {
                    return 1;
                }

                if (b < b2)
                {
                    return -1;
                }
            }

            if (num == num2)
            {
                return 0;
            }

            if (num > num2)
            {
                return 1;
            }

            return -1;
        }
    }
}
