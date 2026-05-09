using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zlink.Model.Configs
{
    /// <summary>
    /// 公众号设置
    /// </summary>
    public class WechatMp
    {
        [Display(Name = "公众号Appid")]
        public string WxMpAppid { get; set; }
        [Display(Name = "公众号Secret")]
        public string WxMpSecret { get; set; }
        [Display(Name = "公众号Token")]
        public string WxMpToken { get; set; }
        [Display(Name = "消息加解密密钥")]
        public string EncodingAESKey { get; set; }
        /// <summary>
        /// 待办事项提醒模板
        /// 在政府与公共事业/政府|公共事业|非盈利机构行业中搜索 “待办事项提醒” 选择编号“YYh4_hIUS7ko49vxAQNcxzfrnJbJJX_n1IeCiypHNuc” 的模板
        /// </summary>
        public string MpPending { get; set; }
        /// <summary>
        /// 审核结果通知模板
        ///  在教育/院校品行业中搜索 “审核结果通知” 选择编号“0a76G_d-wp5XEIhLGGnpdH_nGXpw82hbNEDeSnX8-Es” 的模板
        /// </summary>
        public string MpAuditResult { get; set; }
        /// <summary>
        /// 审核驳回提醒模板
        ///在政府与公共事业/政府|公共事业|非盈利机构行业行业中搜索 “审核驳回提醒” 选择编号“9LxrL34223nOGXH-UiF78b85_QJAN_Sgi15tgyNcco4” 的模板 	
        /// </summary>
        public string MpAuditReject { get; set; }
        /// <summary>
        /// 问题反馈通知模板
        /// 在教育/院校行业中搜索 “问题反馈通知” 选择编号“Un1o1xNSxipNMn2HkpUqGBTBztl_3Sca5N2qHbXTZCg” 的模板 
        /// </summary>
        public string MpFeedback { get; set; }
    }
}
