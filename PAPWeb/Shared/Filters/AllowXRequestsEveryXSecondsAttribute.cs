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

using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using PAP.Resources;

namespace PAP.Web.Shared.Filters
{
    [AttributeUsage(AttributeTargets.Method)]
    public class AllowXRequestsEveryXSecondsAttribute : Attribute, IFilterFactory
    {
        public string Name { get; set; } = default!;
        public int Seconds { get; set; }
        public int Requests { get; set; }
        public string? MessageKey { get; set; }
        public string? Message { get; set; }

        public bool IsReusable => false;

        public IFilterMetadata CreateInstance(IServiceProvider serviceProvider)
        {
            var cache = serviceProvider.GetRequiredService<IMemoryCache>();
            var loc = serviceProvider.GetRequiredService<IStringLocalizer<Resource>>();

            return new AllowXRequestsFilter(cache, loc, Name, Seconds, Requests, MessageKey, Message);
        }
    }
}