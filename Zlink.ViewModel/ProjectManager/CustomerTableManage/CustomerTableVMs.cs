
using System;
using System.Linq;
using System.Text;
using System.Text.Json;
using Zlink.Model.Company;
using Zlink.Model.Services;

namespace Zlink.ViewModel.ProjectManager.CustomerTableManage
{
    public class CustomerTableVMs : BaseVM
    {
        /// <summary>
        /// 单位管理表
        /// </summary>
        [Display(Name = "单位名称")]
        public Guid CompanyInfoId { get; set; }
        /// <summary>
        /// 联系人
        /// </summary>
        [Display(Name = "联系人")]
        [StringLength(50, ErrorMessage = "{0}长度不超过50")]
        public string Name { get; set; }
        /// <summary>
        /// 联系方式
        /// </summary>
        [Display(Name = "联系方式")]
        [StringLength(100, ErrorMessage = "{0}长度不超过100")]
        public string Phone { get; set; }
        /// <summary>
        /// 所在部门
        /// </summary>
        [Display(Name = "所在部门")]
        [StringLength(100, ErrorMessage = "{0}长度不超过100")]
        public string Department { get; set; }
        /// <summary>
        /// 职位
        /// </summary>
        [Display(Name = "职位")]
        [StringLength(200, ErrorMessage = "{0}长度不超过200")]
        public string Position { get; set; }
        /// <summary>
        /// 客户档案
        /// </summary>
        [Display(Name = "客户档案")]
        public string Customer_level { get; set; }
        /// <summary>
        /// 客户档级
        /// </summary>
        [Display(Name = "客户档级")]
        public CustomerRankType CustomersType { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remark { get; set; }

        /// <summary>
        /// 传ID过来是修改，否则新增
        /// </summary>
        public Guid? id { get; set; }

        public Result DoAdd()
        {
            //1.判断是否存在id
            //2.存在则修改，并且生成留痕记录，留痕记录需不需要判断有修改信息再调用？目前只要是修改就添加留痕
            //3.否则新增
            var uid = new Guid(Wtm.LoginUserInfo.UserId);
            if (id.HasValue)
            {
                var item = DC.Set<CustomerTable>().Include(x => x.CompanyInfo).FirstOrDefault(x => x.ID == id);
                if (item == null)
                {
                    return new Result(ResultCodes.ObjectNotFound, "数据不存在");
                }
                var OldItem = JsonSerializer.Serialize(item);
                item.CompanyInfoId = CompanyInfoId;
                item.Name = Name;
                item.Phone = Phone;
                item.Department = Department;
                item.Position = Position;
                item.Customer_level = Customer_level;
                item.CustomersType = CustomersType;
                item.Remark = Remark;
                item.UpdateBy = Wtm.LoginUserInfo.Name;
                item.UpdateTime = DateTime.Now;
                DC.UpdateEntity(item);
                //添加留痕
                var old = JsonSerializer.Deserialize<CustomerTable>(OldItem);
                var log2 = CustomerHistoryData.GetHistoryData(item.ID, old, item, Wtm.LoginUserInfo.Name);
                DC.AddEntity(log2);
                DC.SaveChanges();
                return new Result<dynamic> { Code = 0, Msg = "修改成功", Data = new { ID = item.ID } };
            }
            var req = new CustomerTable
            {
                CompanyInfoId = CompanyInfoId,
                Name = Name,
                Phone = Phone,
                Department = Department,
                Position = Position,
                Customer_level = Customer_level,
                CustomersType = CustomersType,
                Remark = Remark,
                CreateBy = Wtm.LoginUserInfo.Name,
                CreateTime = DateTime.Now,
            };
            DC.AddEntity(req);
            DC.SaveChanges();
            return new Result<dynamic> { Code = 0, Msg = "添加成功", Data = new { ID = req.ID } };
        }
    }
}
