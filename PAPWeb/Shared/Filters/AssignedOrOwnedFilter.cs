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

            var username = context.HttpContext.User?.Identity?.Name;
            if (string.IsNullOrWhiteSpace(username))
            {
                if (context.Controller is Controller c0)
                {
                    c0.AddNotification(_localizer["MessageProjectAccessNotAuthorized"], NotificationType.Warning);
                    context.Result = new RedirectToRouteResult(new
                    {
                        controller = context.RouteData.Values["controller"]?.ToString(),
                        action = "Index"
                    });
                }
                return;
            }

            if (context.Controller is not Controller controller)
                return;

            if (project is null)
            {
                controller.AddNotification(_localizer["MessageProjectNotFound"], NotificationType.Info);
                context.Result = new RedirectToRouteResult(new
                {
                    controller = context.RouteData.Values["controller"]?.ToString(),
                    action = "Index"
                });
                return;
            }

            static bool EqEmail(string? a, string b) => !string.IsNullOrWhiteSpace(a) && string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

            var isMember = project.CommitteeMembers?.Any(m => EqEmail(m?.Email, username)) == true;
            var isRequester = EqEmail(project.Requester?.Email, username);
            var isPrimary = EqEmail(project.PrimaryCoordinator?.Email, username);
            var isSecondary = EqEmail(project.SecondaryCoordinator?.Email, username);

            var authorized = isMember || isRequester || isPrimary || isSecondary;

            if (!authorized)
            {
                controller.AddNotification(_localizer["MessageProjectAccessNotAuthorized"], NotificationType.Warning);
                context.Result = new RedirectToRouteResult(new
                {
                    controller = context.RouteData.Values["controller"]?.ToString(),
                    action = "Index"
                });
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}