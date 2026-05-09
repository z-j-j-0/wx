using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zlink.Model.Account;
using Zlink.Model.Company;
using Zlink.Model.Services;

namespace Zlink.ViewModel.ProjectManager.CustomerVisitsTableManager
{
    public class CustomerVisitsTableVMs : BaseVM
    {
        /// <summary>
        /// 客户管理表
        /// </summary>
        [Display(Name = "客户")]
        public Guid CustomerTableId { get; set; }
        /// <summary>
        /// 拜访人
        /// </summary>
        [Display(Name = "拜访人")]
        public Guid UserId { get; set; }
        /// <summary>
        /// 拜访日期
        /// </summary>
        [Display(Name = "拜访日期")]
        public DateTime VisitDate { get; set; }
        /// <summary>
        /// 拜访地址（默认单位地址）
        /// </summary>
        [Display(Name = "拜访地址")]
        [StringLength(200, ErrorMessage = "{0}长度不超过200")]
        public string Address { get; set; }
        /// <summary>
        /// 拜访主题
        /// </summary>
        [Display(Name = "拜访主题")]
        public string Visit_Theme { get; set; }
        /// <summary>
        /// 实际拜访人
        /// </summary>
        [Display(Name = "实际拜访人")]
        public Guid? Actual_UserId { get; set; }
        /// <summary>
        /// 实际拜访日期
        /// </summary>
        [Display(Name = "实际拜访日期")]
        public DateTime? Actual_VisitDate { get; set; }
        /// <summary>
        /// 拜访反馈
        /// </summary>
        [Display(Name = "拜访反馈")]
        public string FeedBack { get; set; }
        /// <summary>
        /// 下次拜访日期
        /// </summary>
        [Display(Name = "下次拜访日期")]
        public DateTime? Next_Visit { get; set; }
        /// <summary>
        /// 拜访备注
        /// </summary>
        [Display(Name = "拜访备注")]
        public string Remark { get; set; }

        /// <summary>
        /// 传ID过来是修改，否则新增
        /// </summary>
        public Guid? id { get; set; }
        /// <summary>
        /// 是否完成
        /// </summary>
        [Display(Name = "是否已拜访")]
        public bool? isFlag { get; set; } = false;
        public Result DoAdd()
        {
            var uid = new Guid(Wtm.LoginUserInfo.UserId);
            if (id.HasValue)
            {
                var item = DC.Set<VisitsTable>().FirstOrDefault(x => x.ID == id);
                if (item == null)
                {
                    return new Result(ResultCodes.ObjectNotFound, "数据不存在");
                }
                item.CustomerTableId = CustomerTableId;
                item.UserId = UserId;
                item.VisitDate = VisitDate;
                item.Address = Address;
                item.Visit_Theme = Visit_Theme;
                item.Actual_UserId = Actual_UserId;
                item.Actual_VisitDate = Actual_VisitDate;
                item.FeedBack = FeedBack;
                item.Next_Visit = Next_Visit;
                item.Remark = Remark;
                item.isFlag = isFlag;
                item.UpdateBy = Wtm.LoginUserInfo.Name;
                item.UpdateTime = DateTime.Now;
                DC.UpdateEntity(item);
                DC.SaveChanges();
                return new Result<dynamic> { Code = 0, Msg = "修改成功", Data = new { ID = item.ID } };
            }
            var req = new VisitsTable
            {
                CustomerTableId = CustomerTableId,
                UserId = UserId,
                VisitDate = VisitDate,
                Address = Address,
                Visit_Theme = Visit_Theme,
                Actual_UserId = Actual_UserId,
                Actual_VisitDate = Actual_VisitDate,
                FeedBack = FeedBack,
                Next_Visit = Next_Visit,
                Remark = Remark,
                isFlag = isFlag,
                CreateBy = Wtm.LoginUserInfo.Name,
                CreateTime = DateTime.Now,
            };
            DC.AddEntity(req);
            DC.SaveChanges();
            return new Result<dynamic> { Code = 0, Msg = "添加成功", Data = new { ID = req.ID } };
        }
     }
}
