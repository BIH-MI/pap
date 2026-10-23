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
using Microsoft.Extensions.Localization;
using PAP.Domain.Models.PAP.Request;
using PAP.Resources;
using PAP.Web.Extensions;
using PAP.Web.Models.ViewModels.Project;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Person;
using PAP.Web.Shared.Projects;
using PAP.Web.Shared.Tenant;
using PAP.Web.Shared.User;

namespace PAP.Web.Components
{
    [ViewComponent]
    public class NavigationMenu(
        IHttpContextAccessor httpContextAccessor,
        ProjectManager projectManager,
        UserManager userManager,
        IStringLocalizer<Resource> stringLocalizer,
        IStringLocalizer<EnumResource> enumLocalizer,
        IAuthorizationService authService,
        PersonManager personManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var items = await CreateMenuAsync();

            return View(items); // std view
        }

        private async Task<SortedDictionary<int, MenuModel>> CreateMenuAsync()
        {
            SortedDictionary<int, MenuModel> _menu = [];

            var principal = httpContextAccessor?.HttpContext?.User;
            if (principal == null) return _menu;

            // get tenants per permission of user
            List<string> tenantIdsCoord = principal.GetTenantsWithAnyPermission(LegacyPermissions.ViewAllProjects);
            List<string> tenantIdsRequester = principal.GetTenantsWithAnyPermission(LegacyPermissions.CreateRequests);
            List<string> tenantIdsCommittee = principal.GetTenantsWithAnyPermission(LegacyPermissions.CreateVotes);

            var user = await userManager.FindByNameAsync(principal!.Identity?.Name!);
            ArgumentNullException.ThrowIfNull(user);

            var person = await personManager.GetByUserIdAsync(user!.Id);
            ArgumentNullException.ThrowIfNull(person);

            /** REQUESTER **/
            var userProjects = await projectManager.GetProjectsForUserIdAsync(user.Id, [.. tenantIdsRequester]);
            /** END REQUESTER **/

            var model = new NavigationMenuModel()
            {
                /** GENERAL **/
                MayMakeRequests = (await authService.AuthorizeAsync(principal, PAPPermissions.NameFor(PAPResource.Requests, PAPAction.Create))).Succeeded,
                MaySeeAdministration = (await authService.AuthorizeAsync(principal, PAPPermissions.NameFor(PAPResource.Users, PAPAction.View))).Succeeded,
                MaySeeCommittee = (await authService.AuthorizeAsync(principal, PAPPermissions.NameFor(PAPResource.Votes, PAPAction.Create))).Succeeded,
                MaySeeProjects = (await authService.AuthorizeAsync(principal, PAPPermissions.NameFor(PAPResource.Projects, PAPAction.ViewAll))).Succeeded,
                /** END GENERAL **/

                /** COORD **/
                AllCommittees = (await projectManager.GetProjectsInCommitteeAsync([.. tenantIdsCoord])).Count,
                // for coordinators, all projects except drafts, // for coordinators, all projects except drafts
                AllProjects = projectManager.GetAllForTenantId(tenantIdsCoord).Where(p => p.Status != ProjectStatus.Draft).Count(),

                ActiveProjects = (await projectManager.GetProjectsForStatusAsync(ProjectStatus.Approved, tenantIds: [.. tenantIdsCoord])).Count,
                RequestedProjects = (await projectManager.GetProjectsForStatusAsync(ProjectStatus.Review, tenantIds: [.. tenantIdsCoord])).Count,
                ClosedProjects = (await projectManager.GetProjectsForStatusAsync(ProjectStatus.Closed, tenantIds: [.. tenantIdsCoord])).Count,
                InCommitteeProjects = (await projectManager.GetProjectsForStatusAsync(ProjectStatus.InCommittee, tenantIds: [.. tenantIdsCoord])).Count,
                CompletedProjects = (await projectManager.GetProjectsForStatusAsync(ProjectStatus.Completed, tenantIds: [.. tenantIdsCoord])).Count,
                RejectedProjects = (await projectManager.GetProjectsForStatusAsync(ProjectStatus.Rejected, tenantIds: [.. tenantIdsCoord])).Count,

                AssignedProjects = person != null ? person.CoordinatedProjects.Count(p => p.Status != ProjectStatus.Draft) : 0,
                ExternalProjects = person != null ? (await projectManager.GetCoordinatedServicePrincipalProjectsAsync(user!, tenantIds: [.. tenantIdsCoord])).Count : 0,
                AssignedVotesCoordinator = person != null ? (await projectManager.GetProjectsInCommitteeForCoordinatorAsync(person.ID, [.. tenantIdsCoord])).Count : 0,

                UnassignedProjects = projectManager.GetNotCoordinated(tenantIds: [.. tenantIdsCoord], excluded: ProjectStatus.Draft).Count(),
                /** END COORD **/

                /* COMMITTEE */
                AssignedVotes = person != null ? (await projectManager.GetProjectsInCommitteeForMemberAsync(person.ID, [.. tenantIdsCommittee])).Count : 0, // committees assigned
                AllAssignedVotes = person != null ? (await projectManager.GetProjectsForCommitteeMemberAsync(person.ID, [.. tenantIdsCommittee])).Count : 0, // committees assigneds
                /* END COMMITTEE */
            };

            if (model.MaySeeProjects)
            {
                var main1 = new MenuModel() { Name = stringLocalizer["CoordinatorsView"], SortOrder = 1, Opened = true }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.ViewAll));
                main1.AddChild(new MenuModel() { Name = stringLocalizer["AllProjects"], SortOrder = 1, BadgeCount = model.AllProjects, Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.All } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.ViewAll)));

                var sub1 = new MenuModel() { Name = stringLocalizer["ProjectManagementByStatus"], SortOrder = 2 }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.ViewAll));
                sub1.AddChild(new MenuModel() { Name = enumLocalizer["ProjectStatus_Review"], SortOrder = 1, BadgeCount = model.RequestedProjects, Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.All, status = ProjectStatus.Review } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.ViewAll)));
                sub1.AddChild(new MenuModel() { Name = enumLocalizer["ProjectStatus_InCommittee"], SortOrder = 2, BadgeCount = model.InCommitteeProjects, Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.All, status = ProjectStatus.InCommittee } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.ViewAll)));
                sub1.AddChild(new MenuModel() { Name = enumLocalizer["ProjectStatus_Approved"], SortOrder = 3, BadgeCount = model.ActiveProjects, Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.All, status = ProjectStatus.Approved } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.ViewAll)));
                sub1.AddChild(new MenuModel() { Name = enumLocalizer["ProjectStatus_Completed"], SortOrder = 4, BadgeCount = model.CompletedProjects, Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.All, status = ProjectStatus.Completed } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.ViewAll)));
                sub1.AddChild(new MenuModel() { Name = enumLocalizer["ProjectStatus_Closed"], SortOrder = 5, BadgeCount = model.ClosedProjects, Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.All, status = ProjectStatus.Closed } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.ViewAll)));
                sub1.AddChild(new MenuModel() { Name = enumLocalizer["ProjectStatus_Rejected"], SortOrder = 6, BadgeCount = model.RejectedProjects, Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.All, status = ProjectStatus.Rejected } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.ViewAll)));

                main1.AddChild(sub1);

                main1.AddChild(new MenuModel() { Name = stringLocalizer["MyAssignedExternalProjects"], SortOrder = 3, BadgeCount = model.ExternalProjects, Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.External } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.ViewAll)));
                main1.AddChild(new MenuModel() { Name = stringLocalizer["UnassignedProjects"], SortOrder = 4, BadgeCount = model.UnassignedProjects, Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.UnAssigned } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.ViewAll)));
                main1.AddChild(new MenuModel() { Name = stringLocalizer["MyAssignedProjects"], SortOrder = 5, BadgeCount = model.AssignedProjects, Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.Assigned } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View)));
                main1.AddChild(new MenuModel() { Name = stringLocalizer["ToMyAssignedVotes"], SortOrder = 6, BadgeCount = model.AssignedVotesCoordinator, Controller = "Committee", Action = "Index", Parameter = new { filter = ProjectViewFilter.Assigned } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Votes, PAPAction.ViewAll)));
                main1.AddChild(new MenuModel() { Name = stringLocalizer["ToAllVotes"], SortOrder = 7, BadgeCount = model.AllCommittees, Controller = "Committee", Action = "Index", Parameter = new { filter = ProjectViewFilter.All } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Votes, PAPAction.ViewAll)));

                _menu.AddMenuItem(main1);
            }

            if (model.MayMakeRequests)
            {
                var main2 = new MenuModel() { Name = stringLocalizer["OwnProjects"], SortOrder = 2, Opened = true }.RequirePermission(PAPPermissions.NameFor(PAPResource.Requests, PAPAction.View));
                main2.AddChild(new MenuModel() { Name = stringLocalizer["ProjectCreate"], SortOrder = 1, Controller = "Project", Action = "Initiate" }.RequirePermission(PAPPermissions.NameFor(PAPResource.Requests, PAPAction.Create)));
                main2.AddChild(new MenuModel() { Name = stringLocalizer["AllProjects"], SortOrder = 2, BadgeCount = userProjects.Count, Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.My } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View)));

                var sub1 = new MenuModel() { Opened = true, Name = stringLocalizer["ProjectManagementByStatus"], SortOrder = 2 }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View));
                sub1.AddChild(new MenuModel() { Name = enumLocalizer["ProjectStatus_Draft"], SortOrder = 3, BadgeCount = userProjects.Count(x => x.Status == ProjectStatus.Draft), Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.My, status = ProjectStatus.Draft } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View)));
                sub1.AddChild(new MenuModel() { Name = enumLocalizer["ProjectStatus_Review"], SortOrder = 4, BadgeCount = userProjects.Count(x => x.Status == ProjectStatus.Review), Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.My, status = ProjectStatus.Review } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View)));
                sub1.AddChild(new MenuModel() { Name = enumLocalizer["ProjectStatus_InCommittee"], SortOrder = 5, BadgeCount = userProjects.Count(x => x.Status == ProjectStatus.InCommittee), Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.My, status = ProjectStatus.InCommittee } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View)));
                sub1.AddChild(new MenuModel() { Name = enumLocalizer["ProjectStatus_Approved"], SortOrder = 6, BadgeCount = userProjects.Count(x => x.Status == ProjectStatus.Approved), Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.My, status = ProjectStatus.Approved } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View)));
                sub1.AddChild(new MenuModel() { Name = enumLocalizer["ProjectStatus_Completed"], SortOrder = 7, BadgeCount = userProjects.Count(x => x.Status == ProjectStatus.Completed), Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.My, status = ProjectStatus.Completed } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View)));
                sub1.AddChild(new MenuModel() { Name = enumLocalizer["ProjectStatus_Closed"], SortOrder = 8, BadgeCount = userProjects.Count(x => x.Status == ProjectStatus.Closed), Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.My, status = ProjectStatus.Closed } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View)));
                sub1.AddChild(new MenuModel() { Name = enumLocalizer["ProjectStatus_Rejected"], SortOrder = 9, BadgeCount = userProjects.Count(x => x.Status == ProjectStatus.Rejected), Controller = "Project", Action = "Index", Parameter = new { filter = ProjectViewFilter.My, status = ProjectStatus.Rejected } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View)));
                main2.AddChild(sub1);

                _menu.AddMenuItem(main2);
            }

            if (model.MaySeeCommittee)
            {
                var main6 = new MenuModel() { Name = stringLocalizer["VotersView"], SortOrder = 3, Opened = true };
                main6.AddChild(new MenuModel() { Name = stringLocalizer["MyOpenVotes"], SortOrder = 1, BadgeCount = model.AssignedVotes, Controller = "Committee", Action = "Index", Parameter = new { filter = ProjectViewFilter.My } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Votes, PAPAction.View)));
                main6.AddChild(new MenuModel() { Name = stringLocalizer["AllAssignedToMe"], SortOrder = 1, BadgeCount = model.AllAssignedVotes, Controller = "Committee", Action = "Index", Parameter = new { filter = ProjectViewFilter.Assigned, status = ProjectStatus.Unknown } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Votes, PAPAction.View)));

                _menu.AddMenuItem(main6);
            }

            if (model.MaySeeAdministration)
            {
                var main5 = new MenuModel() { Name = stringLocalizer["Administration"], SortOrder = 4, Opened = true }.RequirePermission(PAPPermissions.NameFor(PAPResource.Users, PAPAction.View));

                if ((await userManager.GetNotApprovedAsync()).Count > 0)
                {
                    main5.AddChild(new MenuModel() { Name = stringLocalizer["NewUsers"], SortOrder = 2, BadgeCount = (await userManager.GetNotApprovedAsync()).Count, Controller = "Users", Action = "Index", Parameter = new { filter = "new" } }.RequirePermission(PAPPermissions.NameFor(PAPResource.Users, PAPAction.Approve)));
                }
                main5.AddChild(new MenuModel() { Name = stringLocalizer["Roles"], SortOrder = 3, Controller = "Roles", Action = "Index" }.RequirePermission(PAPPermissions.NameFor(PAPResource.Roles, PAPAction.View)));
                main5.AddChild(new MenuModel() { Name = stringLocalizer["Users"], SortOrder = 1, Controller = "Users", Action = "Index" }.RequirePermission(LegacyPermissions.ViewUsers));
                main5.AddChild(new MenuModel() { Name = stringLocalizer["Tenants"], SortOrder = 4, Controller = "Tenants", Action = "Index" }.RequirePermission(PAPPermissions.NameFor(PAPResource.Tenants, PAPAction.ViewAll)));
                // the page additionally requires the system administrator flag
                main5.AddChild(new MenuModel() { Name = stringLocalizer["WorkerAdministration"], SortOrder = 5, Controller = "WorkerAdmin", Action = "Index" }.RequirePermission(LegacyPermissions.ViewOperations));

                _menu.AddMenuItem(main5);
            }

            return _menu;
        }
    }

    /// <summary>
    /// Comparer for comparing two keys, handling equality as beeing greater
    /// Use this Comparer e.g. with SortedLists or SortedDictionaries, that don't allow duplicate keys.
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    public class DuplicateKeyComparer<TKey> : IComparer<TKey>
        where TKey : IComparable
    {
        public int Compare(TKey? x, TKey? y)
        {
            if (object.Equals(x, default(TKey)) || object.Equals(y, default(TKey))) { return 0; }

            int result = x!.CompareTo(y);

            if (result == 0)
                return 1;

            // Handle equality as being greater. Note: this will break Remove(key) or
            // IndexOfKey(key) since the comparer never returns 0 to signal key equality
            else
                return result;
        }
    }
}