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
using Microsoft.Extensions.Localization;
using PAP.Resources;
using PAP.Web.Extensions;
using PAP.Web.Shared.Projects;

namespace PAP.Web.Shared.Filters
{
    public class AssignedOrOwnedFilter : ProjectFilterAttribute
    {
        private readonly IStringLocalizer<Resource> _localizer;
        public AssignedOrOwnedFilter(ProjectManager projectManager, string identifier, IStringLocalizer<Resource> localizer) : base(projectManager)
        {
            IdentyfierName = identifier;
            _localizer = localizer;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var project = GetProject(context);
            var username = context?.HttpContext?.User?.Identity?.Name;

            if (context != null && context.Controller is Controller controller)
            {
                if (project == null)
                {
                    controller.AddNotification(_localizer["MessageProjectNotFound"], NotificationType.Info);
                    context.Result = new RedirectToRouteResult(new { controller = context.RouteData.Values["controller"], action = "Index" });
                }
                else
                {
                    if (!project.CommitteeMembers.Any(m => m.Email == username)
                        && project.Requester?.Email != username
                        && project.PrimaryCoordinator != null && project.PrimaryCoordinator?.Email != username &&
                            project.SecondaryCoordinator?.Email != username)
                    {
                        controller.AddNotification(_localizer["MessageProjectAccessNotAuthorized"], NotificationType.Warning);
                        context.Result = new RedirectToRouteResult(new { controller = context.RouteData.Values["controller"], action = "Index" });
                    }
                }
            }
        }
    }
}