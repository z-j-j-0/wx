
using Zlink.Model.Accounts;
using System;


namespace Zlink.ViewModel.account.MemberUserVMs
{
    public partial class MemberUserTemplateVM : BaseTemplateVM
    {
        [Display(Name = "积分")]
        public ExcelPropety Points_Excel = ExcelPropety.CreateProperty<MemberUser>(x => x.Points);
        [Display(Name = "余额")]
        public ExcelPropety Balance_Excel = ExcelPropety.CreateProperty<MemberUser>(x => x.Balance);
        [Display(Name = "佣金")]
        public ExcelPropety CommissionAmount_Excel = ExcelPropety.CreateProperty<MemberUser>(x => x.CommissionAmount);
        [Display(Name = "赠金")]
        public ExcelPropety GiveBalance_Excel = ExcelPropety.CreateProperty<MemberUser>(x => x.GiveBalance);
        [Display(Name = "支付密码")]
        public ExcelPropety PayPassword_Excel = ExcelPropety.CreateProperty<MemberUser>(x => x.PayPassword);
        [Display(Name = "昵称")]
        public ExcelPropety NickName_Excel = ExcelPropety.CreateProperty<MemberUser>(x => x.NickName);
        [Display(Name = "注册来源")]
        public ExcelPropety Src_Excel = ExcelPropety.CreateProperty<MemberUser>(x => x.Src);
        [Display(Name = "_Admin.Account")]
        public ExcelPropety ITCode_Excel = ExcelPropety.CreateProperty<MemberUser>(x => x.ITCode);
        [Display(Name = "_Admin.Password")]
        public ExcelPropety Password_Excel = ExcelPropety.CreateProperty<MemberUser>(x => x.Password);
        [Display(Name = "_Admin.Name")]
        public ExcelPropety Name_Excel = ExcelPropety.CreateProperty<MemberUser>(x => x.Name);
        [Display(Name = "_Admin.IsValid")]
        public ExcelPropety IsValid_Excel = ExcelPropety.CreateProperty<MemberUser>(x => x.IsValid);
        [Display(Name = "_Admin.Tenant")]
        public ExcelPropety TenantCode_Excel = ExcelPropety.CreateProperty<MemberUser>(x => x.TenantCode);

	    protected override void InitVM()
        {
        }

    }

    public class MemberUserImportVM : BaseImportVM<MemberUserTemplateVM, MemberUser>
    {

    }

}
