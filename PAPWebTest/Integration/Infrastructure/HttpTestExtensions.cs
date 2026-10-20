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

using AngleSharp.Html.Dom;
using AngleSharp.Html.Parser;

namespace PAP.Web.Test.Integration.Infrastructure
{
    public static class HttpTestExtensions
    {
        public const string AntiforgeryField = "AntiforgeryFieldname";
        public const string AntiforgeryHeader = "X-CSRF-TOKEN-HEADERNAME";

        public static async Task<IHtmlDocument> GetHtmlAsync(this HttpClient client, string url)
        {
            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return new HtmlParser().ParseDocument(await response.Content.ReadAsStringAsync());
        }

        /// <summary>
        /// Loads a page with a form and returns its antiforgery token. The matching cookie stays in the client.
        /// </summary>
        public static async Task<string> GetAntiforgeryTokenAsync(this HttpClient client, string pageUrl)
        {
            var document = await client.GetHtmlAsync(pageUrl);
            var input = document.QuerySelector($"input[name='{AntiforgeryField}']") as IHtmlInputElement
                ?? throw new InvalidOperationException($"No antiforgery token on {pageUrl}");
            return input.Value;
        }

        /// <summary>POSTs a form including the antiforgery token taken from <paramref name="tokenPageUrl"/>.</summary>
        public static async Task<HttpResponseMessage> PostFormAsync(this HttpClient client, string url, string tokenPageUrl,
            IEnumerable<KeyValuePair<string, string>> fields)
        {
            var token = await client.GetAntiforgeryTokenAsync(tokenPageUrl);
            var content = new FormUrlEncodedContent(fields.Append(new(AntiforgeryField, token)));
            return await client.PostAsync(url, content);
        }
    }
}
