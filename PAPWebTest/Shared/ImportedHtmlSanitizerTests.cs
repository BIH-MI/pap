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

using AngleSharp.Html.Parser;
using PAP.Web.Shared.Html;

namespace PAP.Web.Test.Shared
{
    /// <summary>
    /// Imported descriptions (FDPG) are shown as HTML; only the formatting allowlist may survive.
    /// </summary>
    public class ImportedHtmlSanitizerTests
    {
        private readonly ImportedHtmlSanitizer _sanitizer = new();

        [Theory]
        [InlineData("<p>Text</p>")]
        [InlineData("<p>a<br>b</p>")]
        [InlineData("<ul><li>a</li></ul>")]
        [InlineData("<ol><li>a</li></ol>")]
        [InlineData("<p><strong>a</strong><b>b</b><em>c</em><i>d</i><u>e</u></p>")]
        [InlineData("<h3>a</h3><h4>b</h4><h5>c</h5><h6>d</h6>")]
        [InlineData("<table><thead><tr><th>a</th></tr></thead><tbody><tr><td colspan=\"2\">b</td></tr></tbody></table>")]
        public void AllowedFormatting_IsKept(string html) =>
            Assert.Equal(html, _sanitizer.Sanitize(html));

        [Theory]
        [InlineData("<p>ok</p><script>alert(1)</script>")]
        [InlineData("<p>ok</p><SCRIPT SRC=//evil.example/x.js></SCRIPT>")]
        [InlineData("<p>ok</p><scr<script>ipt>alert(1)</script>")]
        [InlineData("<p>ok</p><img src=x onerror=alert(1)>")]
        [InlineData("<p onclick=\"alert(1)\">ok</p>")]
        [InlineData("<p style=\"background:url(javascript:alert(1))\">ok</p>")]
        [InlineData("<p>ok</p><iframe src=\"https://evil.example\"></iframe>")]
        [InlineData("<p>ok</p><svg onload=alert(1)><circle/></svg>")]
        [InlineData("<p>ok</p><math><mtext><script>alert(1)</script></mtext></math>")]
        [InlineData("<p>ok</p><template><script>alert(1)</script></template>")]
        [InlineData("<p>ok</p><style>p{color:red}</style>")]
        [InlineData("<p>ok</p><form action=\"https://evil.example\"><input name=x></form>")]
        [InlineData("<p class=\"x\" id=\"y\" data-x=\"z\">ok</p>")]
        [InlineData("<p>ok</p><object data=\"x\"></object><embed src=\"x\">")]
        public void DangerousMarkup_IsRemoved(string html)
        {
            var result = _sanitizer.Sanitize(html);

            Assert.Contains("ok", result);
            AssertNoActiveContent(result);
        }

        [Theory]
        [InlineData("javascript:alert(1)")]
        [InlineData("JaVaScRiPt:alert(1)")]
        [InlineData("java&#x09;script:alert(1)")]
        [InlineData("&#106;avascript:alert(1)")]
        [InlineData("data:text/html;base64,PHNjcmlwdD5hbGVydCgxKTwvc2NyaXB0Pg==")]
        [InlineData("vbscript:msgbox(1)")]
        public void UnsafeLinkSchemes_LoseTheirTarget(string href)
        {
            var result = _sanitizer.Sanitize($"<a href=\"{href}\">link</a>");

            Assert.Contains("link", result);
            Assert.DoesNotContain("href", result, StringComparison.OrdinalIgnoreCase);
        }

        [Theory]
        [InlineData("https://www.fdpg.de/info")]
        [InlineData("http://example.org")]
        [InlineData("mailto:info@example.org")]
        public void SafeLinks_OpenInANewTabWithoutReferrer(string href)
        {
            var result = _sanitizer.Sanitize($"<a href=\"{href}\" target=\"_self\" rel=\"opener\">link</a>");

            var link = new HtmlParser().ParseDocument(result).QuerySelector("a")!;
            Assert.Equal(href, link.GetAttribute("href"));
            Assert.Equal("_blank", link.GetAttribute("target"));
            Assert.Equal("noopener noreferrer nofollow", link.GetAttribute("rel"));
        }

        [Fact]
        public void TopLevelHeadings_AreDemoted() =>
            Assert.Equal("<h3>a</h3><h4>b</h4>", _sanitizer.Sanitize("<h1>a</h1><h2>b</h2>"));

        [Fact]
        public void ContainersWithoutAttributes_KeepTheirText() =>
            Assert.Equal("<div><span>a</span></div>", _sanitizer.Sanitize("<div style=\"x\"><span class=\"y\">a</span></div>"));

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Empty_StaysEmpty(string? html)
        {
            Assert.Equal(string.Empty, _sanitizer.Sanitize(html));
            Assert.Equal(string.Empty, _sanitizer.ToPlainText(html));
        }

        [Fact]
        public void PlainText_KeepsParagraphsAndLists()
        {
            var html = "<p>Ziel   der\n Studie</p><ul><li>Kohorte A</li><li><b>Kohorte</b> B</li></ul><p>Zeile 1<br>Zeile 2</p><p>Siehe Anlage Projektantrag</p>";

            Assert.Equal(
                "Ziel der Studie\n\n- Kohorte A\n- Kohorte B\n\nZeile 1\nZeile 2\n\nSiehe Anlage Projektantrag",
                _sanitizer.ToPlainText(html));
        }

        [Fact]
        public void PlainText_SeparatesTableCells() =>
            Assert.Equal(
                "Merkmal | Wert\nAlter | 18-65",
                _sanitizer.ToPlainText("<table><tr><th>Merkmal</th><th>Wert</th></tr><tr><td>Alter</td><td>18-65</td></tr></table>"));

        [Fact]
        public void PlainText_DropsScriptsAndDecodesEntities() =>
            Assert.Equal(
                "a < b & c",
                _sanitizer.ToPlainText("<p>a &lt; b &amp; c</p><script>alert(1)</script>"));

        [Theory]
        [InlineData("<p>Text</p>", true)]
        [InlineData("Text<br>mehr", true)]
        [InlineData("<p>Daten</p>\nAnzahl:5", true)]
        [InlineData("Normaler Text\nmit Zeilen", false)]
        [InlineData("Anzahl < 5 & mehr > 3", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void ContainsHtml_DetectsElementsOnly(string? text, bool expected) =>
            Assert.Equal(expected, _sanitizer.ContainsHtml(text));

        private static void AssertNoActiveContent(string html)
        {
            var document = new HtmlParser().ParseDocument(html);
            foreach (var element in document.Body!.QuerySelectorAll("*"))
            {
                Assert.DoesNotContain(element.LocalName, new[] { "script", "style", "iframe", "img", "svg", "math", "template", "form", "input", "object", "embed" });
                foreach (var attribute in element.Attributes)
                {
                    Assert.DoesNotContain(attribute.Name, new[] { "style", "class", "id", "src", "action" });
                    Assert.False(attribute.Name.StartsWith("on", StringComparison.OrdinalIgnoreCase), $"event handler {attribute.Name}");
                    Assert.False(attribute.Name.StartsWith("data-", StringComparison.OrdinalIgnoreCase), $"data attribute {attribute.Name}");
                }
            }
            Assert.DoesNotContain("alert(1)", html);
        }
    }
}
