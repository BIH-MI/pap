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

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Localization;
using PAP.Resources;
using PAP.Web.Extensions;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Projects;

namespace PAP.Web.Shared.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class AssignedPermissionOwnedFilter : ProjectFilterAttribute
    {
        private readonly IStringLocalizer<Resource> _localizer;
        private readonly IAuthorizationService _authService;
        private readonly string[] _permissions;

        public AssignedPermissionOwnedFilter(
            ProjectManager projectManager,
            string identifier,
            IAuthorizationService authService,
            IStringLocalizer<Resource> localizer,
            params string[] permissions) : base(projectManager)
        {
            IdentyfierName = identifier;
            _localizer = localizer;
            _permissions = permissions;
            _authService = authService;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var project = GetProject(context);
            var username = context.HttpContext.User?.Identity?.Name;

            if (context.Controller is not Controller controller)
            {
                await next();
                return;
            }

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

            if (string.IsNullOrWhiteSpace(username))
            {
                controller.AddNotification(_localizer["MessageProjectAccessNotAuthorized"], NotificationType.Warning);
                context.Result = new RedirectToRouteResult(new
                {
                    controller = context.RouteData.Values["controller"]?.ToString(),
                    action = "Index"
                });
                return;
            }

            var authorized = ProjectParticipation.IsParticipant(project, context.HttpContext.User!)
                || await _authService.AuthorizePermissionInTenantAsync(context.HttpContext.User!, project.Tenant, _permissions);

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

            await next();
        }
    }
}
