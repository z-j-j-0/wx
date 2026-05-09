namespace Zlink.Extensions
{
    public static class ByteExtensions
    {
        /// <summary>
        /// 转成HEX字符串
        /// </summary>
        /// <param name="src"></param>
        /// <returns></returns>
        public static string bytesToHexString(this byte[] src)
        {
            StringBuilder stringBuilder = new StringBuilder();
            if (src == null || src.Length == 0)
                return null;
            for (int index = 0; index < src.Length; ++index)
            {
                string @string = (src[index] & byte.MaxValue).ToString("X2");
                if (@string.Length < 2)
                    stringBuilder.Append(0);
                stringBuilder.Append(@string);
            }
            return stringBuilder.ToString();
        }
    }
}
