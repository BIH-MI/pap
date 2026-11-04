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
using PAP.Web.Shared.Tenant;

namespace PAP.Web.Shared.Filters
{
    /// <summary>
    /// Checks a request module against the loaded project: the project's tenant must be one of the
    /// <c>tenantNames</c> (module availability) and the user must hold one of the permissions in exactly this tenant.
    /// Replaces the former, ineffective <c>Permission(..., Tenants = [...])</c>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class ProjectTenantPermissionFilter : ProjectFilterAttribute
    {
        private readonly TenantManager _tenantManager;
        private readonly IAuthorizationService _authService;
        private readonly IStringLocalizer<Resource> _localizer;
        private readonly string[] _tenantNames;
        private readonly string[] _permissions;

        public ProjectTenantPermissionFilter(
            ProjectManager projectManager,
            TenantManager tenantManager,
            IAuthorizationService authService,
            IStringLocalizer<Resource> localizer,
            string identifier,
            string[] tenantNames,
            string[] permissions) : base(projectManager)
        {
            IdentyfierName = identifier;
            _tenantManager = tenantManager;
            _authService = authService;
            _localizer = localizer;
            _tenantNames = tenantNames;
            _permissions = permissions;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var project = GetProject(context);
            var tenant = project is null ? null : await _tenantManager.GetByIdAsync(project.Tenant);

            var allowed = tenant is not null
                && _tenantNames.Contains(tenant.Name, StringComparer.OrdinalIgnoreCase)
                && await _authService.AuthorizePermissionInTenantAsync(context.HttpContext.User, tenant.Id, _permissions);

            if (!allowed)
            {
                if (context.Controller is Controller controller)
                    controller.AddNotification(_localizer["MessageProjectAccessNotAuthorized"], NotificationType.Warning);

                context.Result = new RedirectToRouteResult(new RouteValueDictionary(new { controller = "Project", action = "Index" }));
                return;
            }

            await next();
        }
    }
}
