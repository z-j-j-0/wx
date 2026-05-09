using Microsoft.AspNetCore.Cors.Infrastructure;
using QRCoder;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Bmp;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;
using Zlink.Model;
using Zlink.Model.Configs;

namespace Wtm.Extensions
{
    public class Helpers
    {
        /// <summary>
        /// 返回图片base64编码
        /// </summary>
        /// <param name="sn"></param>
        /// <returns></returns>
        public static string GetQr(string sn)
        {
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode($"{sn}", QRCodeGenerator.ECCLevel.Q);
            var qrCode = new BitmapByteQRCode(qrCodeData);
            var qrCodeAsBitmapByteArr = qrCode.GetGraphic(20);
            return Convert.ToBase64String(qrCodeAsBitmapByteArr);
        }
        public static async Task<byte[]> WxAppCode(string wxAppid,string wxSecret,string path)
        {
           
            var fileName = Utils.GetMD5String($"{wxAppid}{path}") + ".jpg";
            var qrpath = Path.Combine(Directory.GetCurrentDirectory(), "wxqrcode");
            var filePath = Path.Combine(qrpath, fileName);
            if (File.Exists(filePath))
            {
                var data= await File.ReadAllBytesAsync(filePath);
                return data;
            }

            HttpClient httpClient = new HttpClient();
            string result1 = await httpClient.GetStringAsync($"https://api.weixin.qq.com/cgi-bin/token?grant_type=client_credential&appid={wxAppid}&secret={wxSecret}");
            var dictionary = JsonSerializer.Deserialize<Dictionary<string, object>>(result1);
            if (!dictionary.ContainsKey("access_token"))
                return new byte[0];
            var req = new Dictionary<string, string>();
            req.Add("path",path);
            HttpResponseMessage result2 = await httpClient.PostAsync($"https://api.weixin.qq.com/wxa/getwxacode?access_token={ dictionary["access_token"]}", new StringContent(JsonSerializer.Serialize(req)));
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

        /// <summary>
        /// Gip压缩成bse64
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string ZipAndBase64Encode(string input)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(input);
            MemoryStream inputms = new MemoryStream(buffer);
            MemoryStream outputms = new MemoryStream();
            using (GZipStream zip = new GZipStream(outputms, CompressionMode.Compress))
            {
                inputms.CopyTo(zip);
            }
            byte[] rv = outputms.ToArray();
            inputms.Dispose();
            return Convert.ToBase64String(rv);
        }
        /// <summary>
        /// Gip解压
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static byte[] UnZipAndBase64Decode(string input)
        {
            byte[] inputstr = Convert.FromBase64String(input);
            MemoryStream inputms = new MemoryStream(inputstr);
            MemoryStream outputms = new MemoryStream();
            using (GZipStream zip = new GZipStream(inputms, CompressionMode.Decompress))
            {
                zip.CopyTo(outputms);
            }
            byte[] rv = outputms.ToArray();
            outputms.Dispose();
            return rv;
        }
        private const double EARTH_RADIUS = 6378137;//地球半径
        private static double rad(double d)
        {
            return d * Math.PI / 180.0;
        }

        public static double GetDistance(double lat1, double lng1, double lat2, double lng2)
        {
            double radLat1 = rad(lat1);
            double radLat2 = rad(lat2);
            double a = radLat1 - radLat2;
            double b = rad(lng1) - rad(lng2);

            double s = 2 * Math.Asin(Math.Sqrt(Math.Pow(Math.Sin(a / 2), 2) +
             Math.Cos(radLat1) * Math.Cos(radLat2) * Math.Pow(Math.Sin(b / 2), 2)));
            s = s * EARTH_RADIUS;
            s = Math.Round(s * 10000) / 10000;
            return Math.Abs(s);
        }

        public static async Task<string> GetAddressByLocation(string key,decimal lat,decimal lng)
        {
            if(lat == 0 || lng == 0)
            {
                return "";
            }

            try
            {
                HttpClient client = new HttpClient();
                var url = $"https://apis.map.qq.com/ws/geocoder/v1/?location={lat},{lng}&key={key}&output=json";
                var s = await client.GetStringAsync(url);
                var rsp = JsonSerializer.Deserialize<GeocoderRsp>(s);
                if (string.IsNullOrWhiteSpace(rsp.result?.address))
                {
                    return "";
                }
                return rsp.result?.address;
            }
            catch (Exception)
            {
                return "";
            }
        }
        public static bool PasswordValid(string password)
        {
            var reg = new Regex(@"^(?=.*[a-zA-Z])(?=.*\d)(?=.*[~!@#$%^&*()_+`\-={}:"";'<>?,./]).{8,16}$");
            if (!reg.IsMatch(password))
            {
                return false;
            }
            // 检查密码是否包含连续的数字
            int consecutiveDigitsCount = 0;
            int consecutiveDigitsCount2 = 0;

            var last = 0;
            for (int i = 0; i < password.Length; i++)
            {
                if (Char.IsDigit(password[i]))
                {
                    var s = int.Parse(password[i].ToString());
                    if (last == s)
                    {
                        consecutiveDigitsCount2++;
                    }
                    else {
                        consecutiveDigitsCount2 = 0;
                    }
                    if (Math.Abs(last - s) == 1)
                    {
                        consecutiveDigitsCount++;
                    }
                    else {
                        consecutiveDigitsCount = 0;
                    }
                    last = s;
                }
                else
                {
                    consecutiveDigitsCount = 0;
                }
                if (consecutiveDigitsCount >= 3 || consecutiveDigitsCount2 >= 3)
                {
                    return false;
                }
            }
            return true;
        }

    }
}
