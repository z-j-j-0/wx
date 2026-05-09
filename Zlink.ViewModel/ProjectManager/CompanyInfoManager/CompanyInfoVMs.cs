using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zlink.Model.Company;
using Zlink.Model.Services;

namespace Zlink.ViewModel.ProjectManager.CompanyInfoManager
{
    public class CompanyInfoVMs : BaseVM
    {
        /// <summary>
        /// 单位名称
        /// </summary>
        [Display(Name = "名称")]
        [StringLength(255, ErrorMessage = "{0}长度不超过255")]
        public string Name { get; set; }
        /// <summary>
        /// 单位地址
        /// </summary>
        [Display(Name = "地址")]
        [StringLength(255, ErrorMessage = "{0}长度不超过255")]
        public string Address { get; set; }
        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "类型")]
        public CustomerType Type { get; set; }
        /// <summary>
        /// 传ID过来是修改，否则新增
        /// </summary>
        public Guid? id { get; set; }
        public Result DoAdd()
        {
            var uid = new Guid(Wtm.LoginUserInfo.UserId);
            if (id.HasValue)
            {
                var item = DC.Set<CompanyInfo>().FirstOrDefault(x => x.ID == id);
                if (item == null)
                {
                    return new Result(ResultCodes.ObjectNotFound, "数据不存在");
                }
                item.Name = Name;
                item.Address = Address;
                item.Type = Type;
                item.UpdateBy = Wtm.LoginUserInfo.Name;
                item.UpdateTime = DateTime.Now;
                DC.UpdateEntity(item);
                DC.SaveChanges();
                return new Result<dynamic> { Code = 0, Msg = "修改成功", Data = new { ID = item.ID } };
            }
            var req = new CompanyInfo
            {
                Name = Name,
                Address = Address,
                Type = Type,
                CreateBy = Wtm.LoginUserInfo.Name,
                CreateTime = DateTime.Now,
            };
            DC.AddEntity(req);
            DC.SaveChanges();
            return new Result<dynamic> { Code = 0, Msg = "添加成功", Data = new { ID = req.ID } };
        }
    }
}
