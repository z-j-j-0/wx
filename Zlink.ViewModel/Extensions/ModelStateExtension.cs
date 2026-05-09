namespace Zlink.Extensions
{
    public static class ModelStateExtension
    {
        /// <summary>
        /// 获取ModelState的报错信息
        /// </summary>
        /// <param name="self"></param>
        /// <returns></returns>
        public static List<string> GetErrorString(this ModelStateDictionary self)
        {
            List<string> stringList = new List<string>();
            foreach (var item in self.Values)
            {
                if (item.ValidationState == ModelValidationState.Invalid)
                {
                    var err = item.Errors.FirstOrDefault();
                    if (err != null)
                    {
                        stringList.Add(err.ErrorMessage);
                    }
                }
            }
            return stringList;
        }
    }
}
