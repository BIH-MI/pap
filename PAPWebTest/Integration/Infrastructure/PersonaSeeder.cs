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

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.Committee;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Data;
using PAP.Web.Shared.Permission;
using PAP.Web.Shared.Role;
using PAP.Web.Shared.Tenant;

namespace PAP.Web.Test.Integration.Infrastructure
{
    public record PersonaUser(string UserId, int PersonId, string Email);

    /// <summary>
    /// Test actors from the migration analysis. Tenant A = Biobank, tenant B = DIZ.
    /// </summary>
    public class Personas
    {
        public string TenantA { get; init; } = default!;
        public string TenantB { get; init; } = default!;

        public PersonaUser Admin { get; init; } = default!;
        public PersonaUser TenantAdminA { get; init; } = default!;
        public PersonaUser Unapproved { get; init; } = default!;
        public PersonaUser Requester { get; init; } = default!;
        public PersonaUser CoordinatorA1 { get; init; } = default!;
        public PersonaUser CoordinatorA2 { get; init; } = default!;
        public PersonaUser CoordinatorB { get; init; } = default!;
        public PersonaUser CommitteeMemberA { get; init; } = default!;
        public PersonaUser UninvolvedA { get; init; } = default!;

        /// <summary>Requester in tenant A and coordinator in tenant B (permissions of B must not apply in A).</summary>
        public PersonaUser RequesterACoordinatorB { get; init; } = default!;

        /// <summary>Coordinator in tenant A, deactivated (permanent lockout) while a session may still exist.</summary>
        public PersonaUser DeactivatedCoordinatorA { get; init; } = default!;

        /// <summary>Requester in tenant A, temporarily locked after failed logins.</summary>
        public PersonaUser TemporarilyLockedRequesterA { get; init; } = default!;

        /// <summary>Draft of <see cref="Requester"/> in tenant A.</summary>
        public int DraftProjectA { get; init; }

        /// <summary>InCommittee in tenant A, coordinators A1/A2, member <see cref="CommitteeMemberA"/> with open vote.</summary>
        public int CommitteeProjectA { get; init; }

        /// <summary>InCommittee in tenant B, coordinated by <see cref="CoordinatorB"/>.</summary>
        public int CommitteeProjectB { get; init; }

        /// <summary>Own project of <see cref="RequesterACoordinatorB"/> in tenant A (Review) with an internal comment.</summary>
        public int MixedOwnProjectA { get; init; }

        public const string InternalCommentMarker = "INTERNAL-COMMENT-MARKER";
    }

    public static class PersonaSeeder
    {
        public const string Password = "Test123$persona";
        public const string RoleRequester = "Requester";
        public const string RoleCoordinator = "Coordinator";
        public const string RoleVoter = "Voter";
        public const string RoleAdministrator = "Administrator";

        public static async Task<Personas> SeedAsync(IServiceProvider rootServices)
        {
            using var scope = rootServices.CreateScope();
            var services = scope.ServiceProvider;

            services.GetRequiredService<IdentityContext>().DisableTenantFilter = true;
            var pap = services.GetRequiredService<PAPContext>();
            pap.DisableTenantFilter = true;

            await EnsureRoleAsync(services, RoleRequester, SeedData.Requester);
            await EnsureRoleAsync(services, RoleCoordinator, SeedData.Coordinator);
            await EnsureRoleAsync(services, RoleVoter, SeedData.Voter);

            var tenants = await services.GetRequiredService<TenantManager>().GetAllAsync();
            var a = tenants.Single(t => t.Name == TenantManager.TENANT_BIOBANK).Id;
            var b = tenants.Single(t => t.Name == TenantManager.TENANT_DIZ).Id;

            var adminUser = await services.GetRequiredService<UserManager<ApplicationUser>>().FindByNameAsync(PapWebFactory.AdminEmail)
                ?? throw new InvalidOperationException("Seeded admin not found");
            var adminPerson = await pap.Persons.SingleAsync(p => p.PrincipalId == adminUser.Id);

            var requester = await CreateUserAsync(services, pap, "requester@pap.test", true, (RoleRequester, a), (RoleRequester, b));
            var k1 = await CreateUserAsync(services, pap, "k1.a@pap.test", true, (RoleCoordinator, a));
            var k2 = await CreateUserAsync(services, pap, "k2.a@pap.test", true, (RoleCoordinator, a));
            var kb = await CreateUserAsync(services, pap, "k.b@pap.test", true, (RoleCoordinator, b));
            var g = await CreateUserAsync(services, pap, "g.a@pap.test", true, (RoleVoter, a));
            var mixed = await CreateUserAsync(services, pap, "requester.a.coordinator.b@pap.test", true, (RoleRequester, a), (RoleCoordinator, b));

            return new Personas
            {
                TenantA = a,
                TenantB = b,
                Admin = new PersonaUser(adminUser.Id, adminPerson.ID, PapWebFactory.AdminEmail),
                TenantAdminA = await CreateUserAsync(services, pap, "tenantadmin.a@pap.test", true, (RoleAdministrator, a)),
                // current behaviour: external self registration gets the standard role in all tenants before approval
                Unapproved = await CreateUserAsync(services, pap, "unapproved@extern.test", false, (RoleRequester, a), (RoleRequester, b)),
                Requester = requester,
                CoordinatorA1 = k1,
                CoordinatorA2 = k2,
                CoordinatorB = kb,
                CommitteeMemberA = g,
                UninvolvedA = await CreateUserAsync(services, pap, "uninvolved.a@pap.test", true, (RoleVoter, a)),
                DraftProjectA = await AddProjectAsync(pap, "Draft A", a, requester.PersonId, ProjectStatus.Draft),
                CommitteeProjectA = await AddProjectAsync(pap, "Committee A", a, requester.PersonId, ProjectStatus.InCommittee,
                    k1.PersonId, k2.PersonId, [g.PersonId]),
                CommitteeProjectB = await AddProjectAsync(pap, "Committee B", b, requester.PersonId, ProjectStatus.InCommittee,
                    kb.PersonId, kb.PersonId),
                RequesterACoordinatorB = mixed,
                DeactivatedCoordinatorA = await CreateUserAsync(services, pap, "deactivated.k.a@pap.test", true, DateTimeOffset.MaxValue,
                    (RoleCoordinator, a)),
                TemporarilyLockedRequesterA = await CreateUserAsync(services, pap, "locked.requester.a@pap.test", true, DateTimeOffset.UtcNow.AddHours(1),
                    (RoleRequester, a)),
                MixedOwnProjectA = await AddProjectAsync(pap, "Mixed own A", a, mixed.PersonId, ProjectStatus.Review,
                    k1.PersonId, k2.PersonId, internalComment: Personas.InternalCommentMarker),
            };
        }

        private static async Task EnsureRoleAsync(IServiceProvider services, string role, IEnumerable<string> permissions)
        {
            var roleManager = services.GetRequiredService<RoleManager>();
            if (await roleManager.RoleExistsAsync(role))
                return;

            await roleManager.CreateAsync(new ApplicationRole(role, role) { AssignmentLevel = RoleAssignmentLevel.Process });
            await services.GetRequiredService<PermissionManager>().AddToPermissionAsync(role, permissions);
        }

        /// <summary>Creates a user (with person) whose only role in the tenant holds exactly the given permissions.</summary>
        public static async Task<PersonaUser> CreateTestUserWithPermissionsAsync(IServiceProvider rootServices, string tenantId,
            params string[] permissions)
        {
            var role = $"Test{Guid.NewGuid():N}";
            using (var scope = rootServices.CreateScope())
            {
                await scope.ServiceProvider.GetRequiredService<RoleManager>()
                    .CreateAsync(new ApplicationRole(role, role) { AssignmentLevel = RoleAssignmentLevel.Process });
                await scope.ServiceProvider.GetRequiredService<PermissionManager>().AddToPermissionAsync(role, permissions);
            }
            return await CreateTestUserAsync(rootServices, $"{role}@pap.test", (role, tenantId));
        }

        /// <summary>Creates an additional user (with person) for a single test.</summary>
        public static async Task<PersonaUser> CreateTestUserAsync(IServiceProvider rootServices, string email, params (string Role, string TenantId)[] roles)
        {
            using var scope = rootServices.CreateScope();
            scope.ServiceProvider.GetRequiredService<IdentityContext>().DisableTenantFilter = true;
            var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
            pap.DisableTenantFilter = true;
            return await CreateUserAsync(scope.ServiceProvider, pap, email, true, roles);
        }

        private static Task<PersonaUser> CreateUserAsync(IServiceProvider services, PAPContext pap, string email, bool approved,
            params (string Role, string TenantId)[] roles) => CreateUserAsync(services, pap, email, approved, null, roles);

        private static async Task<PersonaUser> CreateUserAsync(IServiceProvider services, PAPContext pap, string email, bool approved,
            DateTimeOffset? lockoutEnd, params (string Role, string TenantId)[] roles)
        {
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                IsApproved = approved,
                LockoutEnd = lockoutEnd
            };
            var result = await userManager.CreateAsync(user, Password);
            if (!result.Succeeded)
                throw new InvalidOperationException($"Creating {email} failed: {string.Join("; ", result.Errors.Select(e => e.Description))}");

            var roleTenants = services.GetRequiredService<IUserRoleTenantManager>();
            foreach (var (role, tenant) in roles)
                await roleTenants.AssignRoleToUserInTenantAsync(user.Id, role, tenant);

            var person = new Person(user.Id, email)
            {
                FirstName = email.Split('@')[0],
                LastName = "Test",
                LastUpdated = DateTime.UtcNow
            };
            pap.Persons.Add(person);
            await pap.SaveChangesAsync();

            return new PersonaUser(user.Id, person.ID, email);
        }

        /// <summary>Creates a project for a single test (tests that mutate must not use the shared persona projects).</summary>
        public static async Task<int> CreateProjectAsync(IServiceProvider rootServices, string name, string tenant, int requesterId,
            ProjectStatus status, int? primaryId = null, int? secondaryId = null, int[]? committeeMemberIds = null)
        {
            using var scope = rootServices.CreateScope();
            var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
            pap.DisableTenantFilter = true;
            return await AddProjectAsync(pap, name, tenant, requesterId, status, primaryId, secondaryId, committeeMemberIds);
        }

        /// <summary>Adds a file of the given type to a project and returns its id.</summary>
        public static async Task<int> CreateFileAsync(IServiceProvider rootServices, int projectId, FileType type, int uploaderPersonId)
        {
            using var scope = rootServices.CreateScope();
            var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
            pap.DisableTenantFilter = true;

            var file = new PAPFile
            {
                FileName = $"{type}.txt",
                ContentType = "text/plain",
                Content = "test"u8.ToArray(),
                FileType = type,
                UploadDate = DateTimeOffset.UtcNow,
                Project = await pap.Projects.SingleAsync(p => p.ID == projectId),
                UploaderPerson = await pap.Persons.SingleAsync(p => p.ID == uploaderPersonId)
            };
            pap.Files.Add(file);
            await pap.SaveChangesAsync();
            return file.ID;
        }

        private static async Task<int> AddProjectAsync(PAPContext pap, string name, string tenant, int requesterId, ProjectStatus status,
            int? primaryId = null, int? secondaryId = null, int[]? committeeMemberIds = null, string? internalComment = null)
        {
            var requester = await pap.Persons.SingleAsync(p => p.ID == requesterId);
            var now = DateTimeOffset.UtcNow;

            var project = new Project
            {
                Name = name,
                PublicID = $"T_{Guid.NewGuid():N}"[..12],
                Tenant = tenant,
                Status = status,
                DateCreated = now.AddDays(-3),
                Description = name,
                Requester = requester,
                PrimaryCoordinator = primaryId is null ? null : await pap.Persons.SingleAsync(p => p.ID == primaryId),
                SecondaryCoordinator = secondaryId is null ? null : await pap.Persons.SingleAsync(p => p.ID == secondaryId),
                InternalComment = internalComment,
            };

            project.Timeline.Add(new ProjectTimeline { Status = ProjectStatus.Draft, CreationDate = now.AddDays(-3), Person = requester });
            if (status is ProjectStatus.Review or ProjectStatus.InCommittee)
                project.Timeline.Add(new ProjectTimeline { Status = ProjectStatus.Review, CreationDate = now.AddDays(-2), Person = requester });
            if (status is ProjectStatus.InCommittee)
                project.Timeline.Add(new ProjectTimeline { Status = ProjectStatus.InCommittee, CreationDate = now.AddDays(-1), Person = project.PrimaryCoordinator });

            foreach (var memberId in committeeMemberIds ?? [])
            {
                project.Votes.Add(new Vote
                {
                    Person = await pap.Persons.SingleAsync(p => p.ID == memberId),
                    DateCreated = now.AddHours(-12),
                    Status = VoteStatus.Open
                });
            }

            pap.Projects.Add(project);
            await pap.SaveChangesAsync();
            return project.ID;
        }
    }
}
