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
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.Committee;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Permission;
using PAP.Web.Shared.Role;
using PAP.Web.Shared.Tenant;
using PAP.Web.Shared.User;
using System.Collections.ObjectModel;

namespace PAP.Web.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider, string initialUserPwd, string initialUserEmail)
        {
            var identityContext = serviceProvider.GetRequiredService<IdentityContext>();
            var papDbContext = serviceProvider.GetRequiredService<PAPContext>();

            identityContext.DisableTenantFilter = true;
            papDbContext.DisableTenantFilter = true;

            // apply migration scripts async
            await papDbContext.Database.MigrateAsync();
            await identityContext.Database.MigrateAsync();

            // check if seed by ignoring query filters
            if (await identityContext.Users.AnyAsync())
            {
                return;   // DB has been seeded
            }

            var adminId = await EnsureUser(serviceProvider, initialUserPwd, initialUserEmail);

            // tenants
            var tenants = await EnsureTenants(serviceProvider);

            // tenant for admin
            var allTenants = tenants.Select(t => t.Id).ToArray();
            await EnsureRoleTenant(serviceProvider, adminId, nameof(Administrator), allTenants);

            // person for admin
            papDbContext.Persons.Add(
                new Person
                {
                    FirstName = string.Empty,
                    LastName = initialUserEmail,
                    AcademicTitle = AcademicTitle.None,
                    Email = initialUserEmail,
                    PrincipalId = adminId,
                    LastUpdated = DateTime.UtcNow,
                });
        }

        /// <summary>
        /// Idempotent: makes the configured initial administrator a system administrator as long as
        /// no system administrator exists (runs on every start, also for existing databases).
        /// </summary>
        public static async Task EnsureSystemAdminAsync(IServiceProvider serviceProvider, string adminEmail)
        {
            var identityContext = serviceProvider.GetRequiredService<IdentityContext>();
            identityContext.DisableTenantFilter = true;

            if (await identityContext.Users.AnyAsync(u => u.IsSystemAdmin))
                return;

            var admin = await identityContext.Users.FirstOrDefaultAsync(u => u.NormalizedEmail == adminEmail.ToUpperInvariant());
            if (admin is null)
                return;

            admin.IsSystemAdmin = true;
            await identityContext.SaveChangesAsync();

            await GrantAdministratorInAllTenantsAsync(serviceProvider, admin.Id);
        }

        /// <summary>
        /// K-10: the system administrator manages users through the role Administrator in every tenant; the flag
        /// itself grants no tenant permissions. Idempotent; used when the flag is set by the bootstrap.
        /// </summary>
        public static async Task GrantAdministratorInAllTenantsAsync(IServiceProvider serviceProvider, string userId)
        {
            var identityContext = serviceProvider.GetRequiredService<IdentityContext>();
            identityContext.DisableTenantFilter = true;

            var tenantIds = await identityContext.Tenants.Select(t => t.Id).ToArrayAsync();
            await EnsureRoleTenant(serviceProvider, userId, nameof(Administrator), tenantIds);
        }

        public static async Task SeedUser(IServiceProvider serviceProvider, string initialUserPwd)
        {
            var context = serviceProvider.GetRequiredService<IdentityContext>();

            if (await context.Users.CountAsync() > 1) // more than the standard admin user
            {
                return;   // DB has been seeded
            }

            // tenants for users
            var tenantManager = serviceProvider.GetRequiredService<TenantManager>();
            var allTenants = await tenantManager.GetAllAsync();

            var papUser = await EnsureUser(serviceProvider, initialUserPwd, "mario@example.test");
            await EnsureRoleTenant(serviceProvider, papUser, nameof(Coordinator), allTenants.First(t => t.Name == TenantManager.TENANT_BIOBANK).Id);

            papUser = await EnsureUser(serviceProvider, initialUserPwd, "moritz@example.test");
            await EnsureRoleTenant(serviceProvider, papUser, nameof(Voter), allTenants.First(t => t.Name == TenantManager.TENANT_BIOBANK).Id);

            papUser = await EnsureUser(serviceProvider, initialUserPwd, "bea@example.test");
            await EnsureRoleTenant(serviceProvider, papUser, nameof(Requester), [.. allTenants.Where(t => t.Name == TenantManager.TENANT_BIOBANK 
                                                                                    || t.Name == TenantManager.TENANT_DIZ).Select(t => t.Id)]);

            papUser = await EnsureUser(serviceProvider, initialUserPwd, "max@example.test");
            await EnsureRoleTenant(serviceProvider, papUser, nameof(Voter), allTenants.First(t => t.Name == TenantManager.TENANT_BIOBANK).Id);

            papUser = await EnsureUser(serviceProvider, initialUserPwd, "marie@example.test");
            await EnsureRoleTenant(serviceProvider, papUser, nameof(Coordinator), allTenants.First(t => t.Name == TenantManager.TENANT_BIOBANK).Id);

            papUser = await EnsureUser(serviceProvider, initialUserPwd, "demo@example.test");
            await EnsureRoleTenant(serviceProvider, papUser, nameof(Administrator), [.. allTenants.Select(t => t.Id)]);

            papUser = await EnsureUser(serviceProvider, initialUserPwd, "michael@example.test");
            await EnsureRoleTenant(serviceProvider, papUser, nameof(Coordinator), allTenants.First(t => t.Name == TenantManager.TENANT_BIOBANK).Id);
        }

        private static async Task<List<ApplicationTenant>> EnsureTenants(IServiceProvider serviceProvider)
        {
            ArgumentNullException.ThrowIfNull(serviceProvider.GetRequiredService<TenantManager>());

            string[] allTenants = [
                                TenantManager.TENANT_BIOBANK, 
                                TenantManager.TENANT_DIZ, 
                                TenantManager.TENANT_BIODIZ
                             ];

            var list = new List<ApplicationTenant>();
            var tenantManager = serviceProvider.GetRequiredService<TenantManager>();

            foreach (var t in allTenants)
            {
                var added = await tenantManager.AddAsync(new ApplicationTenant { Name = t });
                list.Add(added);
            }

            return list;
        }

        private static async Task<string> EnsureUser(IServiceProvider serviceProvider, string initialUserPwd, string UserName)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager>();

            var user = await userManager.FindByNameAsync(UserName);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = UserName,
                    EmailConfirmed = true,
                    IsApproved = true
                };
                var result = await userManager.CreateAsync(user, initialUserPwd);

                if (!result.Succeeded)
                {
                    var errors = string.Join(
                        "; ",
                        result.Errors.Select(e => $"{e.Code}: {e.Description}"));

                    throw new InvalidOperationException(
                        $"Failed to create initial user {UserName}. {errors}");
                }
            }

            return user.Id;
        }

        private static async Task<IdentityResult> EnsureRoleTenant(IServiceProvider serviceProvider, string uid, string role, params string[] tenantIds)
        {
            var userRoleTenantManager = serviceProvider.GetRequiredService<IUserRoleTenantManager>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager>();
            var permissionManager = serviceProvider.GetRequiredService<PermissionManager>();

            ArgumentNullException.ThrowIfNull(permissionManager);
            ArgumentNullException.ThrowIfNull(userRoleTenantManager);
            ArgumentNullException.ThrowIfNull(roleManager);

            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new ApplicationRole(role, nameof(role))
                {
                    // process roles may be assigned by coordinators, the administrator role only by administrators
                    AssignmentLevel = role == nameof(Administrator) ? RoleAssignmentLevel.TenantAdmin : RoleAssignmentLevel.Process
                });

                // add standard rights
                switch (role)
                {
                    case nameof(Administrator): await permissionManager.AddToPermissionAsync(role, Administrator); break;
                    case nameof(Coordinator): await permissionManager.AddToPermissionAsync(role, Coordinator); break;
                    case nameof(Requester): await permissionManager.AddToPermissionAsync(role, Requester); break;
                    case nameof(Voter): await permissionManager.AddToPermissionAsync(role, Voter); break;
                    default: break;
                }
            }
            foreach (var tenantId in tenantIds)
            {
                var result = await userRoleTenantManager.AssignRoleToUserInTenantAsync(uid, role, tenantId);
                if (result != IdentityResult.Success)
                {
                    return result;
                }
            }
            return await Task.FromResult(IdentityResult.Success);
        }

        public static async Task SeedPAPDb(IServiceProvider serviceProvider)
        {
            var papDbContext = serviceProvider.CreateScope().ServiceProvider.GetRequiredService<PAPContext>();
            // the demo data spans all tenants and is written before any user is signed in
            papDbContext.DisableTenantFilter = true;

            if (!(await papDbContext.Persons.CountAsync() > 1)) // the first user was the admin user initialised before
            {
                // do initializations
                await SeedPersons(papDbContext, serviceProvider);

                await SeedProjectRequests(papDbContext, serviceProvider);

                await SeedMaterialRequests(papDbContext);

                await SeedCommittee(papDbContext);
            }
        }

        private static async Task SeedCommittee(PAPContext context)
        {
            /*AMG_0_2016*/
            var project = await context.Projects.FirstAsync(x => x.PublicID.Equals("AMG_0_2016"));
            project.VoteDeadline = DateTime.UtcNow.AddDays(10);

            context.Votes.Add(
                new Vote
                {
                    Status = VoteStatus.Open,
                    Project = project,
                    DateCreated = DateTime.UtcNow.AddDays(-2),
                    Person = await context.Persons.FirstAsync(x => x.FirstName == "Max"),
                });

            context.Votes.Add(
                new Vote
                {
                    Status = VoteStatus.Open,
                    Project = project,
                    DateCreated = DateTime.UtcNow.AddDays(-2).AddHours(-1),
                    Person = await context.Persons.FirstAsync(x => x.FirstName == "Moritz"),
                });

            context.Votes.Add(
                new Vote
                {
                    Status = VoteStatus.Approved,
                    Project = project,
                    DateCreated = DateTime.UtcNow.AddDays(-1),
                    DateVoted = DateTime.UtcNow.AddDays(-1),
                    Person = await context.Persons.FirstAsync(x => x.FirstName == "Moritz"),
                    Comment = "Alles Klar."
                });

            context.CommitteeComments.Add(
               new CommitteeComment
               {
                   Author = await context.Persons.FirstAsync(x => x.FirstName == "Moritz"),
                   DateCreated = DateTime.UtcNow.AddDays(-1).AddMinutes(10),
                   Project = project,
                   Text = "Stimm mal ab, Max!"
               });

            /*R_4_2015*/
            project = await context.Projects.FirstAsync(x => x.PublicID.Equals("R_4_2015"));
            project.VoteDeadline = DateTime.UtcNow.AddDays(30);

            context.Votes.Add(
                new Vote
                {
                    Status = VoteStatus.Open,
                    Project = project,
                    DateCreated = DateTime.UtcNow.AddYears(-3).AddHours(-1).AddMinutes(-23),
                    Person = await context.Persons.FirstAsync(x => x.FirstName == "Max"),
                });

            context.Votes.Add(
                new Vote
                {
                    Status = VoteStatus.Approved,
                    Project = project,
                    DateCreated = DateTime.UtcNow.AddYears(-3).AddDays(10).AddHours(-2).AddMinutes(10),
                    DateVoted = DateTime.UtcNow.AddYears(-3).AddDays(10).AddHours(-2).AddMinutes(-23),
                    Person = await context.Persons.FirstAsync(x => x.FirstName == "Max"),
                    Comment = "Okay."
                });

            context.Votes.Add(
                new Vote
                {
                    Status = VoteStatus.Open,
                    Project = project,
                    DateCreated = DateTime.UtcNow.AddYears(-3).AddHours(-1).AddMinutes(33),
                    Person = await context.Persons.FirstAsync(x => x.FirstName == "Moritz")
                });

            context.Votes.Add(
                new Vote
                {
                    Status = VoteStatus.Approved,
                    Project = project,
                    DateCreated = DateTime.UtcNow.AddYears(-3).AddDays(9).AddHours(-1).AddMinutes(33),
                    DateVoted = DateTime.UtcNow.AddYears(-3).AddDays(9).AddHours(-1).AddMinutes(33),
                    Person = await context.Persons.FirstAsync(x => x.FirstName == "Moritz")
                });

            await context.SaveChangesAsync();
        }

        private static async Task SeedPersons(PAPContext context, IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager>() ?? throw new Exception("userManager null");

            context.Persons.Add(
                new Person
                {
                    FirstName = "Michael",
                    LastName = "Mustermann",
                    AcademicTitle = AcademicTitle.None,
                    Email = "michael@example.test",
                    PrincipalId = (await userManager.FindByEmailAsync("michael@example.test")).Id,
                    LastUpdated = DateTime.UtcNow,
                    TelephoneNumber = "0012/110220",
                });
            context.Persons.Add(
                new Person
                {
                    FirstName = "Demo",
                    LastName = "User",
                    AcademicTitle = AcademicTitle.None,
                    Email = "demo@example.test",
                    PrincipalId = (await userManager.FindByEmailAsync("demo@example.test")).Id,
                    LastUpdated = DateTime.UtcNow,
                    TelephoneNumber = "4567/456789",
                });
            context.Persons.Add(
                new Person
                {
                    FirstName = "Marie",
                    LastName = "Mustermann",
                    AcademicTitle = AcademicTitle.None,
                    Email = "marie@example.test",
                    PrincipalId = (await userManager.FindByEmailAsync("marie@example.test")).Id,
                    LastUpdated = DateTime.UtcNow,
                    TelephoneNumber = "4567/456789",
                });
            context.Persons.Add(
                new Person
                {
                    FirstName = "Max",
                    LastName = "Mustermann",
                    AcademicTitle = AcademicTitle.ProfDr,
                    Email = "max@example.test",
                    PrincipalId = (await userManager.FindByEmailAsync("max@example.test")).Id,
                    LastUpdated = DateTime.UtcNow,
                    TelephoneNumber = "0123/456789",
                });
            context.Persons.Add(
                new Person
                {
                    FirstName = "Bea",
                    LastName = "Beispiel",
                    AcademicTitle = AcademicTitle.ProfDr,
                    Email = "bea@example.test",
                    PrincipalId = (await userManager.FindByEmailAsync("bea@example.test")).Id,
                    TelephoneNumber = "1234/567890",
                });
            context.Persons.Add(
                new Person
                {
                    FirstName = "Moritz",
                    LastName = "Müller",
                    AcademicTitle = AcademicTitle.None,
                    Email = "moritz@example.test",
                    PrincipalId = (await userManager.FindByEmailAsync("moritz@example.test")).Id,
                    LastUpdated = DateTime.UtcNow.AddDays(-1),
                    TelephoneNumber = "0012/000010",
                });
            context.Persons.Add(
                new Person
                {
                    FirstName = "Mario",
                    LastName = "Core",
                    AcademicTitle = AcademicTitle.None,
                    Email = "mario@example.test",
                    PrincipalId = (await userManager.FindByEmailAsync("mario@example.test")).Id,
                    LastUpdated = DateTime.UtcNow.AddDays(-3),
                    TelephoneNumber = "030/123456",
                });

            await context.SaveChangesAsync();
        }

        private static async Task SeedProjectRequests(PAPContext context, IServiceProvider serviceProvider)
        {
            var tenantManager = serviceProvider.GetRequiredService<TenantManager>() ?? throw new Exception("tenantManager null");
            var bbTenant = await tenantManager.GetByNameAsync(TenantManager.TENANT_BIOBANK);

            context.Projects.Add(
                new Project
                {
                    Name = "Pankreas Research (2012)",
                    PublicID = "R_0_2012",
                    Description = "Researching pankreas tumors. 2012",
                    MaterialRequests = await context.MaterialRequests.Where(d => d.NumSamples == 12).ToListAsync(),
                    PrimaryCoordinator = await context.Persons.FirstAsync(d => d.FirstName == "Marie"),
                    SecondaryCoordinator = await context.Persons.FirstAsync(d => d.FirstName == "Mario"),
                    Requester = await context.Persons.FirstAsync(d => d.FirstName == "Bea"),
                    Tenant = bbTenant.Id,
                    CentrumOther = "Institut für Pathologie",
                    Superior = "Dr. Herrmann Anders",
                    Position = "Studentischer Mitarbeiter",
                    Status = ProjectStatus.Rejected
                });
            context.Projects.Add(
                new Project
                {
                    Name = "Pankreas Research (2013)",
                    PublicID = "R_1_2013",
                    Description = "Researching pankreas tumors. 2013",
                    MaterialRequests = await context.MaterialRequests.Where(d => d.NumSamples == 13).ToListAsync(),
                    PrimaryCoordinator = await context.Persons.FirstAsync(d => d.FirstName == "Marie"),
                    SecondaryCoordinator = await context.Persons.FirstAsync(d => d.FirstName == "Mario"),
                    Requester = await context.Persons.FirstAsync(d => d.FirstName == "Bea"),
                    Tenant = bbTenant.Id,
                    CentrumOther = "Institut für Pathologie",
                    Superior = "Dr. Herrmann Anders",
                    Position = "Studentischer Mitarbeiter",
                    Status = ProjectStatus.Closed
                });
            context.Projects.Add(
                new Project
                {
                    Name = "Pankreas Research (2014)",
                    PublicID = "R_2_2014",
                    Description = "Researching pankreas tumors. 2014",
                    MaterialRequests = await context.MaterialRequests.Where(d => d.NumSamples == 14).ToListAsync(),
                    PrimaryCoordinator = await context.Persons.FirstAsync(d => d.FirstName == "Marie"),
                    SecondaryCoordinator = await context.Persons.FirstAsync(d => d.FirstName == "Mario"),
                    Requester = await context.Persons.FirstAsync(d => d.FirstName == "Bea"),
                    Tenant = bbTenant.Id,
                    CentrumOther = "Neuologie CBF",
                    Superior = "Dr. Eik Ehlers",
                    Position = "MA",
                    Status = ProjectStatus.Closed
                });
            context.Projects.Add(
                new Project
                {
                    Name = "Pankreas Research (2015)",
                    PublicID = "R_4_2015",
                    Description = "Researching pankreas tumors. 2015",
                    MaterialRequests = await context.MaterialRequests.Where(d => d.NumSamples == 200).ToListAsync(),
                    PrimaryCoordinator = await context.Persons.FirstAsync(d => d.FirstName == "Mario"),
                    SecondaryCoordinator = await context.Persons.FirstAsync(d => d.FirstName == "Marie"),
                    Requester = await context.Persons.FirstAsync(d => d.FirstName == "Bea"),
                    Tenant = bbTenant.Id,
                    CentrumOther = "Notfallmedizin",
                    Superior = "Prof. Klee",
                    Position = "Postdoc",
                    Status = ProjectStatus.Closed
                });
            context.Projects.Add(
                new Project
                {
                    Name = "Lymphknoten und Hals Forschung #1",
                    PublicID = "R_5_2016",
                    Description = "Forschung zu Projekt zu Hals und Lymphknoten Karzinomen.",
                    MaterialRequests = await context.MaterialRequests.Where(d => d.NumCases == 50).ToListAsync(),
                    PrimaryCoordinator = await context.Persons.FirstAsync(d => d.FirstName == "Mario"),
                    SecondaryCoordinator = await context.Persons.FirstAsync(d => d.FirstName == "Marie"),
                    Requester = await context.Persons.FirstAsync(d => d.FirstName == "Bea"),
                    Tenant = bbTenant.Id,
                    CentrumOther = "Radiologie CVK",
                    Superior = "Olmo Radosz",
                    Position = "MA",
                    Status = ProjectStatus.Approved
                });
            context.Projects.Add(
                new Project
                {
                    Name = "Lungenkrebs, Onkologisches Projekt nach AMG",
                    PublicID = "AMG_0_2016",
                    Description = "Lungenkrebs Material. Es ist ein onkologisches Projekt nach AMG.",
                    MaterialRequests = await context.MaterialRequests.Where(d => d.NumSamples == 100).ToListAsync(),
                    InternalComment = "Telefonische Absprache. Siehe Anhänge.",
                    PrimaryCoordinator = await context.Persons.FirstAsync(d => d.FirstName == "Marie"),
                    SecondaryCoordinator = await context.Persons.FirstAsync(d => d.FirstName == "Mario"),
                    Requester = await context.Persons.FirstAsync(d => d.FirstName == "Bea"),
                    Tenant = bbTenant.Id,
                    CentrumOther = "Innere Medizin CCM",
                    Superior = "Dr. Theresa Neumann",
                    Position = "MTA",
                    Status = ProjectStatus.InCommittee
                });
            context.Projects.Add(
                new Project
                {
                    Name = "Pankreas Research (2016)",
                    PublicID = "R_6_2016",
                    Description = "Researching pankreas tumors. 2016",
                    MaterialRequests = await context.MaterialRequests.Where(d => d.NumSamples == 201).ToListAsync(),
                    PrimaryCoordinator = await context.Persons.FirstAsync(d => d.FirstName == "Marie"),
                    SecondaryCoordinator = await context.Persons.FirstAsync(d => d.FirstName == "Mario"),
                    Requester = await context.Persons.FirstAsync(d => d.FirstName == "Bea"),
                    Tenant = bbTenant.Id,
                    CentrumOther = "Institut für Neuropathologie",
                    Superior = "Dr. Anja Kaufmann",
                    Position = "Mitarbeiter",
                    Status = ProjectStatus.Closed
                });

            await context.SaveChangesAsync();

            var project = await context.Projects.FirstAsync(x => x.PublicID.Equals("R_0_2012"));
            project.Timeline = [
                new()
                {
                    CreationDate = DateTime.UtcNow.AddYears(-4).AddDays(11).AddHours(12).AddMinutes(5),
                    Status = ProjectStatus.Draft,
                    Person = project.Requester
                },
                new()
                {
                    CreationDate = DateTime.UtcNow.AddYears(-4).AddDays(11).AddHours(12).AddMinutes(10),
                    Status = ProjectStatus.Review,
                    Person = project.Requester
                }
            ];

            project = await context.Projects.FirstAsync(x => x.PublicID.Equals("R_4_2015"));
            project.Timeline = [
                new()
                {
                    CreationDate = DateTime.UtcNow.AddYears(-1).AddDays(90).AddHours(10).AddMinutes(5),
                    Status = ProjectStatus.Review,
                    Comment = "Kommentar",
                    Person = project.Requester
                },
                new()
                {
                    CreationDate = DateTime.UtcNow.AddYears(-1).AddDays(90).AddHours(10).AddMinutes(5),
                    Status = ProjectStatus.Review,
                    Comment = "Kommentar",
                    Person = project.Requester
                },
                new()
                {
                    CreationDate = DateTime.UtcNow.AddYears(-1).AddDays(92).AddHours(10).AddMinutes(5),
                    Status = ProjectStatus.InCommittee,
                    Comment = "Kommentar",
                    Person = project.PrimaryCoordinator
                },
                new()
                {
                    CreationDate = DateTime.UtcNow.AddYears(-1).AddDays(99).AddHours(-3).AddMinutes(7),
                    Status = ProjectStatus.Approved,
                    Comment = "Kommentar",
                    Person = project.PrimaryCoordinator
                },
                new()
                {
                    CreationDate = DateTime.UtcNow.AddYears(-1).AddDays(103).AddHours(4).AddMinutes(-4),
                    Status = ProjectStatus.Completed,
                    Comment = "Kommentar",
                    Person = project.PrimaryCoordinator
                }
            ];

            project = await context.Projects.FirstAsync(x => x.PublicID.Equals("AMG_0_2016"));
            project.Timeline = [
                new()
                {
                    CreationDate = DateTime.UtcNow.AddYears(-1).AddDays(-10).AddHours(3).AddMinutes(-10),
                    Status = ProjectStatus.Draft,
                    Comment = "Kommentar",
                    Person = project.Requester
                }
            ];

            await context.SaveChangesAsync();

            (await context.Projects.FirstAsync(x => x.PublicID.Equals("AMG_0_2016"))).DateCreated = DateTime.UtcNow.AddDays(-10).AddHours(3).AddMinutes(-10);
            (await context.Projects.FirstAsync(x => x.PublicID.Equals("R_0_2012"))).DateCreated = DateTime.UtcNow.AddYears(-4).AddDays(11).AddHours(12).AddMinutes(5);
            (await context.Projects.FirstAsync(x => x.PublicID.Equals("R_1_2013"))).DateCreated = DateTime.UtcNow.AddYears(-3).AddDays(1).AddHours(-2).AddMinutes(-23);
            (await context.Projects.FirstAsync(x => x.PublicID.Equals("R_2_2014"))).DateCreated = DateTime.UtcNow.AddYears(-2).AddDays(-1).AddHours(-1).AddMinutes(-1);
            (await context.Projects.FirstAsync(x => x.PublicID.Equals("R_4_2015"))).DateCreated = DateTime.UtcNow.AddYears(-1).AddDays(90).AddHours(10).AddMinutes(5);
            (await context.Projects.FirstAsync(x => x.PublicID.Equals("R_6_2016"))).DateCreated = DateTime.UtcNow.AddDays(-2).AddHours(-1).AddMinutes(20);
            (await context.Projects.FirstAsync(x => x.PublicID.Equals("R_5_2016"))).DateCreated = DateTime.UtcNow.AddDays(-10).AddHours(-1).AddMinutes(20);

            await context.SaveChangesAsync();
        }

        private static async Task SeedMaterialRequests(PAPContext context)
        {
            context.MaterialRequests.Add(
                new MaterialRequest
                {
                    Material = await context.Materials.FirstAsync(m => m.Name == "EP"), // "Plasma"),
                    Disease = await context.Diseases.FirstAsync(m => m.Name == "C46.3"), // "Lymphknoten Karzinom"),
                    NumCases = 50,
                    Comment = "",
                    Project = await context.Projects.SingleAsync(p => p.PublicID == "R_5_2016")
                });
            context.MaterialRequests.Add(
                new MaterialRequest
                {
                    Material = await context.Materials.FirstAsync(m => m.Name == "EP"), // "Plasma"),
                    Disease = await context.Diseases.FirstAsync(m => m.Name == "C47.0"), // "Hals Karzinom"),
                    NumCases = 50,
                    Comment = "",
                    Project = await context.Projects.SingleAsync(p => p.PublicID == "R_5_2016")
                });
            context.MaterialRequests.Add(
                new MaterialRequest
                {
                    Material = await context.Materials.FirstAsync(m => m.Name == "LES"), // "Kryomaterial"),
                    Disease = await context.Diseases.FirstAsync(m => m.Name == "C78.0"), // "Lungen Karzinom"),
                    NumSamples = 100,
                    Comment = "",
                    Project = await context.Projects.SingleAsync(p => p.PublicID == "AMG_0_2016")
                });
            context.MaterialRequests.Add(
                new MaterialRequest
                {
                    Material = await context.Materials.FirstAsync(m => m.Name == "RNA"),
                    Disease = await context.Diseases.FirstAsync(m => m.Name == "D13.6"), // "Pankreas Karzinom"),
                    NumSamples = 200,
                    Comment = "",
                    Status = RequestStatus.NotAvailable,
                    Project = await context.Projects.SingleAsync(p => p.PublicID == "R_4_2015")
                });
            context.MaterialRequests.Add(
                new MaterialRequest
                {
                    Material = await context.Materials.FirstAsync(m => m.Name == "GEW"), // "Paraffinmaterial (FFPE)"),
                    Disease = await context.Diseases.FirstAsync(m => m.Name == "D13.6"), // "Pankreas Karzinom"),
                    NumSamples = 201,
                    Comment = "",
                    Project = await context.Projects.SingleAsync(p => p.PublicID == "R_6_2016")
                });
            context.MaterialRequests.Add(
                new MaterialRequest
                {
                    Material = await context.Materials.FirstAsync(m => m.Name == "SER"), // "Serum"),
                    Disease = await context.Diseases.FirstAsync(m => m.Name == "D13.6"), // "Pankreas Karzinom"),
                    NumSamples = 12,
                    Comment = "",
                    Status = RequestStatus.NotAvailable,
                    Project = await context.Projects.SingleAsync(p => p.PublicID == "R_0_2012")
                });
            context.MaterialRequests.Add(
                new MaterialRequest
                {
                    Material = await context.Materials.FirstAsync(m => m.Name == "SER"), // "Serum"),
                    Disease = await context.Diseases.FirstAsync(m => m.Name == "D13.6"), // "Pankreas Karzinom"),
                    NumSamples = 13,
                    Comment = "",
                    Status = RequestStatus.NotAvailable,
                    Project = await context.Projects.SingleAsync(p => p.PublicID == "R_1_2013")
                });
            context.MaterialRequests.Add(
                new MaterialRequest
                {
                    Material = await context.Materials.FirstAsync(m => m.Name == "SER"), // "Serum"),
                    Disease = await context.Diseases.FirstAsync(m => m.Name == "D13.6"), // "Pankreas Karzinom"),
                    NumSamples = 14,
                    Comment = "",
                    Status = RequestStatus.NotAvailable,
                    Project = await context.Projects.SingleAsync(p => p.PublicID == "R_2_2014")
                });
            await context.SaveChangesAsync();
        }


        // new installations get the catalog v2 permissions only; all checks use catalog v2 since P1-3
        public static IReadOnlyList<string> Requester => StandardRolePermissions.Requester;
        public static IReadOnlyList<string> Coordinator => StandardRolePermissions.Coordinator;
        public static IReadOnlyList<string> Administrator => StandardRolePermissions.Administrator;
        public static IReadOnlyList<string> Voter => StandardRolePermissions.Voter;

        // permissions of the standard roles before catalog v2, kept for the tests of the role claim migration

        public static IReadOnlyList<string> RequesterLegacy { get; } = new ReadOnlyCollection<string>(
        [
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Status, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Status, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Requests, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Requests, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Requests, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Files, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Files, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Files, PAPAction.Delete).Equals(r)),
        ]
        );

        public static IReadOnlyList<string> CoordinatorLegacy { get; } = new ReadOnlyCollection<string>(
        [
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Projects, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Projects, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Projects, PAPAction.ViewAll).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Projects, PAPAction.UpdateAll).Equals(r)),

            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Actors, PAPAction.Assign).Equals(r)),


            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Status, PAPAction.UpdateAll).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Status, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Status, PAPAction.View).Equals(r)),

            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Files, PAPAction.Delete).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Files, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Files, PAPAction.View).Equals(r)),

            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.TimeLineComment, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.TimeLineComment, PAPAction.View).Equals(r)),

            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.TimeLine, PAPAction.View).Equals(r)),

            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.Approve).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.ViewAll).Equals(r)),

            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.UserRoles, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.UserRoles, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Tenants, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Tenants, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Votes, PAPAction.ViewAll).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Votes, PAPAction.View).Equals(r)),
        ]
        );

        public static IReadOnlyList<string> AdministratorLegacy { get; } = new ReadOnlyCollection<string>(
            [
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Permissions, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Permissions, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Roles, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Roles, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Roles, PAPAction.Delete).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Roles, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Tenants, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Tenants, PAPAction.UpdateAll).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Tenants, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.UserRoles, PAPAction.UpdateAll).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.UserRoles, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.UserRoles, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.Approve).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.ViewAll).Equals(r)),
            LegacyPermissions.ViewOperations,
            LegacyPermissions.ControlOperations,
            ]
        );

        public static IReadOnlyList<string> VoterLegacy { get; } = new ReadOnlyCollection<string>(
        [
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Votes, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Votes, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Votes, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Files, PAPAction.View).Equals(r)),
        ]
        );
    }
}
