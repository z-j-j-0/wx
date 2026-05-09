using NPOI.SS.Formula.Functions;
using System;
using System.Linq;
using System.Text;
using Zlink.Model.Account;
using Zlink.Model.Company;
using Zlink.Model.Services;
using Zlink.ViewModel.Company.IndustryOpportunityVMs;

namespace Zlink.ViewModel.ProjectManager.IndustryOpportunityManage
{
    public class BusinessOpportunityVMs : BaseVM
    {
        /// <summary>
        /// 机会名称
        /// </summary>
        [Display(Name = "机会名称")]
        [StringLength(255, ErrorMessage = "{0}长度不超过255")]
        public string Name { get; set; }
        /// <summary>
        /// 来源 （可下拉客户选择，可手填）
        /// </summary>
        [Display(Name = "来源")]
        [StringLength(255, ErrorMessage = "{0}长度不超过255")]
        public string Source { get; set; }
        /// <summary>
        /// 机会阶段
        /// </summary>
        [Display(Name = "机会阶段")]
        public ProjectStatic? Type { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        [Display(Name = "类型")]
        public ProjectTypes? Types { get; set; }
        /// <summary>
        /// 单位管理表
        /// </summary>
        [Display(Name = "单位名称")]
        public Guid? CompanyInfoId { get; set; }
        /// <summary>
        /// 联系人
        /// </summary>
        [Display(Name = "联系人")]
        [StringLength(50, ErrorMessage = "{0}长度不超过50")]
        public string CompanyName { get; set; }
        /// <summary>
        /// 联系方式
        /// </summary>
        [Display(Name = "联系方式")]
        [StringLength(100, ErrorMessage = "{0}长度不超过100")]
        public string Phone { get; set; }

        /// <summary>
        /// 机会负责人
        /// </summary>
        [Display(Name = "机会负责人")]
        public Guid? UserId { get; set; }

        /// <summary>
        /// 实际负责人
        /// </summary>
        [Display(Name = "实际负责人")]
        public Guid? Actual_UserId { get; set; }

        /// <summary>
        /// 项目成员
        /// </summary>
        [Display(Name = "项目成员")]
        public string Members { get; set; }

        /// <summary>
        /// 概要
        /// </summary>
        [Display(Name = "概要")]
        public string Remark { get; set; }
        /// <summary>
        /// 传ID过来是修改，否则新增
        /// </summary>
        public Guid? id { get; set; }
        /// <summary>
        /// 附件
        /// </summary>
        [Display(Name = "附件")]
        public List<Guid>? Files { get; set; }
        /// <summary>
        /// 预计开始时间,未来机会必填
        /// </summary>
        [Display(Name = "预计开始时间")]
        public DateTime? LastUpdated { get; set; }
        /// <summary>
        /// 机会档级
        /// </summary>
        [Display(Name = "机会档级")]
        public CustomerRankType? IndustryType { get; set; }
        public Result DoAdd()
        {
            var uid = new Guid(Wtm.LoginUserInfo.UserId);
            if (Type == ProjectStatic.End && LastUpdated == null)
            {
                return new Result(ResultCodes.ParameterErr, "预计开始时间必填");
            }else if (Type != ProjectStatic.End)
            {
                LastUpdated = null;
            }
            if (id.HasValue)
            {
                var item = DC.Set<IndustryOpportunity>().Include(x => x.Log).Include(x => x.Files).FirstOrDefault(x => x.ID == id);
                if (item == null)
                {
                    return new Result(ResultCodes.ObjectNotFound, "数据不存在");
                }
                item.Name = Name;
                item.Source = Source;
                item.Type = Type == null ? ProjectStatic.Objective : Type.Value;
                item.Remark = Remark;
                item.Types = Types == null ? ProjectTypes.Business : Types.Value;
                item.CompanyInfoId = CompanyInfoId;
                item.CompanyName = CompanyName;
                item.Phone = Phone;
                item.UserId = UserId;
                item.Actual_UserId = Actual_UserId;
                item.Members = Members;
                item.LastUpdated = LastUpdated;
                item.UpdateBy = Wtm.LoginUserInfo.Name;
                item.UpdateTime = DateTime.Now;
                if (Files != null && Files.Count >= 0 && Files.Any())
                {
                    item.Files = Files.Select(x => new IndustryOpportunityFile { FileId = x }).ToList();
                }
                item.IndustryType = IndustryType;
                DC.UpdateEntity(item);
                DC.SaveChanges();
                return new Result<dynamic> { Code = 0, Msg = "修改成功", Data = new { ID = item.ID } };
            }
            var req = new IndustryOpportunity
            {
                Name = Name,
                Source = Source,
                Type = Type == null ? ProjectStatic.Objective : Type.Value,
                Remark = Remark,
                Types = Types == null ? ProjectTypes.Business : Types.Value,
                CompanyInfoId = CompanyInfoId,
                CompanyName = CompanyName,
                Phone = Phone,
                UserId = UserId,
                Actual_UserId = Actual_UserId,
                Members = Members,
                CreateBy = Wtm.LoginUserInfo.Name,
                CreateTime = DateTime.Now,
                LastUpdated = LastUpdated,
                IndustryType = IndustryType,
            };
            DC.AddEntity(req);
            if (Files != null && Files.Count >= 0 && Files.Any())
            {
                req.Files = Files.Select(x => new IndustryOpportunityFile { FileId = x, IndustryOpportunityId = req.ID, CreateBy = Wtm.LoginUserInfo.Name, CreateTime = DateTime.Now }).ToList();
                foreach (var it in req.Files)
                {
                    DC.AddEntity(it);
                }
            }
            DC.SaveChanges();
            return new Result<dynamic> { Code=0, Msg= "添加成功", Data = new { ID=req.ID } };
        }
    }
    public class BusinessOpportunityLogVMs : BaseVM
    {
        /// <summary>
        /// 所属名称
        /// </summary>
        [Display(Name = "所属名称")]
        public Guid? IndustryOpportunityId { get; set; }

        /// <summary>
        /// 推进主题
        /// </summary>
        [Display(Name = "推进主题")]
        [StringLength(100, ErrorMessage = "{0}长度不超过100")]
        public string RecordTheme { get; set; }
        /// <summary>
        /// 推进时间
        /// </summary>
        [Display(Name = "推进时间")]
        public DateTime? RecordTime { get; set; }
        /// <summary>
        /// 推进人
        /// </summary>
        [Display(Name = "推进人")]
        public Guid UserId { get; set; }
        /// <summary>
        /// 达成效果
        /// </summary>
        [Display(Name = "达成效果")]
        public string Effect { get; set; }
        /// <summary>
        /// 完成反馈
        /// </summary>
        [Display(Name = "完成反馈")]
        public string FeedBack { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "概要")]
        public string Remark { get; set; }
        /// <summary>
        /// 附件
        /// </summary>
        [Display(Name = "附件")]
        public List<Guid>? LogFiles { get; set; }
        /// <summary>
        /// 传ID过来是修改，否则新增
        /// </summary>
        public Guid? id { get; set; }
        /// <summary>
        /// 是否已完成
        /// </summary>
        [Display(Name = "是否已完成")]
        public bool? isFlag { get; set; } = false;
        public Result DoAdd()
        {
            //存在id修改，否则新增
            if (id.HasValue)
            {
                var item = DC.Set<IndustryOpportunityLog>().Include(x =>x.LogFiles).FirstOrDefault(x => x.ID == id);
                if (item == null)
                {
                    return new Result(ResultCodes.ObjectNotFound, "数据不存在");
                }
                item.RecordTheme = RecordTheme;
                item.RecordTime = RecordTime;
                item.UserId = UserId;
                item.Effect = Effect;
                item.FeedBack = FeedBack;
                item.Remark = Remark;
                item.isFlag = isFlag;
                item.UpdateBy = Wtm.LoginUserInfo.Name;
                item.UpdateTime = DateTime.Now;
                if (IndustryOpportunityId != null && item.IndustryOpportunityId != IndustryOpportunityId)
                {
                    item.IndustryOpportunityId = IndustryOpportunityId.Value;
                }
                if (LogFiles != null && LogFiles.Count >= 0 && LogFiles.Any())
                {
                    item.LogFiles = LogFiles.Select(x => new IndustryOpportunityLogFile { FileId = x }).ToList();
                }
                DC.UpdateEntity(item);
                DC.SaveChanges();
                return new Result(ResultCodes.Success, "修改成功");
            }
            else
            {
                if (IndustryOpportunityId==null)
                {
                    return new Result(ResultCodes.ParameterErr, "缺少父ID，添加失败");
                }
                var log = new IndustryOpportunityLog
                {
                    RecordTheme = RecordTheme,
                    RecordTime = RecordTime,
                    UserId = UserId,
                    Effect = Effect,
                    FeedBack = FeedBack,
                    Remark = Remark,
                    isFlag = isFlag,
                    IndustryOpportunityId = IndustryOpportunityId.Value,
                    CreateBy = Wtm.LoginUserInfo.Name,
                    CreateTime = DateTime.Now,
                };
                DC.AddEntity(log);
                if (LogFiles != null && LogFiles.Count >= 0 && LogFiles.Any())
                {
                    log.LogFiles = LogFiles.Select(x => new IndustryOpportunityLogFile { FileId = x, IndustryOpportunityLogId = log.ID, CreateBy = Wtm.LoginUserInfo.Name, CreateTime = DateTime.Now }).ToList();
                    foreach (var it in log.LogFiles)
                    {
                        DC.AddEntity(it);
                    }
                }
                DC.SaveChanges();
                return new Result(ResultCodes.Success, "添加成功");
            }
        }

    }
}
