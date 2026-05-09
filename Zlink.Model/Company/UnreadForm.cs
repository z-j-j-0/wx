using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model.Company
{
    /// <summary>
    /// 创建一个未读表
    /// </summary>
    public class UnreadForm : BasePoco
    {
        /// <summary>
        /// 父表id
        /// </summary>
        public Guid ParentId { get; set; }
        /// <summary>
        /// 父表名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 父表类型
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 父表流程状态
        /// </summary>
        public string Status { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public string userId { get; set; }
        /// <summary>
        /// 是否已读
        /// </summary>
        public bool IsRead { get; set; }
    }
}
