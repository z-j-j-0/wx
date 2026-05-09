using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zlink.Model.Services
{
    public class ResultCodes
    {
        /// <summary>
        /// 成功
        /// </summary>
        public static readonly int Success = 0;
        /// <summary>
        /// 参数错误
        /// </summary>
        public static readonly int ParameterErr = 1;
        /// <summary>
        /// 数据未找到
        /// </summary>
        public static readonly int ObjectNotFound = 2;
        /// <summary>
        /// 状态错误
        /// </summary>
        public static readonly int StateError = 10;
        /// <summary>
        /// 找不到用户
        /// </summary>
        public static readonly int UserNotFound = 20;
        /// <summary>
        /// 用户无效
        /// </summary>
        public static readonly int UserInvalid = 22;
        /// <summary>
        /// 数据已存在
        /// </summary>
        public static readonly int DataExist = 23;
        /// <summary>
        /// 系统异常
        /// </summary>
        public static readonly int SystemErr = 99;
        /// <summary>
        /// 未授权
        /// </summary>
        public static readonly int UnAuth = 401;
        
        /// <summary>
        /// 未登录
        /// </summary>
        public static readonly int Forbid = 403;
        /// <summary>
        /// 授权错误
        /// </summary>
        public static readonly int LicenseError = 1000;
        /// <summary>
        /// 网络错误
        /// </summary>
        public static readonly int NetworkError = 500;
        public static readonly int PasswordExpired = 9901;
        /// <summary>
        /// code授权
        /// </summary>
        public static readonly int Codes = 10000;

    }
}
