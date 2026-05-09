
namespace Zlink.Extensions
{
    public static class DateTimeExtension
    {
        /// <summary>
        /// 获取秒级时间戳
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static long GetTimeStamp(this DateTime dateTime)
        {
            DateTime dateTime1 = new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return (dateTime.Ticks - dateTime1.Ticks) / 10000L;
        }
    }
}
