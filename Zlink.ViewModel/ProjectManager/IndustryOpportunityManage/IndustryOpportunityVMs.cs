using Microsoft.AspNetCore.Http.HttpResults;
using NPOI.SS.Formula.Functions;
using System;
using System.Linq;
using System.Text;
using Zlink.Model.Company;
using Zlink.Model.Services;
using Zlink.ViewModel.Company.IndustryOpportunityVMs;

namespace Zlink.ViewModel.ProjectManager.IndustryOpportunityManage
{
    public class IndustryOpportunityVMs : BaseVM
    {
        /// <summary>
        /// 项目名称
        /// </summary>
        [Display(Name = "项目名称")]
        [StringLength(255, ErrorMessage = "{0}长度不超过255")]
        public string Name { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        [Display(Name = "状态")]
        public ProjectStatic Type { get; set; }
        /// <summary>
        /// 项目类型
        /// </summary>
        [Display(Name = "项目类型")]
        public ProjectTypes? Types { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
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
        public Result DoAdd()
        {
            var uid = new Guid(Wtm.LoginUserInfo.UserId);
            if (id.HasValue)
            {
                var item = DC.Set<IndustryOpportunity>().Include(x => x.Log).Include(x => x.Files).FirstOrDefault(x => x.ID == id);
                if (item == null)
                {
                    return new Result(ResultCodes.ObjectNotFound, "数据不存在");
                }
                item.Name = Name;
                item.Remark = Remark;
                item.UpdateBy = Wtm.LoginUserInfo.Name;
                item.UpdateTime = DateTime.Now;
                item.Types = Types == null ? ProjectTypes.Industry : Types.Value;
                if (item.Type != Type)
                {
                    if (Wtm.LoginUserInfo?.Roles?.FirstOrDefault()?.RoleCode == "001")//超级管理员有权限，默认为胡总
                    {
                        item.Type = Type;
                    }
                    else
                    {
                        return new Result(ResultCodes.UnAuth, "无权限修改状态");
                    }
                }
                //if (!string.IsNullOrEmpty(Remark))
                //{
                //    if (!string.IsNullOrEmpty(Remark))
                //    {
                //        var log = new IndustryOpportunityLog
                //        {
                //            IndustryOpportunityId = item.ID,
                //            Remark = Remark,
                //            CreateBy = Wtm.LoginUserInfo.Name,
                //            CreateTime = DateTime.Now,
                //        };
                //        DC.AddEntity(log);
                //    }
                //}
                if (Files != null && Files.Count >= 0 && Files.Any())
                {
                    item.Files = Files.Select(x => new IndustryOpportunityFile { FileId = x }).ToList();
                }
                DC.UpdateEntity(item);
                DC.SaveChanges();
                return new Result(ResultCodes.Success, "修改成功");
            }
            var req = new IndustryOpportunity
            {
                Name = Name,
                Type = Type,
                Types = Types == null? ProjectTypes.Industry : Types.Value,
                Remark = Remark,
                CreateBy = Wtm.LoginUserInfo.Name,
                CreateTime = DateTime.Now,
            };
            DC.AddEntity(req);
            if (Files != null && Files.Count >= 0 && Files.Any())
            {
                req.Files = Files.Select(x => new IndustryOpportunityFile { FileId = x ,IndustryOpportunityId = req.ID, CreateBy = Wtm.LoginUserInfo.Name, CreateTime = DateTime.Now }).ToList();
                foreach (var it in req.Files)
                {
                    DC.AddEntity(it);
                }
            }
            //if (!string.IsNullOrEmpty(Remark))
            //{
            //    var log = new IndustryOpportunityLog
            //    {
            //        IndustryOpportunityId = req.ID,
            //        Remark = Remark,
            //        CreateBy = Wtm.LoginUserInfo.Name,
            //        CreateTime = DateTime.Now,
            //    };
            //    DC.AddEntity(log);
            //}
            DC.SaveChanges();
            return new Result(ResultCodes.Success, "添加成功");
        }
    }
    public class IndustryOpportunityLogVMs : BaseVM
    {
        /// <summary>
        /// 备注内容
        /// </summary>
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
        /// 父表id
        /// </summary>
        public Guid? IndustryOpportunityId { get; set; }
        public Result DoAdd()
        {
            //存在id修改，否则新增
            if (id.HasValue)
            {
                var item = DC.Set<IndustryOpportunityLog>().Include(x => x.LogFiles).FirstOrDefault(x => x.ID == id);
                if (item == null)
                {
                    return new Result(ResultCodes.ObjectNotFound, "数据不存在");
                }
                item.Remark = Remark;
                item.UpdateBy = Wtm.LoginUserInfo.Name;
                item.UpdateTime = DateTime.Now;
                if (LogFiles != null && LogFiles.Count >= 0 && LogFiles.Any())
                {
                    //var logfile = DC.Set<IndustryOpportunityLogFile>().Where(x => x.IndustryOpportunityLogId == item.ID);
                    //foreach (var it in logfile)
                    //{
                    //    DC.DeleteEntity(it);
                    //}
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
                    Remark = Remark,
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
