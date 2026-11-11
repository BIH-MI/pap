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

using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Shared.Html;
using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;

namespace PAP.Web.Extensions
{
    /// <summary>
    /// https://www.adamrussell.com/asp-net-core-section-scripts-in-a-partial-view
    /// </summary>
    public static partial class HtmlHelperExtensions
    {
        /// <summary>
        /// Gets the Version of Assembly.
        /// </summary>
        /// <param name="helper"></param>
        /// <returns></returns>
        public static string GetAssemblyVersion(this IHtmlHelper helper)
        {
            var version = Assembly.GetExecutingAssembly().GetAssemblyVersion();
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
            // image tag of the deployment (PAP_VERSION), passed to the container as ReleaseVersion
            var release = Environment.GetEnvironmentVariable("ReleaseVersion");
            return VersionInfo.ForDisplay(version, environment, release);
        }

        private const string _partialViewScriptItemPrefix = "scripts_";

        /// <summary>
        /// https://www.adamrussell.com/asp-net-core-section-scripts-in-a-partial-view.
        /// </summary>
        /// <param name="htmlHelper"></param>
        /// <param name="template"></param>
        /// <returns></returns>
        public static IHtmlContent PartialSectionScripts(this IHtmlHelper htmlHelper, Func<object, HelperResult> template)
        {
            htmlHelper.ViewContext.HttpContext.Items[_partialViewScriptItemPrefix + Guid.NewGuid()] = template;
            return new HtmlContentBuilder();
        }

        public static IHtmlContent RenderPartialSectionScripts(this IHtmlHelper htmlHelper)
        {
            var partialSectionScripts = htmlHelper.ViewContext.HttpContext.Items.Keys
                .Where(k => MyRegex().IsMatch(k.ToString()!));
            var contentBuilder = new HtmlContentBuilder();
            foreach (var key in partialSectionScripts)
            {
                if (htmlHelper.ViewContext.HttpContext.Items[key] is Func<object, HelperResult> template)
                {
                    var writer = new StringWriter();
                    template(new object()).WriteTo(writer, HtmlEncoder.Default);
                    contentBuilder.AppendHtml(writer.ToString());
                }
            }

            return contentBuilder;
        }

        public static IEnumerable<SelectListItem> GetEnumSelectListForTenant<TEnum>(this IHtmlHelper htmlHelper, string tenant) where TEnum : struct, Enum
        {
            var type = typeof(TEnum);

            var metadata = htmlHelper.MetadataProvider.GetMetadataForType(type);
            if (!metadata.IsEnum || metadata.IsFlagsEnum)
            {
                var message = "EnumSelectListForTenant must be used with an enum type that is a non flags enum.";
                throw new ArgumentException(message, nameof(TEnum));
            }

            var filteredGroupsList = metadata.EnumGroupedDisplayNamesAndValues?.Where(e =>
            {
                var enumValue = EnumExtensions.GetEnumForValue<TEnum>(e.Value);
                if (enumValue == null) return false;

                var attributes = (enumValue as Enum)?.GetAttributeOfType<ForTenantAttribute>();

                return attributes?.Any(a => a.Tenant.Equals(tenant, StringComparison.CurrentCultureIgnoreCase)) ?? false;
            });

            return GetEnumSelectList(filteredGroupsList);
        }

        private static IEnumerable<SelectListItem> GetEnumSelectList(IEnumerable<KeyValuePair<EnumGroupAndName, string>>? metadata)
        {
            ArgumentNullException.ThrowIfNull(metadata);

            var selectList = new List<SelectListItem>();
            var groupList = new Dictionary<string, SelectListGroup>();
            foreach (var keyValuePair in metadata)
            {
                var selectListItem = new SelectListItem
                {
                    Text = keyValuePair.Key.Name,
                    Value = keyValuePair.Value,
                };

                if (!string.IsNullOrEmpty(keyValuePair.Key.Group))
                {
                    if (!groupList.TryGetValue(keyValuePair.Key.Group, out var group))
                    {
                        group = new SelectListGroup() { Name = keyValuePair.Key.Group };
                        groupList[keyValuePair.Key.Group] = group;
                    }

                    selectListItem.Group = group;
                }

                selectList.Add(selectListItem);
            }

            return selectList;
        }

        /// <summary>
        /// Renders HTML from an external interface (imported FDPG descriptions). The content is cleaned again with the
        /// allowlist on every rendering, so views never pass imported HTML to <c>Html.Raw</c>.
        /// </summary>
        public static IHtmlContent SanitizedHtml(this IHtmlHelper htmlHelper, string? html)
        {
            if (string.IsNullOrWhiteSpace(html))
            {
                return HtmlString.Empty;
            }

            var sanitizer = htmlHelper.ViewContext.HttpContext.RequestServices.GetRequiredService<IImportedHtmlSanitizer>();
            return new HtmlString(sanitizer.Sanitize(html));
        }

        public static IHtmlContent DisableBackButton(this IHtmlHelper htmlHelper)
        {
            var user = htmlHelper.ViewContext.HttpContext.User;

            if (user.Identity?.IsAuthenticated == true)
            {
                var script =
                    @"<script type=""text/javascript"">function preventBack() {
                        window.history.forward();
                    }
                    setTimeout(""preventBack()"", 0);
                    window.onunload = function () {
                        null;
                    };</script>";

                return new HtmlString(script);
            }

            return HtmlString.Empty;
        }

        public static string RenderUsernameString(this IHtmlHelper htmlHelper, Person person)
        {
            if (person == null) return string.Empty;

            return person.FullName;
        }

        [GeneratedRegex("^scripts_([0-9A-Fa-f]{8}[-][0-9A-Fa-f]{4}[-][0-9A-Fa-f]{4}[-][0-9A-Fa-f]{4}[-][0-9A-Fa-f]{12})$")]
        private static partial Regex MyRegex();
    }
}