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

using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PAP.Web.Shared.Filters
{
    /// <summary>
    /// Runs the FluentValidation validator registered for an action argument and adds its errors to the model state,
    /// as the automatic validation of the discontinued package FluentValidation.AspNetCore did with its default
    /// settings: only the argument itself is validated, not its child properties or the elements of a collection
    /// argument. Registered as a global filter that runs before all other action filters, so filters and actions
    /// that check <c>ModelState.IsValid</c> see the errors.
    /// </summary>
    public class FluentValidationFilter : IAsyncActionFilter, IOrderedFilter
    {
        public int Order => int.MinValue;

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            foreach (var parameter in context.ActionDescriptor.Parameters)
            {
                if (!context.ActionArguments.TryGetValue(parameter.Name, out var argument) || argument is null)
                {
                    continue;
                }

                var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
                if (context.HttpContext.RequestServices.GetService(validatorType) is not IValidator validator)
                {
                    continue;
                }

                var result = await validator.ValidateAsync(
                    new ValidationContext<object>(argument), context.HttpContext.RequestAborted);

                var prefix = ModelPrefix(context, parameter.BindingInfo?.BinderModelName ?? parameter.Name);
                foreach (var error in result.Errors)
                {
                    var key = string.IsNullOrEmpty(prefix) ? error.PropertyName
                        : string.IsNullOrEmpty(error.PropertyName) ? prefix
                        : $"{prefix}.{error.PropertyName}";
                    context.ModelState.AddModelError(key, error.ErrorMessage);
                }
            }

            await next();
        }

        /// <summary>
        /// The prefix the model binder used: the parameter name when the request has values like "model.Name",
        /// otherwise none (the usual case, the form fields are named like the properties).
        /// </summary>
        private static string ModelPrefix(ActionExecutingContext context, string name)
        {
            var request = context.HttpContext.Request;
            bool HasPrefix(IEnumerable<string> keys) => keys.Any(k =>
                k.StartsWith(name + ".", StringComparison.OrdinalIgnoreCase) ||
                k.StartsWith(name + "[", StringComparison.OrdinalIgnoreCase));

            return HasPrefix(request.Query.Keys) || (request.HasFormContentType && HasPrefix(request.Form.Keys))
                ? name
                : string.Empty;
        }
    }
}
