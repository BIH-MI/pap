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

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace PAP.Web.Helper
{
    public static class UrlHelperExtensions
    {
        public static string ActionWithArea(this IUrlHelper urlHelper,
                                            string action,
                                            string controller,
                                            object routeValues,
                                            string area = "")
        {
            var dict = routeValues != null
             ? HtmlHelper.AnonymousObjectToHtmlAttributes(routeValues)
             : new Dictionary<string, object?>();

            dict["area"] = area; // default = "", "no area"

            var url = urlHelper.Action(action, controller, dict);

            return url ?? string.Empty;
        }
    }
}