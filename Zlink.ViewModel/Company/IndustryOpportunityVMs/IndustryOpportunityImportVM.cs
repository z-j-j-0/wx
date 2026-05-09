
using Zlink.Model.Company;
using System;
using Zlink.Model.Account;
using Elsa.Activities.Primitives;
using Zlink.Model;
using WalkingTec.Mvvm.Core;


namespace Zlink.ViewModel.Company.IndustryOpportunityVMs
{
    public partial class IndustryOpportunityTemplateVM : BaseTemplateVM
    {
        [Display(Name = "机会名称")]
        public ExcelPropety Name_Excel = ExcelPropety.CreateProperty<IndustryOpportunityForImport>(x => x.Name);
        [Display(Name = "来源")]
        public ExcelPropety Source_Excel = ExcelPropety.CreateProperty<IndustryOpportunityForImport>(x => x.Source);
        [Display(Name = "机会阶段")]
        public ExcelPropety Type_Excel = ExcelPropety.CreateProperty<IndustryOpportunityForImport>(x => x.Type);
        [Display(Name = "单位名称")]
        public ExcelPropety CompanyInfoName_Excel = ExcelPropety.CreateProperty<IndustryOpportunityForImport>(x => x.CompanyInfoName);
        [Display(Name = "联系人")]
        public ExcelPropety CompanyName_Excel = ExcelPropety.CreateProperty<IndustryOpportunityForImport>(x => x.CompanyName);
        [Display(Name = "联系方式")]
        public ExcelPropety Phone_Excel = ExcelPropety.CreateProperty<IndustryOpportunityForImport>(x => x.Phone);
        [Display(Name = "机会负责人")]
        public ExcelPropety UserName_Excel = ExcelPropety.CreateProperty<IndustryOpportunityForImport>(x => x.UserName);
        [Display(Name = "实际负责人")]
        public ExcelPropety Actual_UserName_Excel = ExcelPropety.CreateProperty<IndustryOpportunityForImport>(x => x.Actual_UserName);
        [Display(Name = "项目成员")]
        public ExcelPropety Members_Excel = ExcelPropety.CreateProperty<IndustryOpportunityForImport>(x => x.Members);
        [Display(Name = "预计开始时间")]
        public ExcelPropety LastUpdated_Excel = ExcelPropety.CreateProperty<IndustryOpportunityForImport>(x => x.LastUpdated);
        [Display(Name = "概要")]
        public ExcelPropety Remark_Excel = ExcelPropety.CreateProperty<IndustryOpportunityForImport>(x => x.Remark);

        protected override void InitVM()
        {
            //CompanyInfoId_Excel.DataType = ColumnDataType.ComboBox;
            //CompanyInfoId_Excel.ListItems = DC.Set<CompanyInfo>().AsNoTracking().Select(x => new ComboSelectListItem { Text = x.Name, Value = x.ID.ToString() }).ToList();
            //UserId_Excel.DataType = ColumnDataType.ComboBox;
            //UserId_Excel.ListItems = DC.Set<FrameworkUser>().AsNoTracking().Select(x => new ComboSelectListItem { Text = x.Name, Value = x.ID.ToString() }).ToList();
            //Actual_UserId_Excel.DataType = ColumnDataType.ComboBox;
            //Actual_UserId_Excel.ListItems = UserId_Excel.ListItems;
        }

    }

    public class IndustryOpportunityImportVM : BaseImportVM<IndustryOpportunityTemplateVM, IndustryOpportunityForImport>
    {
        /// <summary>
        /// 如果list是1，生成行业机会，如果是2就生成商业机会
        /// </summary>
        public int list = 1;
        public override void Validate()
        {
            if (!isEntityListSet)
            {
                SetEntityList();
            }
            foreach (var item in EntityList)
            {
                if (!string.IsNullOrEmpty(item.CompanyInfoName) && !DC.Set<CompanyInfo>().Any(x => x.Name == item.CompanyInfoName))
                {
                    ErrorListVM.EntityList.Add(new ErrorMessage { Message = $"{item.CompanyInfoName}单位名称不存在", ExcelIndex = item.ExcelIndex, Index = item.ExcelIndex });
                }
                if (!string.IsNullOrEmpty(item.UserName) && !DC.Set<FrameworkUser>().Any(x => x.Name == item.UserName))
                {
                    ErrorListVM.EntityList.Add(new ErrorMessage { Message = $"{item.UserName}机会负责人不存在系统", ExcelIndex = item.ExcelIndex, Index = item.ExcelIndex });
                }
                if (!string.IsNullOrEmpty(item.Actual_UserName) && !DC.Set<FrameworkUser>().Any(x => x.Name == item.Actual_UserName))
                {
                    ErrorListVM.EntityList.Add(new ErrorMessage { Message = $"{item.Actual_UserName}实际负责人不存在系统", ExcelIndex = item.ExcelIndex, Index = item.ExcelIndex });
                }
                if (!string.IsNullOrEmpty(item.Name) && DC.Set<IndustryOpportunity>().Any(x => x.Name == item.Name))
                {
                    ErrorListVM.EntityList.Add(new ErrorMessage { Message = $"{item.Name}已存在系统", ExcelIndex = item.ExcelIndex, Index = item.ExcelIndex });
                }
                if (!string.IsNullOrEmpty(item.Source) && item.Source.Length > 255)
                {
                    ErrorListVM.EntityList.Add(new ErrorMessage { Message = $"来源字数超出", ExcelIndex = item.ExcelIndex, Index = item.ExcelIndex });
                }
                if (item.Type == ProjectStatic.End && item.LastUpdated == null)
                {
                    ErrorListVM.EntityList.Add(new ErrorMessage { Message = $"属于未来机会,预计开始时间必填", ExcelIndex = item.ExcelIndex, Index = item.ExcelIndex });
                }
                //if ((item.CompanyInfoId != null && item.CompanyInfoId != Guid.Empty) && !DC.Set<CompanyInfo>().Any(x => x.ID == item.CompanyInfoId))
                //{
                //    ErrorListVM.EntityList.Add(new ErrorMessage { Message = $"单位名称不存在", ExcelIndex = item.ExcelIndex, Index = item.ExcelIndex });
                //}
                //if ((item.UserId != null && item.UserId != Guid.Empty) && !DC.Set<FrameworkUser>().Any(x => x.ID == item.UserId))
                //{
                //    ErrorListVM.EntityList.Add(new ErrorMessage { Message = $"机会负责人不存在系统", ExcelIndex = item.ExcelIndex, Index = item.ExcelIndex });
                //}
                //if ((item.Actual_UserId != null && item.Actual_UserId != Guid.Empty) && !DC.Set<FrameworkUser>().Any(x => x.ID == item.Actual_UserId))
                //{
                //    ErrorListVM.EntityList.Add(new ErrorMessage { Message = $"实际负责人不存在系统", ExcelIndex = item.ExcelIndex, Index = item.ExcelIndex });
                //}
            }
            if (ErrorListVM.EntityList.Count()>0)
            {
                return;
            }
            if (EntityList == null || EntityList.Count() == 0)
            {
                MSD.AddModelError("", "空表数据，无需导入");
                return;
            }
            base.Validate();
        }
        public override bool BatchSaveData()
        {
            foreach (var item in EntityList)
            {
                var companyInfo = DC.Set<CompanyInfo>().FirstOrDefault(x => x.Name == item.CompanyInfoName);
                if (!string.IsNullOrEmpty(item.CompanyInfoName) && companyInfo != null)
                {
                    item.CompanyInfoId = companyInfo.ID;
                }
                var user = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == item.UserName);
                if (!string.IsNullOrEmpty(item.UserName) && user != null)
                {
                    item.UserId = user.ID;
                }
                var actual_UserName = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == item.Actual_UserName);
                if (!string.IsNullOrEmpty(item.Actual_UserName) && actual_UserName != null)
                {
                    item.Actual_UserId = actual_UserName.ID;
                }
                item.Types = list == 1? ProjectTypes.Industry: ProjectTypes.Business;
                item.CreateBy = Wtm.LoginUserInfo.Name;
                item.CreateTime = DateTime.Now;
                DC.AddEntity(item);
            }
            return DC.SaveChanges() > 0;
        }
    }
    public class IndustryOpportunityForImport : IndustryOpportunity
    {
        public string CompanyInfoName { get; set; }
        public string UserName { get; set; }
        public string Actual_UserName { get; set; }
    }
}
