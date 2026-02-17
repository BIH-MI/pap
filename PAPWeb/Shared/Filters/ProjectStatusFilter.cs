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
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using PAP.Domain.Models.PAP.Request;
using PAP.Resources;
using PAP.Web.Extensions;
using PAP.Web.Shared.Projects;

namespace PAP.Web.Shared.Filters
{
    public class ProjectStatusFilter : ProjectFilterAttribute
    {
        private readonly ProjectStatus _expectedStatus;
        public ProjectStatusFilter(ProjectManager projectManager, string identifier, ProjectStatus expectedStatus) : base(projectManager)
        {
            IdentyfierName = identifier;
            _expectedStatus = expectedStatus;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var project = GetProject(context);

            var adescriptor = context.ActionDescriptor as ControllerActionDescriptor;
            var isPartialViewResult = adescriptor?.MethodInfo.ReturnType == typeof(Task<PartialViewResult>) || adescriptor?.MethodInfo.ReturnType == typeof(PartialViewResult);

            if (context.Controller is Controller controller)
            {
                if (project == null)
                {
                    controller.AddNotification(Resource.MessageProjectNotFound, NotificationType.Info);
                    context.Result = isPartialViewResult ? new ObjectResult(Resource.MessageProjectNotFound) { StatusCode = 404 } : new RedirectToRouteResult(
                        new RouteValueDictionary(new { controller = "Project", action = "Index" })
                    );

                    return;
                }
                else
                {
                    if (project.Status != _expectedStatus)
                    {
                        var message = string.Format(Resource.MessageProjectStatus, _expectedStatus.ToString());
                        controller.AddNotification(message, NotificationType.Warning);
                        context.Result = isPartialViewResult ? new ObjectResult(message) { StatusCode = 409 } : new RedirectToRouteResult(
                            new RouteValueDictionary(new { controller = "Project", action = "Index" })
                        );
                    }

                    return;
                }
            }

            base.OnActionExecuting(context);
        }
    }
}