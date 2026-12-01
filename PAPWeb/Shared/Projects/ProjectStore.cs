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
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.Committee;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Shared.Common;
using UserModels = PAP.Domain.Models.PAP.User;

namespace PAP.Web.Shared.Projects
{
    public class ProjectStore(PAPContext context) : StoreBase<PAPContext>(context)
    {
        private DbSet<UserModels.Person> Persons => Context.Set<UserModels.Person>();
        private DbSet<Project> Projects => Context.Set<Project>();
        private DbSet<PAPFile> Files => Context.Set<PAPFile>();
        private DbSet<Centrum> Centrums => Context.Set<Centrum>();

        public async Task<Project?> Get(
            int projectId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await GetInternalAsync(projectId, cancellationToken);
        }

        public IQueryable<Project> Get(IList<ProjectStatus>? excludeStatuses = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var query =
                from project in Projects
                select project;

            if (excludeStatuses != null)
            {
                query = from project in query
                        where !excludeStatuses.Contains(project.Status)
                        select project;
            }

            return query;
        }

        public async Task<Project?> GetAsync(
            int projectId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await GetInternalAsync(projectId, cancellationToken);
        }

        public async Task<int> DeleteProjectByIdAsync(
            int projectId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var p = await GetInternalAsync(projectId, cancellationToken);
            if (p != null)
            {
                p.MaterialRequests.Clear();
                p.DataRequests.Clear();
                p.Timeline.Clear();
                p.Files.Clear();

                Projects.Remove(p);
            }

            return await SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// The projects with the related data of the project overview (requester, coordinators, centre, timeline), in
        /// one query; in the order of the given ids. Other navigations are not loaded and must not be used.
        /// </summary>
        public async Task<List<Project>> GetForListAsync(IReadOnlyList<int> projectIds, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (projectIds.Count == 0)
                return [];

            var projects = await Projects
                .Where(p => projectIds.Contains(p.ID))
                .Include(p => p.Requester)
                .Include(p => p.PrimaryCoordinator)
                .Include(p => p.SecondaryCoordinator)
                .Include(p => p.Centrum)
                .Include(p => p.Timeline)
                .ToDictionaryAsync(p => p.ID, cancellationToken);
            return [.. projectIds.Where(projects.ContainsKey).Select(id => projects[id])];
        }

        private async Task<Project?> GetInternalAsync(
            int projectId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await Projects.FindAsync([projectId], cancellationToken: cancellationToken);
        }

        public IQueryable<Project> GetCoordinated(
            ApplicationUser user,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(user);

            return Projects.Where(project =>
                (project.PrimaryCoordinator != null && project.PrimaryCoordinator.PrincipalId == user.Id) ||
                (project.SecondaryCoordinator != null && project.SecondaryCoordinator.PrincipalId == user.Id));
        }

        public async Task<List<Centrum>> GetCentrumsAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await Centrums.ToListAsync(cancellationToken);
        }

        public IQueryable<Project> GetNotCoordinated(CancellationToken cancellationToken = default, params ProjectStatus[] excluded)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var query =
                from project in Projects
                where (project.PrimaryCoordinator == null) && (project.SecondaryCoordinator == null)
                select project;

            return query.Where(q => !excluded.Any(e => q.Status == e));
        }

        public IQueryable<Project> GetVoted(
            ApplicationUser user,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            ArgumentNullException.ThrowIfNull(user);

            var query =
                from person in Persons
                where person.PrincipalId.Equals(user.Id)
                from project in Projects
                where project.Votes.Any(v => v.PersonID.Equals(person.ID))
                && project.Timeline.Any(t => t.Status.Equals(ProjectStatus.InCommittee))
                select project;

            return query;
        }

        public IQueryable<Project> GetVotedForStatus(
            ApplicationUser user,
            ProjectStatus status,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var query =
                from person in Persons
                where person.PrincipalId.Equals(user.Id)
                from project in Projects
                where project.Votes.Any(v => v.PersonID.Equals(person.ID))
                select project;

            query = from project in query
                    where project.Status == status
                    select project;

            return query;
        }

        public IQueryable<Project> GetOwn(
            ApplicationUser user,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            ArgumentNullException.ThrowIfNull(user);

            var query =
                from person in Persons
                where person.PrincipalId.Equals(user.Id)
                from requester in person.Projects
                select requester;

            return query;
        }

        public async Task<IEnumerable<UserModels.Person>> GetCommitteeMembersAsync(Project project)
        {
            ArgumentNullException.ThrowIfNull(nameof(project));

            // Load votes including person
            await Context.Entry(project)
                .Collection(p => p.Votes)
                .Query()
                .Include(v => v.Person)
                .LoadAsync();

            // Load timeline
            await Context.Entry(project)
                .Collection(p => p.Timeline)
                .LoadAsync();
            return await Task.FromResult(project.CommitteeMembers);
        }


        /// <summary>Returns the file or null if it does not exist or belongs to a project outside the current tenants.</summary>
        public async Task<PAPFile?> GetFileAsync(int id, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await Files.FindAsync([id], cancellationToken: cancellationToken);
        }

        public async Task<bool> DeleteFileAsync(int id, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var file = await Files.FindAsync([id], cancellationToken: cancellationToken);
            ArgumentNullException.ThrowIfNull(file);

            var result = Files.Remove(file);
            await SaveChangesAsync(cancellationToken);

            return result.State == EntityState.Deleted;
        }

        public IQueryable<Project> GetAll(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var query =
               from project in Projects
               select project;

            return query;
        }

        public async Task<Project> Create(
            Project project,
            int personId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            ArgumentNullException.ThrowIfNull(project);
            var requester = await Persons.FindAsync([personId], cancellationToken: cancellationToken);
            return requester is null ? throw new ArgumentNullException(nameof(personId)) : await Create(project, requester, cancellationToken);
        }

        public async Task<Project> Create(
            Project project,
            UserModels.Person person,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(project);
            ArgumentNullException.ThrowIfNull(person);

            project.Requester = person;

            const ProjectStatus status = ProjectStatus.Draft;

            project.DateCreated = DateTime.UtcNow;
            project.Status = status;

            var result = await Projects.AddAsync(project, cancellationToken);
            await SaveChangesAsync(cancellationToken);

            await AddTimelineEntry(result.Entity, status, person, cancellationToken);

            return result.Entity;
        }

        public async Task<Project> EditAsync(int projectId, Project newProject, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(newProject);

            var project = await Projects.FindAsync([projectId], cancellationToken: cancellationToken) ?? throw new ArgumentNullException(nameof(projectId));

            project.Name = newProject.Name;
            project.PetName = newProject.PetName;
            project.Description = newProject.Description;
            project.EthicsCommitteeLater = newProject.EthicsCommitteeLater;

            project.StudyCode = newProject.StudyCode;
            project.CentrumId = newProject.CentrumId;
            project.CentrumOther = newProject.CentrumOther;
            project.Position = newProject.Position;

            project.ContributingInstitution = newProject.ContributingInstitution;
            project.Superior = newProject.Superior;
            project.SuperiorEmail = newProject.SuperiorEmail;
            project.RequesterIsPI = newProject.RequesterIsPI;
            project.ResearchPartner = newProject.ResearchPartner;
            project.ConsentDetails = newProject.ConsentDetails;

            project.LegalBasis.Clear();
            project.LegalBasis = newProject.LegalBasis;

            project.Financiation.Clear();
            project.Financiation = newProject.Financiation;

            project.Scope.Clear();
            project.Scope = newProject.Scope;

            project.ProjectKind.Clear();
            project.ProjectKind = newProject.ProjectKind;

            project.LegalBasisOther = newProject.LegalBasisOther;
            project.FinanciationOther = newProject.FinanciationOther;
            project.ScopeOther = newProject.ScopeOther;
            project.ProjectKindOther = newProject.ProjectKindOther;

            await SaveChangesAsync(cancellationToken);

            return project;
        }
        
        public async Task<bool> PetnameExistsAsync(string petname,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(petname)) return false;
            petname = petname.ToLower();

            return await Projects.AnyAsync(p => p.PetName!.ToLower() == petname, cancellationToken);
        }

        public async Task<bool> PetnameExistsAsync(string petname, int id,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(petname)) return false;
            petname = petname.ToLower();

            return await Projects.AnyAsync(p => p.PetName != null && p.PetName.ToLower() == petname && p.ID != id,
                cancellationToken: cancellationToken);
        }

        public async Task SetPetnameAsync(int projectId, string petname,
            CancellationToken cancellationToken = default)
        {
            var project = await GetInternalAsync(projectId, cancellationToken);
            ArgumentNullException.ThrowIfNull(project);

            project.PetName = petname.ToLower();
            await UpdateInternalAsync(project, cancellationToken);
        }

        public async Task SetPublicIdAsync(
            int projectId,
            string publicId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var project = await GetInternalAsync(projectId, cancellationToken);
            ArgumentNullException.ThrowIfNull(project);

            project.PublicID = publicId;
            await UpdateInternalAsync(project, cancellationToken);
        }

        public async Task<Project> UpdateAsync(
            Project project,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await UpdateInternalAsync(project, cancellationToken);
        }

        private async Task<Project> UpdateInternalAsync(
            Project project,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(project);

            var entry = Projects.Update(project);
            await SaveChangesAsync(cancellationToken);

            return entry.Entity;
        }

        public async Task AddTimeLineEntry(
            int projectId,
            ProjectStatus status,
            string username,
            string comment,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var person = await Persons.FirstOrDefaultAsync(p => p.Email.Equals(username), cancellationToken: cancellationToken);
            ArgumentNullException.ThrowIfNull(person);

            var project = await GetInternalAsync(projectId, cancellationToken);
            ArgumentNullException.ThrowIfNull(project);

            await AddTimelineEntry(project, status, person, comment, cancellationToken);
        }

        public async Task<int> SetStatus(int projectId, ProjectStatus status)
        {
            var project = await GetInternalAsync(projectId);
            ArgumentNullException.ThrowIfNull(project);
            project.Status = status;

            return await SaveChangesAsync();
        }

        public async Task<ProjectStatusChangeResult> ExecuteStatusChangeAsync(
            int projectId,
            Func<Project, ProjectTimeline?, Task<ProjectStatusChangeResult>> changeStatus,
            CancellationToken cancellationToken = default)
        {
            await using var transaction = await Context.Database.BeginTransactionAsync(cancellationToken);
            // Keep the lock until both the status and its timeline entry have been committed.
            if (Context.Database.IsNpgsql())
                await Context.Database.ExecuteSqlInterpolatedAsync(
                    $"SELECT 1 FROM \"PAP\".\"Projects\" WHERE \"ID\" = {projectId} FOR UPDATE", cancellationToken);

            var project = await GetInternalAsync(projectId, cancellationToken);
            if (project is null)
                return new(ProjectStatusChangeOutcome.NotFound);

            await Context.Entry(project).ReloadAsync(cancellationToken);
            var lastChange = await Context.ProjectTimeline.AsNoTracking().Include(x => x.Person)
                .Where(x => x.Project.ID == projectId)
                .OrderByDescending(x => x.CreationDate).ThenByDescending(x => x.ID)
                .FirstOrDefaultAsync(cancellationToken);

            var result = await changeStatus(project, lastChange);
            if (result.Outcome == ProjectStatusChangeOutcome.Changed)
                await transaction.CommitAsync(cancellationToken);

            return result;
        }

        /// <summary>
        /// Assigns primary and secondary coordinator together, only to a submitted project without coordinators
        /// (first come, first served). The project row is locked, so of two concurrent requests only one wins.
        /// </summary>
        public async Task<CoordinatorAssignmentResult> AssignCoordinatorsAsync(
            int projectId,
            int primaryPersonId,
            int secondaryPersonId,
            CancellationToken cancellationToken = default)
        {
            await using var transaction = await Context.Database.BeginTransactionAsync(cancellationToken);
            if (Context.Database.IsNpgsql())
                await Context.Database.ExecuteSqlInterpolatedAsync(
                    $"SELECT 1 FROM \"PAP\".\"Projects\" WHERE \"ID\" = {projectId} FOR UPDATE", cancellationToken);

            var project = await GetInternalAsync(projectId, cancellationToken);
            if (project is null)
                return CoordinatorAssignmentResult.NotFound;

            await Context.Entry(project).ReloadAsync(cancellationToken);
            await Context.Entry(project).Reference(p => p.PrimaryCoordinator).LoadAsync(cancellationToken);
            await Context.Entry(project).Reference(p => p.SecondaryCoordinator).LoadAsync(cancellationToken);

            if (project.Status != ProjectStatus.Review || project.PrimaryCoordinator is not null || project.SecondaryCoordinator is not null)
                return CoordinatorAssignmentResult.Conflict;

            var primary = await Persons.FindAsync([primaryPersonId], cancellationToken);
            var secondary = await Persons.FindAsync([secondaryPersonId], cancellationToken);
            if (primary is null || secondary is null)
                return CoordinatorAssignmentResult.NotFound;

            project.PrimaryCoordinator = primary;
            project.SecondaryCoordinator = secondary;
            await SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return CoordinatorAssignmentResult.Assigned;
        }

        public async Task<bool> AddCoordinatorAsync(
            int projectId,
            int personId,
            bool isPrimary,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var project = await GetInternalAsync(projectId, cancellationToken);
            ArgumentNullException.ThrowIfNull(project);

            var person = await Persons.FindAsync([personId], cancellationToken: cancellationToken);
            ArgumentNullException.ThrowIfNull(person);

            if (isPrimary) project.PrimaryCoordinator = person;
            else project.SecondaryCoordinator = person;

            project = await UpdateInternalAsync(project, cancellationToken);

            return project != null;
        }

        private async Task AddTimelineEntry(
            Project project,
            ProjectStatus status,
            UserModels.Person person,
            CancellationToken cancellationToken = default)
        {
            project.Timeline.Add(new ProjectTimeline
            {
                CreationDate = DateTime.UtcNow,
                Status = status,
                Person = person
            });
            await SaveChangesAsync(cancellationToken);
        }

        private async Task AddTimelineEntry(
            Project project,
            ProjectStatus status,
            UserModels.Person person,
            string comment,
            CancellationToken cancellationToken = default)
        {
            project.Timeline.Add(new ProjectTimeline
            {
                CreationDate = DateTime.UtcNow,
                Status = status,
                Comment = comment,
                Person = person
            });
            await SaveChangesAsync(cancellationToken);
        }

        public async Task<int> AddFile(
            Project project,
            int personId,
            FileType fileType,
            IFormFile formFile,
            CancellationToken cancellationToken = default)
        {
            var person = await Persons.FindAsync([personId], cancellationToken: cancellationToken);
            ArgumentNullException.ThrowIfNull(person);

            using var memoryStream = new MemoryStream();
            await formFile.CopyToAsync(memoryStream, cancellationToken);

            // Upload the file if less than 20 MB
            if (memoryStream.Length < 20L * 1024 * 1024)
            {
                var file = new PAPFile()
                {
                    Project = project,
                    UploaderPerson = person,
                    FileType = fileType,
                    Content = memoryStream.ToArray(),
                    ContentType = formFile.ContentType,
                    FileName = formFile.FileName,
                    UploadDate = DateTime.UtcNow
                };

                await Files.AddAsync(file, cancellationToken);
                await SaveChangesAsync(cancellationToken);

                return file.ID;
            }
            else
            {
                return 0;
            }
        }

        public async Task<int> AddInitialVoteAsync(int projectId, int personId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var project = await Projects.FindAsync([projectId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(projectId));
            var person = await Persons.FindAsync([personId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(personId));

            project.Votes.Add(
            new Vote
            {
                Person = person,
                Status = VoteStatus.Open,
                DateCreated = DateTime.UtcNow
            });

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task AddInitialVoteRangeAsync(int projectId, int[] personIds, CancellationToken cancellationToken = default)
        {
            foreach (var id in personIds)
            {
                await AddInitialVoteAsync(projectId, id, cancellationToken);
            }
        }

        public async Task<int> RemoveInitialVoteAsync(int projectId, int personId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var project = await Projects.FindAsync([projectId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(projectId));

            var vote = project.OpenVotes.FirstOrDefault(v => v.Person.ID == personId);
            if (vote != null)
            {
                project.Votes.Remove(vote);
            }

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<int> AddInternalCommentAsync(int projectId, string comment, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var project = await Projects.FindAsync([projectId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(projectId));

            project.InternalComment = string.IsNullOrEmpty(project.InternalComment) ? comment : project.InternalComment + $"; {comment}";

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<int> SetInternalCommentAsync(int projectId, string comment, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var project = await Projects.FindAsync([projectId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(projectId));

            project.InternalComment = comment;

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<int> AddVoteAsync(int projectId, int personId, string comment, VoteStatus status, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var project = await Projects.FindAsync([projectId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(projectId));
            var person = await Persons.FindAsync([personId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(personId));

            project.Votes.Add(
            new Vote
            {
                DateVoted = DateTime.UtcNow,
                Person = person,
                Status = status,
                DateCreated = DateTime.UtcNow,
                Comment = comment,
            });

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task SetOpenVoteDatesAsync(int projectId, DateTimeOffset date, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var project = await Projects.FindAsync([projectId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(projectId));

            var votes = project.LastVotes.Where(v => v.Status == VoteStatus.Open);
            foreach (var vote in votes)
            {
                vote.DateVoted = date;
            }

            await SaveChangesAsync(cancellationToken);
        }

        public async Task<int> AddCommitteeCommentAsync(int projectId, int personId, string comment, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var project = await Projects.FindAsync([projectId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(projectId));

            var person = await Persons.FindAsync([personId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(personId));

            project.CommitteeComments.Add(
                new CommitteeComment
                {
                    Author = person,
                    DateCreated = DateTime.UtcNow,
                    Text = comment
                }
            );

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<int> SetVoteDeadlineAsync(int projectId, DateTimeOffset voteDeadline, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var project = await Projects.FindAsync([projectId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(projectId));

            project.VoteDeadline = voteDeadline.UtcDateTime;

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<int> AddLastReminderAsync(int projectId, int personId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var project = await Projects.FindAsync([projectId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(projectId));

            var person = await Persons.FindAsync([personId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(personId));

            project.LastReminder.Add(
                new Reminder
                {
                    DateCreated = DateTime.UtcNow,
                    Person = person
                });

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<List<Vote>> GetVotesForPersonAsync(int projectId, int personId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var project = await Projects.FindAsync([projectId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(projectId));

            var person = await Persons.FindAsync([personId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(personId));

            return project.Votes.Where(x => x.Person.ID == person.ID).ToList();
        }

        public async Task<Vote?> GetLastVoteByPersonAsync(int projectId, int personId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var project = await Projects.FindAsync([projectId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(projectId));

            var person = await Persons.FindAsync([personId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(personId));

            return project.Votes.Where(x => x.Person == person).OrderBy(v => v.DateCreated).LastOrDefault();
        }

        public async Task<List<Project>> GetProjectsInCommitteeAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await Projects.Where(p => p.Status == ProjectStatus.InCommittee).ToListAsync(cancellationToken: cancellationToken);
        }

        public async Task<bool> UserIsCoordinatorForProject(
            string email,
            int projectId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var project = await Projects.FindAsync([projectId, cancellationToken], cancellationToken: cancellationToken) ??
                throw new ArgumentNullException(nameof(projectId));

            return await Task.FromResult(project.Coordinators.Any(m =>
                m.Email.Equals(email, StringComparison.OrdinalIgnoreCase)));
        }

        public async Task<List<Project>> GetProjectsInCommitteeForMemberAsync(int personId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var projects = await Projects.Where(p => p.Status == ProjectStatus.InCommittee).ToListAsync(cancellationToken: cancellationToken);

            return projects.Where(p => p.CommitteeMembers.Any(m => m.ID == personId)).ToList();
        }

        public async Task<List<Project>> GetProjectsInCommitteeForRequesterAsync(int personId, CancellationToken cancellationToken = default)
        {
            return await Projects.Where(p => p.Status == ProjectStatus.InCommittee && p.Requester.ID == personId).ToListAsync(cancellationToken: cancellationToken);
        }

        public async Task<List<Project>> GetRequestedProjectsForUserAsync(string principalId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = await Persons.Where(u => u.PrincipalId == principalId).FirstOrDefaultAsync(cancellationToken: cancellationToken);
            ArgumentNullException.ThrowIfNull(user, nameof(user));

            return [.. user.RequestedProjects];
        }

        public async Task<UserModels.Person?> GetPersonAsync(string principalId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            return await Persons.Where(u => u.PrincipalId == principalId).FirstOrDefaultAsync(cancellationToken: cancellationToken); ;
        }

        public async Task<List<Project>> GetProjectsInCommitteeForCoordinatorAsync(int personId, CancellationToken cancellationToken = default)
        {
            return await Projects.Where(p => p.Status == ProjectStatus.InCommittee && (p.PrimaryCoordinator!.ID == personId || p.SecondaryCoordinator!.ID == personId)).ToListAsync(cancellationToken: cancellationToken);
        }

        public async Task<List<Project>> GetProjectsWithVotesAsync(CancellationToken cancellationToken = default)
        {
            return await Projects.Where(x => x.Votes.Count != 0).ToListAsync(cancellationToken: cancellationToken);
        }

        public async Task<List<Project>> GetProjectsWithVotesForPersonAsync(int personId, CancellationToken cancellationToken = default)
        {
            return await Projects.Where(x => x.Votes.Count != 0)
                .Where(p => p.Coordinators.Any(c => c.ID == personId) || p.CommitteeMembers.Any(m => m.ID == personId))
                .ToListAsync(cancellationToken: cancellationToken);
        }

        public async Task<List<Project>> GetProjectsForCommitteeMemberAsync(int personId, CancellationToken cancellationToken = default)
        {
            var person = await Persons.FindAsync([personId], cancellationToken: cancellationToken);
            ArgumentNullException.ThrowIfNull(person);

            return person.Committees.Where(c => c.Status != ProjectStatus.Draft).ToList();
        }

        public async Task<Project?> GetProjectByPublicIdAsync(string publicId, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(publicId);

            return await Projects.FirstOrDefaultAsync(p => p.PublicID.Equals(publicId), cancellationToken: cancellationToken);
        }

        public async Task<List<Project>> GetProjectsForStatusAsync(ProjectStatus status, CancellationToken cancellationToken = default, params ProjectStatus[] excluded)
        {
            if (status == ProjectStatus.Unknown) return await Projects.Where(s => !excluded.Any(e => s.Status == e)).ToListAsync(cancellationToken: cancellationToken);
            else return await Projects.Where(p => p.Status == status).ToListAsync(cancellationToken: cancellationToken);
        }

        public async Task<List<Project>> GetProjectsForUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(userId)) return await Task.FromResult(new List<Project>());
            else return await Projects.Where(p => p.Requester.PrincipalId == userId).ToListAsync(cancellationToken: cancellationToken);
        }

        public async Task<List<Project>> GetOwnForStatusAsync(ApplicationUser user, ProjectStatus status, CancellationToken cancellationToken = default)
        {
            if (status == ProjectStatus.Unknown) return await GetOwn(user, cancellationToken).ToListAsync(cancellationToken: cancellationToken);
            else return await GetOwn(user, cancellationToken).Where(p => p.Status == status).ToListAsync(cancellationToken: cancellationToken);
        }

        public async Task<List<Project>> GetCoordinatedForStatusAsync(
            ApplicationUser user,
            ProjectStatus status,
            CancellationToken cancellationToken = default,
            params ProjectStatus[] excluded)
        {
            ArgumentNullException.ThrowIfNull(user);
            cancellationToken.ThrowIfCancellationRequested();

            excluded ??= [];

            var query = GetCoordinated(user, cancellationToken);

            if (status != ProjectStatus.Unknown)
            {
                query = query.Where(p => p.Status == status);
            }

            if (excluded.Length > 0)
            {
                query = query.Where(p => !excluded.Contains(p.Status));
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<List<Project>> GetCoordinatedServicePrincipalProjectsAsync(
            ApplicationUser user,
            ProjectStatus status,
            IReadOnlyCollection<ProjectStatus> excluded,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(user);

            var query = GetCoordinated(user, cancellationToken)
                .Where(p => p.Requester.PrincipalType == UserModels.PrincipalType.ServicePrincipal);

            if (status != ProjectStatus.Unknown)
            {
                query = query.Where(p => p.Status == status);
            }

            if (excluded.Count > 0)
            {
                query = query.Where(p => !excluded.Contains(p.Status));
            }

            return await query.ToListAsync(cancellationToken);
        }
    }
}
