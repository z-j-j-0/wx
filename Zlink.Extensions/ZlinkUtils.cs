namespace Zlink.Extensions
{
    public class ZlinkUtils
    {
        /// <summary>
        /// 反射获取类信息
        /// </summary>
        /// <param name="assemblyName">程序集名称</param>
        /// <param name="className">类名</param>
        /// <returns></returns>
        public static Type GetAbsolutePath(string assemblyName, string className)
        {
            Assembly assembly = Assembly.Load(new AssemblyName(assemblyName));
            Type type = assembly.GetType(className);
            return type;
        }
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
        /// <summary>
        /// 获取两个经纬度之间的距离
        /// </summary>
        /// <param name="lat1"></param>
        /// <param name="lng1"></param>
        /// <param name="lat2"></param>
        /// <param name="lng2"></param>
        /// <returns></returns>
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

        /// <summary>
        /// 经纬度逆向解析地址
        /// </summary>
        /// <param name="key"></param>
        /// <param name="lat"></param>
        /// <param name="lng"></param>
        /// <returns></returns>
        public static async Task<string> GetAddressByLocation(string key, decimal lat, decimal lng)
        {
            if (lat == 0 || lng == 0)
            {
                return "";
            }

            try
            {
                HttpClient client = new HttpClient();
                var url = $"https://apis.map.qq.com/ws/geocoder/v1/?location={lat},{lng}&key={key}&output=json";
                var s = await client.GetStringAsync(url);
                var rsp = JsonSerializer.Deserialize<Dictionary<string,dynamic>>(s);
                if (rsp.ContainsKey("result"))
                {
                    return rsp["result"].address;
                }
                return "";
            }
            catch (Exception)
            {
                return "";
            }
        }
    }
}
