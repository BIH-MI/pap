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

using System.Text;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Ganss.Xss;

namespace PAP.Web.Shared.Html
{
    /// <summary>
    /// Cleans HTML that comes from an external interface (FDPG descriptions) when it is imported and when it is shown
    /// formatted.
    /// </summary>
    public interface IImportedHtmlSanitizer
    {
        /// <summary>Returns the HTML reduced to the allowlist; scripts, event handlers, styles and unsafe links are removed.</summary>
        string Sanitize(string? html);

        /// <summary>Returns the readable text of the HTML: blocks and line breaks become new lines, list items start with "- ".</summary>
        string ToPlainText(string? html);

        /// <summary>True if the text contains HTML elements (formatted text of an interface), false for plain text.</summary>
        bool ContainsHtml(string? text);
    }

    /// <summary>
    /// Allowlist sanitizer for imported descriptions. Only formatting elements remain (paragraphs, lists, emphasis,
    /// headings, links, tables) without any styling attributes. The instance is thread-safe after construction.
    /// </summary>
    public sealed partial class ImportedHtmlSanitizer : IImportedHtmlSanitizer
    {
        private static readonly string[] AllowedTags =
        [
            "p", "br", "div", "span",
            "ul", "ol", "li",
            "strong", "b", "em", "i", "u",
            "h1", "h2", "h3", "h4", "h5", "h6",
            "a",
            "table", "thead", "tbody", "tr", "th", "td",
        ];

        private static readonly string[] BlockTags =
            ["p", "div", "h3", "h4", "h5", "h6", "ul", "ol", "table", "thead", "tbody"];

        private readonly HtmlSanitizer _sanitizer;

        public ImportedHtmlSanitizer()
        {
            _sanitizer = new HtmlSanitizer(new HtmlSanitizerOptions
            {
                AllowedTags = new HashSet<string>(AllowedTags, StringComparer.OrdinalIgnoreCase),
                AllowedAttributes = new HashSet<string>(["href", "colspan", "rowspan"], StringComparer.OrdinalIgnoreCase),
                AllowedSchemes = new HashSet<string>(["http", "https", "mailto"], StringComparer.OrdinalIgnoreCase),
                UriAttributes = new HashSet<string>(["href"], StringComparer.OrdinalIgnoreCase),
                AllowedCssProperties = new HashSet<string>(StringComparer.OrdinalIgnoreCase),
                AllowedAtRules = new HashSet<AngleSharp.Css.Dom.CssRuleType>(),
                AllowedCssClasses = new HashSet<string>(StringComparer.OrdinalIgnoreCase),
                AllowDataAttributes = false,
            })
            {
                // removed elements (script, style, iframe …) are dropped together with their content
                KeepChildNodes = false,
            };

            _sanitizer.PostProcessNode += (_, e) =>
            {
                if (e.Node is not IElement element)
                {
                    return;
                }

                switch (element.LocalName)
                {
                    // links open outside PAP and do not pass the referrer or the window object
                    case "a":
                        element.SetAttribute("rel", "noopener noreferrer nofollow");
                        element.SetAttribute("target", "_blank");
                        break;

                    // top-level headings would compete with the page structure
                    case "h1":
                    case "h2":
                        var heading = e.Document.CreateElement(element.LocalName == "h1" ? "h3" : "h4");
                        while (element.FirstChild is { } child)
                        {
                            heading.AppendChild(child);
                        }
                        e.ReplacementNodes.Add(heading);
                        break;
                }
            };
        }

        /// <inheritdoc />
        public string Sanitize(string? html)
            => string.IsNullOrWhiteSpace(html) ? string.Empty : _sanitizer.Sanitize(html).Trim();

        /// <inheritdoc />
        public string ToPlainText(string? html)
        {
            var sanitized = Sanitize(html);
            if (sanitized.Length == 0)
            {
                return string.Empty;
            }

            var body = ParseBody(sanitized);

            var text = new StringBuilder();
            AppendText(body, text);

            var lines = text.ToString()
                .Split('\n')
                .Select(l => l.Trim());

            return MultipleBlankLines().Replace(string.Join("\n", lines), "\n\n").Trim();
        }

        /// <inheritdoc />
        public bool ContainsHtml(string? text)
            => !string.IsNullOrWhiteSpace(text) && text.Contains('<') && ParseBody(text).QuerySelector("*") is not null;

        /// <summary>Parses an HTML fragment into a body element; a new parser per call keeps the instance thread-safe.</summary>
        private static IElement ParseBody(string html)
        {
            var body = new HtmlParser().ParseDocument("<body></body>").Body!;
            body.InnerHtml = html;
            return body;
        }

        private static void AppendText(INode node, StringBuilder text)
        {
            foreach (var child in node.ChildNodes)
            {
                if (child is IText textNode)
                {
                    // HTML collapses whitespace inside text
                    text.Append(Whitespace().Replace(textNode.Data, " "));
                    continue;
                }

                if (child is not IElement element)
                {
                    continue;
                }

                var name = element.LocalName;
                if (name == "br")
                {
                    text.Append('\n');
                    continue;
                }

                if (name == "li")
                {
                    text.Append("\n- ");
                    AppendText(element, text);
                    continue;
                }

                if (name == "tr")
                {
                    text.Append('\n');
                    AppendText(element, text);
                    continue;
                }

                if (name is "td" or "th")
                {
                    if (element.PreviousElementSibling is not null)
                    {
                        text.Append(" | ");
                    }
                    AppendText(element, text);
                    continue;
                }

                var block = BlockTags.Contains(name);
                if (block)
                {
                    text.Append('\n');
                }

                AppendText(element, text);

                if (block)
                {
                    text.Append('\n');
                    if (name is "p" or "h3" or "h4" or "h5" or "h6" or "ul" or "ol" or "table")
                    {
                        text.Append('\n');
                    }
                }
            }
        }

        [GeneratedRegex(@"\s+")]
        private static partial Regex Whitespace();

        [GeneratedRegex(@"\n{3,}")]
        private static partial Regex MultipleBlankLines();
    }
}
