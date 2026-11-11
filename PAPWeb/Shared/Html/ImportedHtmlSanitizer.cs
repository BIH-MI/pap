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
    /// Allowlist sanitizer for imported descriptions. All visible formatting elements remain (paragraphs, lists,
    /// emphasis, headings, quotes, code, links, tables) without any styling attributes; scripts, CSS, embedded content
    /// (img, iframe, svg, object, form) and event handlers are removed. Lists of the Quill editor (FDPG) are turned into
    /// nested ul/ol first, because their structure is in data attributes and classes. The instance is thread-safe
    /// after construction.
    /// </summary>
    public sealed partial class ImportedHtmlSanitizer : IImportedHtmlSanitizer
    {
        private static readonly string[] AllowedTags =
        [
            "p", "br", "hr", "div", "span", "section", "article", "blockquote", "pre", "figure", "figcaption",
            "ul", "ol", "li", "dl", "dt", "dd",
            "strong", "b", "em", "i", "u", "s", "strike", "del", "ins", "mark", "small", "sub", "sup",
            "code", "kbd", "samp", "var", "abbr", "cite", "q",
            "h1", "h2", "h3", "h4", "h5", "h6",
            "a",
            "table", "caption", "colgroup", "col", "thead", "tbody", "tfoot", "tr", "th", "td",
        ];

        private static readonly string[] BlockTags =
        [
            "p", "div", "section", "article", "blockquote", "pre", "figure", "figcaption", "hr",
            "h3", "h4", "h5", "h6", "ul", "ol", "dl", "dt", "dd", "table", "caption", "thead", "tbody", "tfoot",
        ];

        private const string QuillIndentClass = "ql-indent-";

        private const char ListIndent = '\u0001';

        private readonly HtmlSanitizer _sanitizer;

        public ImportedHtmlSanitizer()
        {
            _sanitizer = new HtmlSanitizer(new HtmlSanitizerOptions
            {
                AllowedTags = new HashSet<string>(AllowedTags, StringComparer.OrdinalIgnoreCase),
                AllowedAttributes = new HashSet<string>(
                    ["href", "title", "colspan", "rowspan", "span", "start", "reversed", "type"], StringComparer.OrdinalIgnoreCase),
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
            => string.IsNullOrWhiteSpace(html) ? string.Empty : _sanitizer.Sanitize(NormalizeQuillLists(html)).Trim();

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

            // the indentation of nested list items survives the trimming as a marker
            var lines = text.ToString()
                .Split('\n')
                .Select(l => l.Trim().Replace(ListIndent.ToString(), "  "));

            return MultipleBlankLines().Replace(string.Join("\n", lines), "\n\n").Trim();
        }

        /// <inheritdoc />
        public bool ContainsHtml(string? text)
            => !string.IsNullOrWhiteSpace(text) && text.Contains('<') && ParseBody(text).QuerySelector("*") is not null;

        /// <summary>
        /// The Quill editor (FDPG) writes every list as a flat <c>ol</c>: the kind is in
        /// <c>li[data-list=bullet|ordered|checked|unchecked]</c>, the level in the class <c>ql-indent-N</c>, and an empty
        /// <c>span.ql-ui</c> carries the marker. The sanitizer would drop both, so the items are rebuilt as nested
        /// <c>ul</c>/<c>ol</c> before sanitizing. Other HTML is returned unchanged.
        /// </summary>
        private static string NormalizeQuillLists(string html)
        {
            if (!html.Contains("data-list", StringComparison.OrdinalIgnoreCase)
                && !html.Contains("ql-ui", StringComparison.OrdinalIgnoreCase))
            {
                return html;
            }

            var body = ParseBody(html);
            var document = body.Owner!;

            foreach (var marker in body.QuerySelectorAll("span.ql-ui").ToList())
            {
                marker.Remove();
            }

            foreach (var list in body.QuerySelectorAll("ol, ul").Where(l => l.Children.Any(c => c.HasAttribute("data-list"))).ToList())
            {
                // open lists from the outermost to the current level
                var open = new List<(IElement List, int Level)>();

                foreach (var item in list.Children.Where(c => c.LocalName == "li").ToList())
                {
                    var kind = item.GetAttribute("data-list");
                    var tag = kind switch
                    {
                        "ordered" => "ol",
                        null => list.LocalName,
                        _ => "ul",
                    };
                    var level = QuillIndent(item);

                    while (open.Count > 0 && (open[^1].Level > level || (open[^1].Level == level && open[^1].List.LocalName != tag)))
                    {
                        open.RemoveAt(open.Count - 1);
                    }

                    if (open.Count == 0 || open[^1].Level < level)
                    {
                        var newList = document.CreateElement(tag);
                        if (open.Count == 0)
                        {
                            list.Parent!.InsertBefore(newList, list);
                        }
                        else
                        {
                            // a deeper level belongs into the previous item
                            (open[^1].List.LastElementChild ?? open[^1].List).AppendChild(newList);
                        }
                        open.Add((newList, level));
                    }

                    if (kind is "checked" or "unchecked")
                    {
                        item.Prepend(document.CreateTextNode(kind == "checked" ? "\u2611 " : "\u2610 "));
                    }
                    open[^1].List.AppendChild(item);
                }

                list.Remove();
            }

            return body.InnerHtml;
        }

        private static int QuillIndent(IElement element)
        {
            var indent = element.ClassList.FirstOrDefault(c => c.StartsWith(QuillIndentClass, StringComparison.Ordinal));
            return indent is not null && int.TryParse(indent.AsSpan(QuillIndentClass.Length), out var level) ? level : 0;
        }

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
                    var depth = element.Ancestors<IElement>().Count(a => a.LocalName is "ul" or "ol") - 1;
                    text.Append('\n').Append(ListIndent, Math.Max(depth, 0)).Append("- ");
                    AppendText(element, text);
                    continue;
                }

                // a nested list continues the items of its parent list
                if (name is "ul" or "ol" && element.ParentElement?.LocalName == "li")
                {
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
                    if (name is "p" or "h3" or "h4" or "h5" or "h6" or "ul" or "ol" or "dl" or "table" or "blockquote" or "pre")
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
