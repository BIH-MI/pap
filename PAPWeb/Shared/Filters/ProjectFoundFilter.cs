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
using PAP.Resources;
using PAP.Web.Extensions;
using PAP.Web.Shared.Projects;

namespace PAP.Web.Shared.Filters
{
    public class ProjectFoundFilter : ProjectFilterAttribute
    {
        /// <summary>
        /// Redirects to the project list with a notification if the project referenced by the route value does not exist.
        /// </summary>
        /// <param name="projectManager"></param>
        /// <param name="identifier"></param>
        public ProjectFoundFilter(ProjectManager projectManager, string identifier) : base(projectManager)
        {
            IdentyfierName = identifier;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var project = GetProject(context);
            if (project == null && context.Controller is Controller controller)
            {
                controller.AddNotification(Resource.MessageProjectNotFound, NotificationType.Info);
                context.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new { controller = "Project", action = "Index" })
                );

                return;
            }

            base.OnActionExecuting(context);
        }
    }
}