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
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using PAP.Resources;
using System.Globalization;

namespace PAP.Web.Shared.Filters
{
    public class AllowXRequestsFilter(
        IMemoryCache cache,
        IStringLocalizer<Resource> localizer,
        string name,
        int seconds,
        int requests,
        string? messageKey,
        string? fallbackMessage) : IActionFilter
    {
        private readonly IMemoryCache _cache = cache;
        private readonly IStringLocalizer<Resource> _localizer = localizer;

        private readonly string _name = name;
        private readonly int _seconds = seconds;
        private readonly int _requests = requests;
        private readonly string? _messageKey = messageKey;
        private readonly string? _fallbackMessage = fallbackMessage;

        private class Int32Value { public int Value { get; set; } = 1; }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var key = $"AllowXRequestsEveryXSeconds-{_name}-{context.HttpContext.Connection.RemoteIpAddress}";
            var allow = false;

            if (!_cache.TryGetValue(key, out Int32Value current))
            {
                _cache.Set(key, new Int32Value(),
                    new MemoryCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromSeconds(_seconds)));
                allow = true;
            }
            else
            {
                current.Value++;
                if (current.Value <= _requests) allow = true;
            }

            if (!allow)
            {
                var raw = !string.IsNullOrWhiteSpace(_messageKey) ? _localizer[_messageKey] : null;
                var text = !string.IsNullOrWhiteSpace(raw) && !Equals(raw.ResourceNotFound, true)
                    ? raw!
                    : (_fallbackMessage ?? "You have performed this action more than {x} times in the last {n} seconds.");

                var payload = text
                    .Replace("{x}", _requests.ToString(CultureInfo.CurrentCulture))
                    .Replace("{n}", _seconds.ToString(CultureInfo.CurrentCulture));

                context.HttpContext.Response.StatusCode = 429;
                context.Result = new ContentResult { Content = payload };
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }

}
