using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model.Company
{
    /// <summary>
    /// 客户的历史数据，可以存放各种类型,
    /// <code>
    ///     //使用示例：存储数据
    ///     var log=StudentHistoryData.GetHistoryData(studentid,Entity);
    ///     DC.Add(log);
    ///     DC.SaveChange();
    ///     //取数据：
    ///     var list = DC.Set&lt;StudentHistoryData&gt;().AsNoTracking().Where(x => x.StudentId == Entity.StudentId &amp;&amp; x.DataType == Entity.GetType().FullName).ToList()
    ///     .Select(x => new RegistationHistory { CreateTime = x.CreateTime, Id = x.ID, Data = x.GetDataEntity&lt;Registration&gt;()}).ToList();;
    /// </code>
    /// </summary>
    public class CustomerHistoryData : BasePoco
    {
        /// <summary>
        /// 客户表的id，CustomerTable
        /// </summary>
        public Guid CustomerTableId { get; set; }
        public CustomerTable CustomerTable { get; set; }
        /// <summary>
        /// 数据的类型，填入typeof(T).FullName
        /// 比如存入学生的就业信息的时候，DataType=typeof(Registration).FullName
        /// </summary>
        [StringLength(100)]
        public string DataType { get; set; }
        /// <summary>
        /// 存入旧数据的是Json 序列化的数据，序列化的时候注意对象的循环引用。
        /// </summary>
        public string JsonData { get; set; }
        /// <summary>
        /// 存入新数据的是Json 序列化的数据，序列化的时候注意对象的循环引用。
        /// </summary>
        public string NewJsonData { get; set; }

        /// <summary>
        /// 生成一条随时保存的历史数据，pc端的保存或者提交也都是用这个("学生id","旧的数据","传入类型对应的新的数据","操作人")
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="studentId"></param>
        /// <param name="data"></param>
        /// <param name="data2"></param>
        /// <param name="UserMame"></param>
        /// <returns></returns>
        public static CustomerHistoryData GetHistoryData<T>(Guid customertableId, T data, CustomerTable? data2, string UserMame)
        {
            return new CustomerHistoryData { CustomerTableId = customertableId, DataType = typeof(T).FullName, JsonData = JsonSerializer.Serialize(data), NewJsonData = JsonSerializer.Serialize(data2), CreateTime = DateTime.Now, CreateBy = UserMame };
        }
        /// <summary>
        /// 从历史数据表中还原老数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <returns></returns>
        public T GetDataEntity<T>()
        {
            return JsonSerializer.Deserialize<T>(JsonData);
        }
        /// <summary>
        /// 从历史数据表中还原随时保存New数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <returns></returns>
        public T GetDataNewEntity<T>()
        {
            return JsonSerializer.Deserialize<T>(NewJsonData);
        }
    }
}
