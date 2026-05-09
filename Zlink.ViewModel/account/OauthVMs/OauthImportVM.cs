
using Zlink.Model.Accounts;
using System;
using WalkingTec.Mvvm.Core;


namespace Zlink.ViewModel.account.OauthVMs
{
    public partial class OauthTemplateVM : BaseTemplateVM
    {
        [Display(Name = "来源")]
        public ExcelPropety Source_Excel = ExcelPropety.CreateProperty<Oauth>(x => x.Source);
        [Display(Name = "外部id")]
        public ExcelPropety OpenId_Excel = ExcelPropety.CreateProperty<Oauth>(x => x.OpenId);
        public ExcelPropety TargetUser_Excel = ExcelPropety.CreateProperty<Oauth>(x => x.TargetUserId);
        public ExcelPropety Params_Excel = ExcelPropety.CreateProperty<Oauth>(x => x.Params);
        [Display(Name = "租户")]
        public ExcelPropety TenantCode_Excel = ExcelPropety.CreateProperty<Oauth>(x => x.TenantCode);

	    protected override void InitVM()
        {
            TargetUser_Excel.DataType = ColumnDataType.ComboBox;
            TargetUser_Excel.ListItems = DC.Set<FrameworkUserBase>().GetSelectListItems(Wtm, y => y.Name);
        }

    }

    public class OauthImportVM : BaseImportVM<OauthTemplateVM, Oauth>
    {

    }

}
