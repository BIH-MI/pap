using Microsoft.AspNetCore.Razor.TagHelpers;

namespace PAP.Web.Taghelpers
{
    [HtmlTargetElement("twin-badge")]
    public class TwinBadgeTagHelper : TagHelper
    {
        [HtmlAttributeName("start")]
        public string Start { get; set; } = string.Empty;

        [HtmlAttributeName("end")]
        public string End { get; set; } = string.Empty;

        [HtmlAttributeName("start-bg")]
        public string StartBg { get; set; } = "bg-secondary";

        [HtmlAttributeName("end-bg")]
        public string EndBg { get; set; } = "bg-success";

        [HtmlAttributeName("start-color")]
        public string StartColor { get; set; } = "text-white";

        [HtmlAttributeName("end-color")]
        public string EndColor { get; set; } = "text-white";

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = null;
            output.TagMode = TagMode.StartTagAndEndTag;

            var startClass = $"{StartBg} {StartColor} badge rounded-0 rounded-start";
            var endClass = $"{EndBg} {EndColor} badge rounded-0 rounded-end";

            output.Content.SetHtmlContent($@"<span class='{startClass}'>{Start}</span><span class='{endClass}'>{End}</span>");
        }
    }
}