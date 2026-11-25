// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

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