using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Razor.TagHelpers;
using WalkingTec.Mvvm.Core;
using System.Linq;
using WalkingTec.Mvvm.Core.Extensions;
using WalkingTec.Mvvm.Core.Support;

namespace WalkingTec.Mvvm.TagHelpers.LayUI
{
    /// <summary>
    /// layui多文件上传
    /// </summary>
    [HtmlTargetElement("wt:multifile", Attributes = REQUIRED_ATTR_NAME, TagStructure = TagStructure.WithoutEndTag)]
    public class MultiFileTagHelper : BaseFieldTag
    {
        private readonly WTMContext Wtm;
        public MultiFileTagHelper(WTMContext wtm)
        {
            this.Wtm = wtm;
        }
        public string CurrentCS { get; set; }
        public override void Init(TagHelperContext context)
        {
            base.Init(context);
        }
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            string idstring = "";
            List<SubFileWithName> files = new List<SubFileWithName>();
            if (Field.Model is IEnumerable<ISubFile> subfiles)
            {
                var ids = subfiles.Select(x => x.FileId);
                var files_temp = Wtm.DC.Set<FileAttachment>().Where(x => ids.Contains(x.ID)).ToList();
                var l = from fi in files_temp
                        join f2 in subfiles on fi.ID equals f2.FileId into f3
                        from f2 in f3.DefaultIfEmpty()
                        select new SubFileWithName { FileId = fi.ID, FileName = fi.FileName, Order = f2.Order, FileExt = fi.FileExt };
                files = l.OrderBy(x => x.Order).ToList();
                idstring = subfiles.Select(x => x.FileId.ToString()).ToSepratedString(seperator: "|");
            }
            if (context.Items.ContainsKey("model") && string.IsNullOrEmpty(CurrentCS))
            {
                var vm = context.Items["model"] as BaseVM;
                CurrentCS = vm.CurrentCS;
            }
            //else
            //{
            //    output.TagName = "div";
            //    output.TagMode = TagMode.StartTagAndEndTag;
            //    output.Content.SetContent("Field must be set to a List<ISubFile>");
            //    return;
            //}
            output.TagName = "div";
            output.Attributes.Add("id", Id + "button");
            output.Attributes.Add("name", Id + "button");
            output.Attributes.Add("class", "flex");
            //output.Attributes.Add("type", "button");
            output.TagMode = TagMode.StartTagAndEndTag;
            //output.Content.SetHtmlContent(WalkingTec.Mvvm.TagHelpers.LayUI.THProgram._localizer["Sys.Select"]);
            if (Disabled == true)
            {
                output.Attributes.Add("style", "display:none");
            }
            output.PreElement.SetHtmlContent($@"
<div id='{Id}label' style='display:flex;flex-wrap: wrap;'></div>
");
            string initselected = "[";
            foreach (var fileId in idstring.Split('|', StringSplitOptions.RemoveEmptyEntries))
            {
                initselected += $"\"{fileId}\",";
            }
            if (initselected.EndsWith(","))
            {
                initselected = initselected.Substring(0, initselected.Length - 1);
            }
            initselected += "]";
            var requiredtext = "";
            if (Field.Metadata.IsRequired)
            {
                requiredtext = $" lay-verify=\"required\" lay-reqText=\"{THProgram._localizer["Validate.{0}required", Field?.Metadata?.DisplayName ?? Field?.Metadata?.Name]}\"";
            }
            output.PostElement.SetHtmlContent($@"
<input type='hidden' id='{Id}'  {requiredtext} />
");
            if (files.Any())
            {
                var htmls = files.Select(x =>
                {
                    return $@"<a href='#' style='margin-right:10px;width:120px;' data-file='{x.FileId}'  class='show-file{Id}'>{x.FileName}  <b>查看</b></a>";
                });
                output.PostElement.AppendHtml($@"
<script>
$('#{Id}label').append(""{string.Join(' ', htmls)}"");
$('.show-file{Id}').on('click',function(){{
        let fileId=$(this).data('file')
        ff.OpenDialog('/comm/viewfile?id={idstring}&curid='+fileId,fileId,'查看文件',800,800,'');return false;
    }});
</script>
");
            }
            //            if (string.IsNullOrEmpty(idstring) == false)
            //            {
            //                var allfileids = idstring.Split('|', StringSplitOptions.RemoveEmptyEntries);

            //                foreach (var fileId in allfileids)
            //                {
            //                    var geturl = $"/_Framework/GetFileName/{fileId}";
            //                    var downloadurl = $"/_Framework/GetFile/{fileId}";
            //                    if ( !string.IsNullOrWhiteSpace(CurrentCS))
            //                    {
            //                        geturl += $"?_DONOT_USE_CS={CurrentCS}";
            //                        downloadurl += $"?_DONOT_USE_CS={CurrentCS}";
            //                    }
            //                    output.PostElement.AppendHtml($@"
            //<script>
            //$.ajax({{
            //  cache: false,
            //  type: 'GET',
            //  url: '{geturl}',
            //  async: true,
            //  success: function(data) {{

            //$('#{Id}label').append(""<a href='#' style='margin-right:10px;width:120px;'  id='del{fileId}'>""+data+""  查看</a>"");
            //        $('#del{fileId}').on('click',function(){{
            //             ff.OpenDialog('/comm/viewfile?id={idstring}&curid={fileId}','{fileId}','查看文件',800,800,'');return false;
            //        }});
            //}}
            //}})
            //</script>
            //");
            //                }

            //            }
            base.Process(context, output);

        }
    }
}
