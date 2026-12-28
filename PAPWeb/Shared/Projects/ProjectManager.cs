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

using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Security.Claims;
using PAP.Web.Models.ViewModels.Project;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.Committee;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Shared.Common;
using UserModels = PAP.Domain.Models.PAP.User;

namespace PAP.Web.Shared.Projects
{
    public class ProjectManager(ProjectStore projectStore) : ManagerBase<PAPContext, ProjectStore>(projectStore)
    {
        public async Task<int> DeleteProjectByIdAsync(int projectId)
        {
            return await Store.DeleteProjectByIdAsync(projectId);
        }

        public Project? Get(int projectId)
        {
            return Store.Get(projectId).Result;
        }

        public IQueryable<Project> Get(IList<ProjectStatus>? excludeStatuses = null)
        {
            return Store.Get(excludeStatuses);
        }

        public async Task<Project?> GetAsync(int projectId)
        {
            return await Store.GetAsync(projectId);
        }

        /// <summary>The projects with the data of the project overview, loaded together (see ProjectStore).</summary>
        public Task<List<Project>> GetForListAsync(IEnumerable<Project> projects) =>
            Store.GetForListAsync([.. projects.Select(p => p.ID)]);

        public IQueryable<Project> GetOwn(ApplicationUser user)
        {
            return Store.GetOwn(user);
        }

        public async Task<IEnumerable<UserModels.Person>> GetCommitteeMembersAsync(Project project)
        {
            return await Store.GetCommitteeMembersAsync(project);
        }   

        public IQueryable<Project> GetCoordinated(ApplicationUser user)
        {
            return Store.GetCoordinated(user);
        }

        public async Task<List<Centrum>> GetCentrumsAsync()
        {
            return await Store.GetCentrumsAsync();
        }

        public IQueryable<Project> GetNotCoordinated(string[]? tenantIds = null, params ProjectStatus[] excluded)
        {
            var projects = Store.GetNotCoordinated(excluded: excluded);

            if (tenantIds is { Length: > 0 })
                projects = projects.Where(p => tenantIds.Contains(p.Tenant));

            return projects;
        }

        public IQueryable<Project> GetVoted(ApplicationUser user)
        {
            return Store.GetVoted(user);
        }

        public IQueryable<Project> GetVotedForStatus(ApplicationUser user, ProjectStatus status)
        {
            return Store.GetVotedForStatus(user, status);
        }

        public async Task<PAPFile?> GetFileAsync(int id)
        {
            return await Store.GetFileAsync(id);
        }

        public async Task<bool> DeleteFileAsync(int id)
        {
            return await Store.DeleteFileAsync(id);
        }

        public IQueryable<Project> GetAll()
        {
            return Store.GetAll();
        }
        public IQueryable<Project> GetAllForTenantId(string tenantId)
        {
            return Store.GetAll().Where(p => p.Tenant.Equals(tenantId));
        }

        public IQueryable<Project> GetAllForTenantId(IEnumerable<string> tenantIds)
        {
            return Store.GetAll().Where(p => tenantIds.Contains(p.Tenant));
        }

        /// <summary>
        /// Projects of the tenants in the coordinators' list (F05): no drafts of human requesters. Drafts of service
        /// principals are always listed, because only coordinators correct them. Drafts of human requesters that were
        /// returned for correction are listed separately (<see cref="GetReturnedForCorrection"/>, P3), so the waiting
        /// for the requester does not fill the standard list.
        /// </summary>
        public IQueryable<Project> GetForCoordinatorList(ApplicationUser user, IEnumerable<string> tenantIds) =>
            GetAllForTenantId(tenantIds).Where(p => p.Status != ProjectStatus.Draft
                || p.Requester.PrincipalType == UserModels.PrincipalType.ServicePrincipal);

        /// <summary>
        /// Drafts of human requesters returned for correction that the coordinator is assigned to. A draft of a human
        /// requester gets coordinators only when it is submitted, so an assigned one is always a returned one.
        /// </summary>
        public IQueryable<Project> GetReturnedForCorrection(ApplicationUser user, IEnumerable<string> tenantIds) =>
            GetAllForTenantId(tenantIds).Where(ReturnedForCorrection)
                .Where(p => (p.PrimaryCoordinator != null && p.PrimaryCoordinator.PrincipalId == user.Id)
                    || (p.SecondaryCoordinator != null && p.SecondaryCoordinator.PrincipalId == user.Id));

        /// <summary>A draft of a human requester that has coordinators, i.e. was returned for correction (query form).</summary>
        public static readonly Expression<Func<Project, bool>> ReturnedForCorrection = p =>
            p.Status == ProjectStatus.Draft
            && p.Requester.PrincipalType != UserModels.PrincipalType.ServicePrincipal
            && (p.PrimaryCoordinator != null || p.SecondaryCoordinator != null);

        private static readonly Func<Project, bool> ReturnedForCorrectionCompiled = ReturnedForCorrection.Compile();

        /// <summary>Same rule as <see cref="ReturnedForCorrection"/> for projects already loaded.</summary>
        public static bool IsReturnedForCorrection(Project project) => ReturnedForCorrectionCompiled(project);

        public Task<Project> UpdateAsync(Project project)
        {
            var dbProject = Get(project.ID);

            dbProject!.Name = project.Name;
            dbProject.Description = project.Description;

            return Store.UpdateAsync(dbProject);
        }

        public async Task AddTimeLineEntry(int projectId, ProjectStatus status, string username, string comment)
        {
            await Store.AddTimeLineEntry(projectId, status, username, comment);
        }

        public async Task<int> SetStatus(int projectId, ProjectStatus status)
        {
            return await Store.SetStatus(projectId, status);
        }

        public async Task<ProjectStatusChangeResult> TryChangeStatusAsync(
            int projectId,
            SetProjectStatusViewModel expected,
            ClaimsPrincipal user,
            ProjectMachine machine,
            ProjectActionEvaluator evaluator,
            CancellationToken cancellationToken = default)
        {
            // Method parameters avoid circular constructor dependencies on this manager.
            var result = await Store.ExecuteStatusChangeAsync(projectId, async (project, lastChange) =>
            {
                if (ProjectStatusConflict.IsStale(expected, project.Status, lastChange?.ID ?? 0))
                    return new(ProjectStatusChangeOutcome.Conflict, project.Status, lastChange);

                if (!await evaluator.CanExecuteStatusTransitionAsync(projectId, user, expected.Trigger, cancellationToken))
                    return new(ProjectStatusChangeOutcome.NotAllowed, project.Status);

                if (!machine.InitializeMachine(projectId) || !machine.IstriggerAllowed(expected.Trigger))
                    return new(ProjectStatusChangeOutcome.NotAllowed, project.Status);

                cancellationToken.ThrowIfCancellationRequested();
                await machine.SetTriggerAsync(expected.Trigger, expected.Comment);
                await Store.AddTimeLineEntry(projectId, machine.GetStatus(), user.Identity!.Name!,
                    expected.Comment ?? string.Empty, cancellationToken);
                return new(ProjectStatusChangeOutcome.Changed, machine.GetStatus());
            }, cancellationToken);

            // The store has committed and released the project lock before external I/O.
            if (result.Outcome == ProjectStatusChangeOutcome.Changed)
                await machine.OnStatusChangeCommittedAsync(expected.Trigger);
            return result;
        }

        public Task<CoordinatorAssignmentResult> AssignCoordinatorsAsync(int projectId, int primaryPersonId, int secondaryPersonId) =>
            Store.AssignCoordinatorsAsync(projectId, primaryPersonId, secondaryPersonId);

        public async Task<bool> AddCoordinatorAsync(int projectId, int personId, bool isPrimary)
        {
            return await Store.AddCoordinatorAsync(projectId, personId, isPrimary);
        }

        public Task<Project> Create(Project project, int requesterId)
        {
            return Store.Create(project, requesterId);
        }

        public Task<Project> Create(Project project, UserModels.Person person)
        {
            return Store.Create(project, person);
        }

        public async Task<Project> EditAsync(int projectId, Project newproject)
        {
            return await Store.EditAsync(projectId, newproject);
        }

        /// <summary>
        /// Creates a tentative projectnumber as reference in draft status.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        public async Task<string> CreateDraftIdAsync(string userId, string tenantId, CancellationToken cancellationToken = default)
        {
            var projects = await Store.GetRequestedProjectsForUserAsync(userId, cancellationToken);
            var person = await Store.GetPersonAsync(userId, cancellationToken);

            ArgumentNullException.ThrowIfNull(person, nameof(person));

            var number = projects.Count(r => r.Tenant == tenantId);
            number += 1;
            var year = DateTime.UtcNow.Year.ToString();

            return await Task.FromResult($"{string.Join(string.Empty, new[] { tenantId.First(), tenantId.Last() }).ToUpper()}_{person.ID}{number:D4}_{year}");
        }

        /// <summary>
        /// Creates a unique project id in format TT_DDDDDDYYYY.
        /// </summary>
        /// <param name="tenantName"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task<string> CreatePublicIdAsync(string tenantName, string tenantId)
        {
            if (string.IsNullOrEmpty(tenantName)) throw new ArgumentNullException(nameof(tenantName));

            var year = DateTime.UtcNow.Year.ToString();
            var upper = tenantName.ToUpper();
            var prefix = $"{upper[..1]}{upper[^1]}";

            // get all from a tenant and not deletable
            var projects = await GetAllForTenantId(tenantId).Where(p => p.PublicID.StartsWith(prefix)).ToListAsync();

            // check existing numbers
            var numbers = projects
                .Select(p =>
                {
                    // id = "XX_000001_2025"
                    var middle = p.PublicID.Substring(prefix.Length + 1, p.PublicID.Length - prefix.Length - 1 - year.Length - 1);
                    return int.TryParse(middle, out var n) ? n : 0;
                })
                .ToList();

            var nextNumber = numbers.Count != 0 ? numbers.Max() + 1 : 1;
            var newId = $"{prefix}_{nextNumber:D6}_{year}";

            return await Task.FromResult(newId);
        }

        public async Task<bool> PetnameExistsAsync(string petname, CancellationToken cancellationToken = default)
        {
            return await Store.PetnameExistsAsync(petname, cancellationToken);
        }

        public async Task<bool> PetnameExistsAsync(string petname, int id, CancellationToken cancellationToken = default)
        {
            return await Store.PetnameExistsAsync(petname, id, cancellationToken);
        }

        public async Task<string?> GetAvailablePetNameAsync(string? rawPetName, int excludeProjectId = 0,
            CancellationToken cancellationToken = default)
        {
            var normalized = ProjectPetName.Normalize(rawPetName);
            if (normalized is null)
                return null;

            if (!await PetnameExistsAsync(normalized, excludeProjectId, cancellationToken))
                return normalized;

            for (var number = 2; number < int.MaxValue; number++)
            {
                var candidate = ProjectPetName.WithSuffix(normalized, number);
                if (!await PetnameExistsAsync(candidate, excludeProjectId, cancellationToken))
                    return candidate;
            }

            throw new InvalidOperationException("No unique project pet name could be generated.");
        }

        public async Task SetPetnameAsync(int projectId, string petname, CancellationToken cancellationToken = default)
        {
            await Store.SetPetnameAsync(projectId, petname, cancellationToken);
        }

        public async Task SetPublicIdAsync(int projectId, string publicId)
        {
            await Store.SetPublicIdAsync(projectId, publicId);
        }

        public async Task<int> AddFile(Project project, int personId, FileType fileType, IFormFile file)
        {
            return await Store.AddFile(project, personId, fileType, file);
        }

        public async Task<bool> AddProjectDescription(Project project, int personId, IFormFile file)
        {
            return await Store.AddFile(project, personId, FileType.ProjectDescription, file) != 0;
        }

        public async Task<bool> AddEthicsVote(Project project, int personId, IFormFile file)
        {
            return await Store.AddFile(project, personId, FileType.EthicsCommittee, file) != 0;
        }

        public async Task<int> AddProjectMessage(Project project, int personId, IFormFile file)
        {
            return await Store.AddFile(project, personId, FileType.ProjectAttachment, file);
        }

        public async Task<int> AddInitialVoteAsync(int projectId, int personId)
        {
            return await Store.AddInitialVoteAsync(projectId, personId);
        }

        public async Task AddInitialVoteRangeAsync(int projectId, int[] personIds)
        {
            await Store.AddInitialVoteRangeAsync(projectId, personIds);
        }

        public async Task<int> RemoveInitialVoteAsync(int projectId, int personId)
        {
            return await Store.RemoveInitialVoteAsync(projectId, personId);
        }

        public async Task<int> AddInternalCommentAsync(int projectId, string comment)
        {
            return await Store.AddInternalCommentAsync(projectId, comment);
        }

        public async Task<int> SetInternalCommentAsync(int projectId, string comment)
        {
            return await Store.SetInternalCommentAsync(projectId, comment);
        }

        public async Task<int> AddVoteAsync(int projectId, int personId, string comment, VoteStatus status)
        {
            return await Store.AddVoteAsync(projectId, personId, comment, status);
        }

        public async Task SetOpenVoteDatesAsync(int projectId, DateTimeOffset date)
        {
            await Store.SetOpenVoteDatesAsync(projectId, date);
        }

        public async Task<int> AddCommitteeCommentAsync(int projectId, int personId, string comment)
        {
            return await Store.AddCommitteeCommentAsync(projectId, personId, comment);
        }

        public async Task<int> SetVoteDeadlineAsync(int projectId, DateTimeOffset voteDeadline)
        {
            return await Store.SetVoteDeadlineAsync(projectId, voteDeadline);
        }

        public async Task<int> AddLastReminderAsync(int projectId, int personId)
        {
            return await Store.AddLastReminderAsync(projectId, personId);
        }

        public async Task<List<Vote>> GetVotesForPersonAsync(int projectId, int personId)
        {
            return await Store.GetVotesForPersonAsync(projectId, personId);
        }

        public async Task<Vote?> GetLastVoteByPersonAsync(int projectId, int personId)
        {
            return await Store.GetLastVoteByPersonAsync(projectId, personId);
        }

        public async Task<List<Project>> GetProjectsInCommitteeAsync(params string[] tenantIds)
        {
            var projects = await Store.GetProjectsInCommitteeAsync();

            if (tenantIds is { Length: > 0 })
                projects = [.. projects.Where(p => tenantIds.Contains(p.Tenant))];

            return projects;
        }

        public async Task<bool> UserIsCoordinatorForProject(string email, int projectId)
        {
            return await Store.UserIsCoordinatorForProject(email, projectId);
        }

        public async Task<List<Project>> GetProjectsInCommitteeForCoordinatorAsync(int personId, params string[] tenantIds)
        {
            var projects = await Store.GetProjectsInCommitteeForCoordinatorAsync(personId);

            if (tenantIds is { Length: > 0 })
                projects = [.. projects.Where(p => tenantIds.Contains(p.Tenant))];

            return projects;
        }

        public async Task<List<Project>> GetProjectsInCommitteeForMemberAsync(int personId, params string[] tenantIds)
        {
            var projects = await Store.GetProjectsInCommitteeForMemberAsync(personId);

            if (tenantIds is { Length: > 0 })
                projects = [.. projects.Where(p => tenantIds.Contains(p.Tenant))];

            return projects;
        }

        public async Task<List<Project>> GetProjectsWithVotesAsync()
        {
            return await Store.GetProjectsWithVotesAsync();
        }

        public async Task<List<Project>> GetProjectsWithVotesForPersonAsync(int personId)
        {
            return await Store.GetProjectsWithVotesForPersonAsync(personId);
        }

        public async Task<List<Project>> GetProjectsForCommitteeMemberAsync(int personId, params string[] tenantIds)
        {
            var projects = await Store.GetProjectsForCommitteeMemberAsync(personId);

            if (tenantIds is { Length: > 0 })
                projects = [.. projects.Where(p => tenantIds.Contains(p.Tenant))];

            return projects;
        }

        public async Task<Project?> GetProjectByPublicIdAsync(string publicId)
        {
            return await Store.GetProjectByPublicIdAsync(publicId);
        }

        public async Task<List<Project>> GetProjectsForStatusAsync(ProjectStatus status, string[]? tenantIds = null, params ProjectStatus[] excluded)
        {
            var projects = await Store.GetProjectsForStatusAsync(status, excluded: excluded);

            if (tenantIds is { Length: > 0 })
                projects = [.. projects.Where(p => tenantIds.Contains(p.Tenant))];

            return projects;
        }

        public async Task<List<Project>> GetProjectsForUserIdAsync(string userId, params string[] tenantIds)
        {
            var projects = await Store.GetProjectsForUserIdAsync(userId);

            if (tenantIds is { Length: > 0 })
                projects = [.. projects.Where(p => tenantIds.Contains(p.Tenant))];

            return projects;
        }

        public async Task<List<Project>> GetOwnForStatusAsync(
            ApplicationUser user,
            ProjectStatus status,
            string[]? tenantIds = null)
        {
            var projects = await Store.GetOwnForStatusAsync(user, status);

            if (tenantIds is { Length: > 0 })
                projects = [.. projects.Where(p => tenantIds.Contains(p.Tenant))];

            return projects;
        }

        public async Task<List<Project>> GetCoordinatedForStatusAsync(
            ApplicationUser user,
            ProjectStatus status = ProjectStatus.Unknown,
            string[]? tenantIds = null,
            params ProjectStatus[] excluded)
        {
            var projects = await Store.GetCoordinatedForStatusAsync(user, status, excluded: excluded);

            if (tenantIds is { Length: > 0 })
                projects = [.. projects.Where(p => tenantIds.Contains(p.Tenant))];

            return projects;
        }

        public async Task<List<Project>> GetCoordinatedServicePrincipalProjectsAsync(
            ApplicationUser user,
            ProjectStatus status = ProjectStatus.Unknown,
            string[]? tenantIds = null,
            params ProjectStatus[] excluded)
        {
            var projects = await Store.GetCoordinatedServicePrincipalProjectsAsync(user, status, excluded: excluded);

            if (tenantIds is { Length: > 0 })
                projects = [.. projects.Where(p => tenantIds.Contains(p.Tenant))];

            return projects;
        }
    }
}
