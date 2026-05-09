using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zlink.Model.Services
{
    public class Result
    {
        /// <summary>
        /// 响应码 0 表示成功，其他的位失败 <see cref="ResultCodes"/>
        /// </summary>
        public int Code { get; set; }
        /// <summary>
        /// 错误的描述信息
        /// </summary>
        public string Msg { get; set; }
        public Result()
        {
            Code = 0;
            Msg = "成功";
        }

        public Result(int code, string msg = "")
        {
            Code = code;
            Msg = msg;
        }
    }
    public class Result<T> : Result
    {
        public T Data { get; set; }
        public Result() : base()
        {
        }
        public Result(int code, string msg = "") : base(code, msg)
        {

        }
    }

    public class ResultPaged<T> : Result
    {
        public ResultPaged() : base()
        {
        }
        public ResultPaged(int code, string msg = "") : base(code, msg)
        {

        }
        public long Count { get; set; }

        public int Page { get; set; }

        public int PageCount { get; set; }

        public List<T> Data { get; set; }
    }
    public class ResultPaged2 : Result
    {
        public ResultPaged2() : base()
        {
        }
        public ResultPaged2(int code, string msg = "") : base(code, msg)
        {

        }
        public long Count { get; set; }

        public int Page { get; set; }

        public int PageCount { get; set; }

        public dynamic Data { get; set; }
    }
}
