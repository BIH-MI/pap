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

using FluentEmail.Core.Interfaces;
using FluentEmail.Razor;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RazorLight;

namespace PAP.Web.Extensions
{
    public static class FluentEmailExtensions
    {
        public static FluentEmailServicesBuilder AddInjectedRazorRenderer(
            this FluentEmailServicesBuilder builder)
        {
            builder.Services.TryAddSingleton<ITemplateRenderer, InjectedRazorRenderer>();
            return builder;
        }
    }

    public class InjectedRazorRenderer(IRazorLightEngine engine) : ITemplateRenderer
    {
        private readonly IRazorLightEngine _engine = engine;

        public string Parse<T>(string template, T model, bool isHtml = true)
        {
            return ParseAsync(template, model, isHtml).GetAwaiter().GetResult();
        }

        public Task<string> ParseAsync<T>(string template, T model, bool isHtml = true)
        {
            dynamic? val = (model as IViewBagModel)?.ViewBag;
            return _engine.CompileRenderStringAsync<T>(RazorRenderer.GetHashString(template), template, model, val);
        }
    }
}