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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using PAP.Domain.Models.PAP.Committee;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Resources;
using PAP.Web.Extensions;
using PAP.Web.Models.Mappers;
using PAP.Web.Models.ViewModels.Committee;
using PAP.Web.Models.ViewModels.Project;
using PAP.Web.Services.EmailService;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Filters;
using PAP.Web.Shared.Permission;
using PAP.Web.Shared.Person;
using PAP.Web.Shared.Projects;
using PAP.Web.Shared.Tenant;
using PAP.Web.Shared.User;
using System.Data;
using System.Security.Claims;
using System.Text.Json;

namespace PAP.Web.Controllers
{
    public class CommitteeController(
        ProjectManager projectManager, 
        IStringLocalizer<Resource> localizer,
        IAuthorizationService authService, 
        PersonManager personManager,
        ProjectActionEvaluator projectActionEvaluator,
        ILogger<CommitteeController> logger) : BaseController<CommitteeController>(logger)
    {
        private readonly ProjectManager _projectManager = projectManager;
        private readonly IStringLocalizer<Resource> _localizer = localizer;
        private readonly IAuthorizationService _authService = authService;
        private readonly PersonManager _personManager = personManager;
        private readonly ProjectActionEvaluator _projectActionEvaluator = projectActionEvaluator;

        // GET: /Committee/
        [Permission(PAPPermissions.Votes.ViewOwn, PAPPermissions.Votes.CastOwn, PAPPermissions.Projects.ListTenant)]
        public async Task<ActionResult> Index(
            ProjectViewFilter filter,
            [FromServices] UserManager userManager,
            ProjectStatus status = ProjectStatus.InCommittee)
        {
            var currentUser = await userManager.FindByNameAsync(User.Identity!.Name!);
            var personId = (await _personManager.GetByUserIdAsync(currentUser!.Id))!.ID;
            // coordinator overview over the tenant; committee members only see their own committees
            bool canViewAll = (await _authService.AuthorizeAsync(User, PAPPermissions.Projects.ListTenant)).Succeeded;

            List<Project> projects;

            IEnumerable<Project> rawProjects = [];
            IEnumerable<string> permittedTenants = [];

            switch (filter)
            {
                case ProjectViewFilter.All:
                case ProjectViewFilter.None:
                    if (canViewAll)
                    {
                        // get all projects that have been in Status inCommittee
                        rawProjects = await _projectManager.GetProjectsInCommitteeAsync();
                        permittedTenants = User.GetTenantsWithAnyPermission(PAPPermissions.Projects.ListTenant);
                    }
                    break;

                case ProjectViewFilter.Assigned when status == ProjectStatus.InCommittee:
                    if (canViewAll)
                    {
                        // get all projects in status inCommittee where current user is coordinator
                        rawProjects = await _projectManager.GetProjectsInCommitteeForCoordinatorAsync(personId);
                        permittedTenants = User.GetTenantsWithAnyPermission(PAPPermissions.Projects.ListTenant);
                    }
                    break;

                case ProjectViewFilter.Assigned when status == ProjectStatus.Unknown:
                    // get all projects where current user is committee member
                    rawProjects = await _projectManager.GetProjectsForCommitteeMemberAsync(personId);
                    permittedTenants = User.GetTenantsWithAnyPermission(PAPPermissions.Votes.ViewOwn, PAPPermissions.Votes.CastOwn);
                    break;

                case ProjectViewFilter.My:
                    // get all projects where current user is a member of the committee
                    rawProjects = await _projectManager.GetProjectsInCommitteeForMemberAsync(personId);
                    permittedTenants = User.GetTenantsWithAnyPermission(PAPPermissions.Votes.ViewOwn, PAPPermissions.Votes.CastOwn);
                    break;
            }

            projects = [.. rawProjects.Where(p => permittedTenants.Contains(p.Tenant))];

            /** Mapping **/
            var model = CommitteeMapper.ToIndexCommittees(projects, User!.Identity!.Name!);

            return View(model);
        }

        //
        // POST: /Committee/Vote/2
        [HttpPost]
        [TypeFilter<ProjectFoundFilter>(Arguments = ["id"])]
        [TypeFilter<AssignedCommitteeFilter>(Arguments = ["id"])]
        [TypeFilter<ProjectStatusFilter>(Arguments = ["id", ProjectStatus.InCommittee])]
        [Permission(PAPPermissions.Votes.CastOwn, PAPPermissions.Votes.CastRepresented)]
        public async Task<ActionResult> Vote(
            int id,
            CreateVoteViewModel model,
            [FromServices] IEmailService emailService,
            string returnUrl = "")
        {
            var project = await _projectManager.GetAsync(id);
            var actor = await _personManager.GetByEmailAsync(User.Identity!.Name!);
            if (project is null || actor is null)
                return Forbid();

            // the vote is always stored for a current committee member of this project:
            // own vote by the member itself, or a represented vote by an assigned coordinator of the project
            var person = project.CommitteeMembers.FirstOrDefault(m => m.ID == model.CommitteePersonId);
            var allowed = person is not null && (person.ID == actor.ID
                ? await _authService.AuthorizePermissionInTenantAsync(User, project.Tenant, PAPPermissions.Votes.CastOwn)
                : ProjectParticipation.IsCoordinator(project, User)
                    && await _authService.AuthorizePermissionInTenantAsync(User, project.Tenant, PAPPermissions.Votes.CastRepresented));
            if (!allowed)
                return Forbid();

            var actualVote = CommitteeMapper.FromCreateVote(model);

            // option chosen?
            if (actualVote.Status == VoteStatus.Open)
            {
                this.AddNotification(_localizer["MessageNoVoteSelected"], NotificationType.Alert);
                return RedirectToAction("Details", new { id = model.ID });
            }

            var vote = await _projectManager.GetLastVoteByPersonAsync(project.ID, person!.ID);
            if (vote != null && vote.Status == actualVote.Status && vote.Comment == actualVote.Comment)
            {
                this.AddNotification(_localizer["MessageNoChangeOfVote"], NotificationType.Warning);
                return RedirectToAction("Details", new { id = model.ID });
            }

            await _projectManager.AddVoteAsync(project.ID, person.ID, actualVote.Comment!, actualVote.Status);

            // send emails
            if (project.CommitteeApproved.HasValue && project.CommitteeApproved.Value)
            {
                await emailService.AllCommitteeVotedAsync(project.Name, project.PublicID, project.PrimaryCoordinator!.Email);
                await emailService.AllCommitteeVotedAsync(project.Name, project.PublicID, project.SecondaryCoordinator!.Email);
            }
            else
            {
                await emailService.CommitteeVotedAsync(project.Name, project.PublicID, person.FullName, project.PrimaryCoordinator!.Email);
                await emailService.CommitteeVotedAsync(project.Name, project.PublicID, person.FullName, project.SecondaryCoordinator!.Email);
            }

            if (string.IsNullOrEmpty(TempData["returnUrl"] as string))
            {
                TempData["returnUrl"] = returnUrl;
            }
            this.AddNotification(_localizer["MessageVoted"], NotificationType.Success);

            return RedirectToAction("Details", new { id });
        }

        // GET: /Committee/Details/publicId
        [HttpGet("Committee/Details/{publicId}")]
        [Permission(PAPPermissions.Votes.ViewOwn, PAPPermissions.Votes.ViewResults)]
        public async Task<IActionResult> Details(string publicId)
        {
            var project = await _projectManager.GetProjectByPublicIdAsync(publicId);
            if (project is null)
            {
                this.AddNotification(_localizer["MessageProjectNotFound"], NotificationType.Warning);
                return LocalRedirect("~/Committee");
            }

            return RedirectToAction(nameof(Details), new { id = project?.ID });
        }

        // GET: /Committee/Details/20
        [HttpGet("Committee/Details/{id:int}")]
        [TypeFilter<ProjectFoundFilter>(Arguments = [nameof(id)])]
        [TypeFilter<CommitteeExistsFilterAttribute>(Arguments = [nameof(id)])]
        // participants of the project or the coordinators' read scope; other committee members of the tenant no longer
        [TypeFilter<AssignedPermissionOwnedFilter>(Arguments = [nameof(id), new[] { PAPPermissions.Projects.ListTenant }])]
        [Permission(PAPPermissions.Votes.ViewOwn, PAPPermissions.Votes.ViewResults)]
        public async Task<ActionResult> Details(
            int id,
            [FromServices] UserManager userManager,
            [FromServices] PermissionManager permissionManager,
            string returnUrl = "")
        {
            if (string.IsNullOrEmpty(TempData["returnUrl"] as string))
            {
                TempData["returnUrl"] = returnUrl;
            }

            var project = await _projectManager.GetAsync(id);
            var user = await userManager.FindByEmailAsync(User.Identity!.Name!);
            var person = await _personManager.GetByUserIdAsync(user!.Id);

            var model = CommitteeMapper.ToCommitteeDetails(project!);
            model.Actions = await _projectActionEvaluator.EvaluateAsync(id, User);
            var votes = await _projectManager.GetVotesForPersonAsync(project!.ID, person!.ID);
            var userVote = CommitteeMapper.ToCreateVote(votes.OrderBy(d => d.DateCreated).LastOrDefault()); // vote of a user
            var options = EnumText.Options<VoteStatus>();
            options.Remove(nameof(VoteStatus.Open));

            if (userVote != null) userVote.VoteOptions = options;
            model.UserVote = project.Status != ProjectStatus.InCommittee ? null : userVote; // to prevent users edit a wrong status
            var currentCommittee = await GetCurrentCommitteeAsync(project.Tenant, permissionManager);
            model.CanComment = project.Status == ProjectStatus.InCommittee && await CanCommentAsync(project, currentCommittee);
            if (model.CanComment)
                model.Mentionable = (await GetMentionableAsync(project, currentCommittee, permissionManager))
                    .Where(p => p.ID != person.ID)
                    .Select(p => new MentionViewModel(p.ID, $"{p.FirstName} {p.LastName}"))
                    .ToList();

            // substitutes: members of this committee who are still active and eligible in the tenant
            ViewData["SubstituteCandidateIds"] = await GetEligibleCommitteeMemberIdsAsync(project, permissionManager);

            return View(model);
        }

        // Get: /SecondaryVoteForm
        [TypeFilter<ProjectStatusFilter>(Arguments = ["id", ProjectStatus.InCommittee])]
        [Permission(PAPPermissions.Votes.CastRepresented)]
        public async Task<IActionResult> SecondaryVoteForm(
            int id,
            int personId)
        {
            var project = await _projectManager.GetAsync(id);
            if (project is null)
                return NotFound();

            // represented vote: assigned coordinator of the project for a current committee member
            if (!ProjectParticipation.IsCoordinator(project, User)
                || !project.CommitteeMembers.Any(m => m.ID == personId)
                || !await _authService.AuthorizePermissionInTenantAsync(User, project.Tenant, PAPPermissions.Votes.CastRepresented))
                return Forbid();

            var votes = await _projectManager.GetVotesForPersonAsync(project.ID, personId);
            var userVote = CommitteeMapper.ToCreateVote(votes.OrderBy(d => d.DateCreated).LastOrDefault()); // last vote of a user
            var options = EnumText.Options<VoteStatus>();
            options.Remove(nameof(VoteStatus.Open));

            if (userVote != null)
            {
                userVote.VoteOptions = options;
                ViewData["isEdit"] = userVote.Status != VoteStatus.Open.ToString();
            }

            return PartialView("View/_VotingResults", new DetailsCommitteeViewModel() { UserVote = userVote });
        }

        [HttpPost]
        [Permission(PAPPermissions.Committee.ManageLists)]
        public async Task<IActionResult> CreateCommitteeList([FromBody] CreateCommitteeListModel model, [FromServices] PermissionManager permissionManager)
        {
            if (!ModelState.IsValid)
                return BadRequest("Liste oder Mitglieder fehlen");

            // lists belong to a tenant; every coordinator of the tenant may use them
            if (!await _authService.AuthorizePermissionInTenantAsync(User, model.TenantId, PAPPermissions.Committee.ManageLists))
                return Forbid();

            if (!await AreEligibleCommitteeMembersAsync(model.MemberIds, model.TenantId, permissionManager))
                return BadRequest();

            var list = await _personManager.CreateGremiumListAsync(model.ListName, model.MemberIds, model.TenantId);

            return Ok(new
            {
                success = true,
                listId = list.Id,
                listName = list.Name,
                members = list.Members.Select(m => new { id = m.ID, fullName = m.FullName }).ToList()
            });
        }

        [HttpPost]
        [Permission(PAPPermissions.Committee.ManageLists)]
        public async Task<IActionResult> EditCommitteeList([FromBody] EditCommitteeListViewModel model, [FromServices] PermissionManager permissionManager)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false });

            var group = await _personManager.GetGremiumListAsync(model.ListId);
            if (group == null) return Json(new { success = false });

            if (!await _authService.AuthorizePermissionInTenantAsync(User, group.TenantId, PAPPermissions.Committee.ManageLists))
                return Forbid();

            if (!await AreEligibleCommitteeMembersAsync(model.MemberIds, group.TenantId, permissionManager))
                return BadRequest();

            var entity = await _personManager.UpdateGremiumListAsync(group.Id, model.ListName, model.MemberIds);

            var resultMembers = entity?.Members.Select(m => new { id = m.ID.ToString(), text = m.FullName }).ToList();

            return Json(new { success = true, members = resultMembers, listName = entity?.Name });
        }

        [HttpPost]
        [Permission(PAPPermissions.Committee.ManageLists)]
        public async Task<IActionResult> DeleteCommitteeList(int id)
        {
            var group = await _personManager.GetGremiumListAsync(id);
            if (group == null) return Json(new { success = false });

            if (!await _authService.AuthorizePermissionInTenantAsync(User, group.TenantId, PAPPermissions.Committee.ManageLists))
                return Forbid();

            var result = await _personManager.DeleteGremiumListAsync(id);

            return Json(new { success = result });
        }

        // GET: /Committee/Assign
        [TypeFilter<ProjectFoundFilter>(Arguments = ["id"])]
        [TypeFilter<AssignedCoordinatorFilter>(Arguments = ["id"])]
        [Permission(PAPPermissions.Committee.AssignMembers)]
        public async Task<ActionResult> Assign(
            int id,
            [FromServices] PermissionManager permissionManager)
        {
            var project = await _projectManager.GetAsync(id);
            var model = CommitteeMapper.ToOpenCommittee(project!);
            await FillAssignFormAsync(model, project!.Tenant, permissionManager);

            return View(model);
        }

        // POST: /Committee/Assign
        [HttpPost]
        [TypeFilter<ProjectFoundFilter>(Arguments = ["id"])]
        [TypeFilter<AssignedCoordinatorFilter>(Arguments = ["id"])]
        [Permission(PAPPermissions.Committee.AssignMembers)]
        public async Task<ActionResult> Assign(
            int id,
            OpenCommitteeViewModel model,
            [FromServices] PermissionManager permissionManager,
            [FromServices] TenantManager tenantManager)
        {
            var project = await _projectManager.GetAsync(id);

            if (!ModelState.IsValid)
            {
                return await AssignFormAgainAsync(model, project!, permissionManager);
            }

            var tenant = await tenantManager.GetByIdAsync(project!.Tenant);
            if (tenant is null) { return BadRequest($"Tenant {project.Tenant} not found."); }
            var uniqueMembers = new HashSet<int>(model.CommitteeMembers);

            // members must be eligible committee members of the project tenant; the form keeps the input and names them
            var ineligible = await GetIneligibleCommitteeMembersAsync(uniqueMembers, project.Tenant, permissionManager);
            if (ineligible.Count > 0)
            {
                Logger.LogWarning("Committee assignment for project {ProjectId} rejected: persons {PersonIds} are not eligible committee members in tenant {TenantId}.",
                    id, string.Join(", ", ineligible.Select(p => p.Id)), project.Tenant);
                this.AddNotification($"{_localizer["AssignFailedUserPermission"]} {string.Join(", ", ineligible.Select(p => p.Name))}", NotificationType.Alert);

                return await AssignFormAgainAsync(model, project, permissionManager);
            }

            var persons = uniqueMembers.Select(s => _personManager.GetByPersonIdAsync(s).Result).ToList();
            var check = persons.All(p => tenantManager.HasTenantAsync(p!.PrincipalId, tenant.Name).Result);
            if (!check)
            {
                Logger.LogWarning("Committee assignment for project {ProjectId} rejected: a member has no role in tenant {TenantId}.", id, project.Tenant);
                this.AddNotification(_localizer["AssignFailedUserTenant"], NotificationType.Alert);

                return await AssignFormAgainAsync(model, project, permissionManager);
            }

            var dateOfLastGremium = project.Timeline.Where(t => t.Status == ProjectStatus.InCommittee)
                .OrderBy(t => t.CreationDate)
                .LastOrDefault();

            // new entries have to be created after that date if one

            // difference between existing and missing vote round
            if (!project.LastVotes.Any())
            {
                await _projectManager.AddInitialVoteRangeAsync(id, [.. persons.Select(p => p!.ID)]);
            }
            else
            {
                // the base has to be the date of last gremium if one
                var previousPersonIds = project.OpenVotes
                    .Where(v => v.DateCreated > (dateOfLastGremium?.CreationDate ?? DateTimeOffset.MinValue))
                    .Select(v => v.Person.ID)
                    .ToHashSet();

                var selectedPersonIds = persons
                    .Where(p => p != null)
                    .Select(p => p!.ID)
                    .ToHashSet();

                // we can have removed users here
                var removedIds = previousPersonIds.Except(selectedPersonIds);
                foreach (var memberId in removedIds)
                {
                    await _projectManager.RemoveInitialVoteAsync(id, memberId);
                }

                // we can have new users here
                var newIds = selectedPersonIds.Except(previousPersonIds);
                await _projectManager.AddInitialVoteRangeAsync(id, [.. newIds]);
            }

            if (model.VoteDeadline.HasValue) await _projectManager.SetVoteDeadlineAsync(id, model.VoteDeadline.Value);

            // the internal comment is written only with its own permission (K-4)
            if (await _authService.AuthorizePermissionInTenantAsync(User, project.Tenant, PAPPermissions.ProjectInternal.Comment))
                await _projectManager.SetInternalCommentAsync(id, model.Comment);
            this.AddNotification(_localizer["GremiumAssigned"], NotificationType.Success);

            return RedirectToAction("Details", "Project", new { id = model.ID });
        }

        //
        // POST: /Committee/Comment
        [HttpPost]
        [TypeFilter<ProjectStatusFilter>(Arguments = ["id", ProjectStatus.InCommittee])]
        [Permission(PAPPermissions.Committee.Comment)]
        public async Task<IActionResult> Comment(
            int id,
            CreateCommitteeCommentViewModel model,
            [FromServices] UserManager userManager,
            [FromServices] IEmailService emailService,
            [FromServices] PermissionManager permissionManager)
        {
            if (!ModelState.IsValid)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return PartialView("View/_CommitteeCommentForm", model);
            }

            var ids = string.IsNullOrEmpty(model.MentionedUserIds)
                ? []
                : JsonSerializer.Deserialize<List<int>>(model.MentionedUserIds);

            var project = await _projectManager.GetAsync(id);
            if (project is null)
                return NotFound();

            var currentCommittee = await GetCurrentCommitteeAsync(project.Tenant, permissionManager);
            if (!await CanCommentAsync(project, currentCommittee))
                return Forbid();

            var user = await userManager.FindByEmailAsync(User.Identity!.Name!);
            var person = user is null ? null : await _personManager.GetByUserIdAsync(user.Id);
            if (person is null)
                return Forbid();

            // a coordinator may also be a committee member of the project
            var participants = project.CommitteeMembers.Concat([project.PrimaryCoordinator, project.SecondaryCoordinator])
                .Where(p => p is not null)
                .DistinctBy(p => p!.ID)
                .ToDictionary(p => p!.ID, p => p!);
            if (ids!.Any(mentioned => !participants.ContainsKey(mentioned)))
                return BadRequest();

            // mails only to current participants; former committee members of the project are skipped
            var mentionable = (await GetMentionableAsync(project, currentCommittee, permissionManager)).Select(p => p.ID).ToHashSet();
            foreach (var mentioned in ids!.Distinct().Where(mentionable.Contains))
                await emailService.MentionedCommitteeAsync(project.Name, project.PublicID, person.FullName, participants[mentioned].Email);

            await _projectManager.AddCommitteeCommentAsync(id, person!.ID, model.Text);

            var m = new CommitteeCommentViewModel()
            {
                AuthorFullName = person.FullName,
                DateCreated = DateTimeOffset.UtcNow,
                Text = model.Text,
            };

            return PartialView("View/_CommitteeComment", m);
        }

        // GET: /Committee/Reminder
        [TypeFilter<ProjectFoundFilter>(Arguments = ["id"])]
        [Permission(PAPPermissions.Committee.SendReminder)]
        public async Task<ActionResult> Reminder(int id)
        {
            if (!await _projectActionEvaluator.CanSendReminderAsync(id, User))
            {
                return Forbid();
            }

            var project = await _projectManager.GetAsync(id);
            var model = CommitteeMapper.ToReminderCommittee(project!);

            return View(model);
        }

        //
        // POST: /Committee/Reminder
        [HttpPost]
        [TypeFilter<ProjectFoundFilter>(Arguments = ["id"])]
        [Permission(PAPPermissions.Committee.SendReminder)]
        public async Task<ActionResult> Reminder(int id, ReminderCommitteeViewModel model, [FromServices] IEmailService emailService)
        {
            if (!await _projectActionEvaluator.CanSendReminderAsync(id, User))
            {
                return Forbid();
            }

            var project = await _projectManager.GetAsync(id);

            foreach (var voterId in model.LastVotes.Where(v => v.Selected).Select(vote => vote.VoterId))
            {
                // reminders only for current committee members of this project
                var user = project!.CommitteeMembers.FirstOrDefault(p => p.ID == voterId);
                if (user is null)
                    continue;

                await _projectManager.AddLastReminderAsync(project.ID, voterId);

                // send emails
                await emailService.RemindCommitteeAsync(project.Name, project.PublicID, user.Email);
            }

            this.AddNotification(_localizer["MessageReminderSent"], NotificationType.Info);

            return RedirectToAction("Details", new { model.ID });
        }

        [HttpPost]
        [Permission(PAPPermissions.Committee.ManageSubstitutes)]
        public async Task<IActionResult> CreateSubstituteLabel(int personId, int substituteId, int projectId,
            [FromServices] PermissionManager permissionManager)
        {
            var project = await _projectManager.GetAsync(projectId);
            var person = await _personManager.GetByPersonIdAsync(personId);
            var substitute = await _personManager.GetByPersonIdAsync(substituteId);

            if (person is null || project is null || substitute is null)
            {
                return NotFound(_localizer["PersonOrProjectNotFound"]);
            }

            // labels are tags of the committee members of this project and are maintained by its assigned coordinators
            if (!await IsLabelManagerAsync(project) || !project.CommitteeMembers.Any(m => m.ID == substituteId))
                return Forbid();

            // deactivated members or members who lost the committee permissions cannot substitute
            if (substituteId == personId
                || !(await GetEligibleCommitteeMemberIdsAsync(project, permissionManager)).Contains(substituteId))
                return BadRequest(_localizer["ErrorCreatingPersonLabel"]);

            var labelText = $"{_localizer["Substitutes"]} {person.FullName}";

            var success = await _personManager.AddPersonLabelAsync(substituteId, labelText, LabelType.VoteSubstituteLabel, projectId);

            if (!success)
            {
                return BadRequest(_localizer["ErrorCreatingPersonLabel"]);
            }

            return Json(new
            {
                memberId = personId,
                substituteId,
                substituteName = substitute.FullName,
                labelText
            });
        }

        [HttpPost]
        [Permission(PAPPermissions.Committee.ManageSubstitutes)]
        public async Task<IActionResult> DeleteSubstituteLabel(int personId, int projectId, string labelText)
        {
            var project = await _projectManager.GetAsync(projectId);
            var person = await _personManager.GetByPersonIdAsync(personId);

            if (person is null || project is null || string.IsNullOrEmpty(labelText))
            {
                return NotFound(_localizer["PersonOrProjectNotFound"]);
            }

            if (!await IsLabelManagerAsync(project))
                return Forbid();

            var success = await _personManager.DeletePersonLabelAsync(personId, labelText, LabelType.VoteSubstituteLabel, projectId);

            if (!success)
            {
                return BadRequest(_localizer["ErrorDeletingPersonLabel"]);
            }

            return Json(true);
        }

        private async Task<bool> IsLabelManagerAsync(Project project) =>
            ProjectParticipation.IsCoordinator(project, User)
            && await _authService.AuthorizePermissionInTenantAsync(User, project.Tenant, PAPPermissions.Committee.ManageSubstitutes);

        /// <summary>Users who are committee members (<see cref="EligibilityProfiles.CommitteeMember"/>) in the tenant now.</summary>
        private static async Task<HashSet<string>> GetCurrentCommitteeAsync(string tenantId, PermissionManager permissionManager) =>
            (await permissionManager.GetUsersWithAllPermissionsAsync(EligibilityProfiles.CommitteeMember, tenantId))
                .Select(u => u.Id).ToHashSet();

        /// <summary>
        /// Current participants of the discussion who can be mentioned: the assigned coordinators who are still coordinators
        /// in the tenant and the committee members of the project who are still committee members there.
        /// </summary>
        private static async Task<List<Person>> GetMentionableAsync(Project project, HashSet<string> currentCommittee, PermissionManager permissionManager)
        {
            var currentCoordinators = (await permissionManager.GetUsersWithAllPermissionsAsync(EligibilityProfiles.Coordinator, project.Tenant))
                .Select(u => u.Id).ToHashSet();
            return project.Coordinators.Where(c => c is not null && currentCoordinators.Contains(c.PrincipalId ?? string.Empty))
                .Concat(project.CommitteeMembers.Where(m => m is not null && currentCommittee.Contains(m.PrincipalId ?? string.Empty)))
                .DistinctBy(p => p.ID)
                .ToList();
        }

        // only the current coordinators and committee members of the project take part in the discussion: a committee
        // member of the project must still be a committee member in the tenant, whatever other role he holds now
        private async Task<bool> CanCommentAsync(Project project, HashSet<string> currentCommittee) =>
            (ProjectParticipation.IsCoordinator(project, User)
                || (ProjectParticipation.IsCommitteeMember(project, User)
                    && currentCommittee.Contains(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty)))
            && await _authService.AuthorizePermissionInTenantAsync(User, project.Tenant, PAPPermissions.Committee.Comment);

        /// <summary>Committee members must be eligible (<see cref="EligibilityProfiles.CommitteeMember"/>) in the tenant of the list or project.</summary>
        /// <summary>The committee members of the project who are active and still eligible committee members in its tenant.</summary>
        private async Task<HashSet<int>> GetEligibleCommitteeMemberIdsAsync(Project project, PermissionManager permissionManager)
        {
            var eligible = (await permissionManager.GetUsersWithAllPermissionsAsync(EligibilityProfiles.CommitteeMember, project.Tenant))
                .Select(u => u.Id).ToHashSet();
            return project.CommitteeMembers
                .Where(m => !string.IsNullOrEmpty(m.PrincipalId) && eligible.Contains(m.PrincipalId))
                .Select(m => m.ID)
                .ToHashSet();
        }

        private async Task<bool> AreEligibleCommitteeMembersAsync(IEnumerable<int>? personIds, string tenantId, PermissionManager permissionManager) =>
            (await GetIneligibleCommitteeMembersAsync(personIds, tenantId, permissionManager)).Count == 0;

        /// <summary>The given persons who are not eligible committee members in the tenant (unknown persons included).</summary>
        private async Task<List<(int Id, string Name)>> GetIneligibleCommitteeMembersAsync(IEnumerable<int>? personIds, string tenantId, PermissionManager permissionManager)
        {
            var ids = (personIds ?? []).Distinct().ToList();
            if (ids.Count == 0)
                return [];

            var eligible = (await permissionManager.GetUsersWithAllPermissionsAsync(EligibilityProfiles.CommitteeMember, tenantId))
                .Select(u => u.Id).ToHashSet();
            var ineligible = new List<(int Id, string Name)>();
            foreach (var personId in ids)
            {
                var member = await _personManager.GetByPersonIdAsync(personId);
                if (string.IsNullOrEmpty(member?.PrincipalId) || !eligible.Contains(member.PrincipalId))
                    ineligible.Add((personId, member?.FullName ?? $"#{personId}"));
            }

            return ineligible;
        }

        /// <summary>
        /// Candidates and saved lists of the assignment form. Candidates are the eligible committee members of the tenant
        /// (approved, not locked); members of saved lists are checked against them, because a list keeps members who
        /// lost their eligibility after it was saved.
        /// </summary>
        private async Task FillAssignFormAsync(OpenCommitteeViewModel model, string tenantId, PermissionManager permissionManager)
        {
            var committee = await permissionManager.GetUsersWithAllPermissionsAsync(EligibilityProfiles.CommitteeMember, tenantId);
            var persons = await _personManager.GetByUserIdsAsync([.. committee.Select(c => c.Id)]);

            model.Members = persons.Select(CommitteeMapper.ToCommitteeMember).OrderByDescending(x => x.CommitteeCount).ToList();
            model.EligibleMemberIds = model.Members.Select(m => m.ID).ToHashSet();
            model.GremiumList = await _personManager.GetAllGremiumListAsync(tenantId);
        }

        /// <summary>The form again after a rejected assignment, with the selection, deadline and comment of the user.</summary>
        private async Task<ActionResult> AssignFormAgainAsync(OpenCommitteeViewModel posted, Project project, PermissionManager permissionManager)
        {
            var model = CommitteeMapper.ToOpenCommittee(project);
            model.CommitteeMembers = posted.CommitteeMembers;
            model.VoteDeadline = posted.VoteDeadline;
            model.Comment = posted.Comment;
            await FillAssignFormAsync(model, project.Tenant, permissionManager);

            return View(nameof(Assign), model);
        }
    }
}
