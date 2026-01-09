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
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;
using PAP.Web.Extensions;
using System.Net.Mime;

namespace PAP.Web.Shared.Filters
{
    public class ValidateModelImportAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.Controller is Controller controller)
            {
                var serialisedModelState = controller.TempData.Get<ModelStateDictionary>(TempDataExtensions.MODELSTATE);
                if (serialisedModelState != null)
                {
                    // Only Import if we are viewing
                    if (context.Result is ViewResult)
                    {
                        context.ModelState.Merge(serialisedModelState);
                    }
                    else
                    {
                        // Otherwise remove it.
                        controller.TempData.Remove(TempDataExtensions.MODELSTATE);
                    }
                }
            }

            base.OnActionExecuting(context);
        }
    }

    public class ValidateModelExportAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.Controller is Controller controller && !context.ModelState.IsValid)
            {
                if (context.HttpContext.Request.IsAjax())
                {
                    var result = new ContentResult();
                    var content = JsonConvert.SerializeObject(
                        context.ModelState,
                        new JsonSerializerSettings
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        });
                    result.Content = content;
                    result.ContentType = MediaTypeNames.Application.Json;

                    context.HttpContext.Response.StatusCode = 400;
                    context.Result = result;
                }
                else
                {
                    if (context.ModelState != null)
                    {
                        controller.TempData.Put(TempDataExtensions.MODELSTATE, context.ModelState);

                        // redirect to get action
                        // context.Result = new RedirectToRouteResult(context.RouteData.Values);
                    }
                }
            }

            base.OnActionExecuting(context);
        }
    }
}