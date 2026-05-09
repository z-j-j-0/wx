using WalkingTec.Mvvm.Core;

namespace Zlink.Extensions
{
    public static class StringExtension
    {
        /// <summary>
        /// Hex 字符串转成byte[]数组
        /// </summary>
        /// <param name="hexString"></param>
        /// <returns></returns>
        public static byte[] strToToHexByte(this string hexString)
        {
            hexString = hexString.Replace(" ", "");
            if (hexString.Length % 2 != 0)
                hexString += "0";
            byte[] numArray = new byte[hexString.Length / 2];
            for (int index = 0; index < numArray.Length; ++index)
            {
                string str = hexString.Substring(index * 2, 2);
                str.Trim();
                if (str.Length == 2)
                    numArray[index] = Convert.ToByte(str, 16);
            }
            return numArray;
        }
        /// <summary>
        /// 解码Base64
        /// </summary>
        /// <param name="result"></param>
        /// <param name="encode"></param>
        /// <returns></returns>
        public static string DecodeBase64(this string result, Encoding encode)
        {
            byte[] numArray = Convert.FromBase64String(result);
            try
            {
                return encode.GetString(numArray);
            }
            catch
            {
                return result;
            }
        }

        /// <summary>
        /// 判断字符串是不是都是数字
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static bool IsNumeric(this string str)
        {
            if (str == null || str.Length == 0)
                return false;
            foreach (var item in str)
            {
                if (item < 48 || item > 57)
                    return false;
            }
            return true;
        }
        /// <summary>
        /// 判断字符串是不是中国公民身份证
        /// </summary>
        /// <param name="idCardNumber"></param>
        /// <returns></returns>
        public static bool IsChinaID(this string idCardNumber)
        {
            string str = idCardNumber;
            try
            {
                if (str.Length != 18)
                    return false;
                long result1 = 0;
                //数字验证
                //数字验证
                if (!long.TryParse(str.Remove(17), out result1) || result1 < Math.Pow(10.0, 16.0) || !long.TryParse(str.Replace('x', '0').Replace('X', '0'), out result1) || "11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x83x91".IndexOf(str.Remove(2)) == -1)
                    return false;
                string s = str.Substring(6, 8).Insert(6, "-").Insert(4, "-");
                DateTime time = new DateTime();
                if (!DateTime.TryParse(s,out time))
                    return false;
                string[] strArray1 = "1,0,x,9,8,7,6,5,4,3,2".Split(',', StringSplitOptions.None);
                string[] strArray2 = "7,9,10,5,8,4,2,1,6,3,7,9,10,5,8,4,2".Split(',', StringSplitOptions.None);
                char[] charArray = str.Remove(17).ToCharArray();
                int a = 0;
                for (int index = 0; index < 17; ++index)
                    a += int.Parse(strArray2[index]) * int.Parse(charArray[index].ToString());
                int result3 = -1;
                Math.DivRem(a, 11, out result3);
                return !(strArray1[result3] != str.Substring(17, 1).ToLower());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
        /// <summary>
        /// 从身份证号中提取生日和性别和年龄（周岁）
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static (DateTime birthDay, GenderEnum gender,int age) ParseChinaIdNo(this string str)
        {
            if (!str.IsChinaID())
            {
                throw new ArgumentException($"{str}不是有效的身份证号码");
            }
            string birth = str.Substring(6, 8).Insert(6, "-").Insert(4, "-");
            DateTime time = DateTime.Parse(birth);
            int c = int.Parse(str.Substring(str.Length - 2, 1));
            GenderEnum gender = c % 2 == 0 ? GenderEnum.Female : GenderEnum.Male;
            var age = CalculateAge(time, DateTime.Now);
            return (time, gender,age.year);
        }
        /// <summary>
        /// 计算年龄
        /// </summary>
        /// <param name="start">出生日期</param>
        /// <param name="end">截止日期</param>
        /// <returns></returns>
        public static (int year, int month, int day) CalculateAge(DateTime start, System.DateTime end)
        {
            int year, month, day;

            day = end.Day - start.Day;
            if (day < 0)
            {
                day += System.DateTime.DaysInMonth(start.Year, start.Month);
                start = start.AddMonths(1);
            }
            //计算：月
            month = end.Month - start.Month;
            if (month < 0)
            {
                month += 12;
                start = start.AddYears(1);
            }
            //计算：年
            year = end.Year - start.Year;

            return (year, month, day);
        }
    }
}
