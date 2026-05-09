using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Collections.Generic;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Models;

namespace WalkingTec.Mvvm.TagHelpers.LayUI
{
    [HtmlTargetElement("wt:approvelog", TagStructure = TagStructure.WithoutEndTag)]

    public class ApproveLogsTagHelper : BaseElementTag
    {
        public ModelExpression Vm { get; set; }
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            List<ApproveLog> data = new List<ApproveLog>();
            if (Vm?.Model is IBaseCRUDVM<TopBasePoco> vm)
            {
                data = vm.GetApproveLogs().Result;
            }

            output.TagName = "ul";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "layui-timeline");
            if (data != null&& data.Count>0)
            {
                foreach (var item in data)
                {
                    output.Content.AppendHtml($@"
<li class=""layui-timeline-item"">
    <i class=""layui-icon layui-timeline-axis"">&#xe63f;</i>
    <div class=""layui-timeline-content layui-text"">
      <h3 class=""layui-timeline-title"">{item.CreateTime}【{item.WorkflowName}】</h3>
      <p>
        流程节点：【{item.DisplayName}】{item.Action}<br/>
        备注：{item.Remark}<br/>        
        提交人：{item.Submitter}<br/>
      </p>
    </div>
  </li>
");
                }
            }
            else
            {
                output.Content.AppendHtml($@"<p>没有审批记录</p>");
            }
            base.Process(context, output);
        }
    }
}
