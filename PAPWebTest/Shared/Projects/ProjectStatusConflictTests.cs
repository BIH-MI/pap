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

using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using PAP.Resources;
using Moq;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Controllers;
using PAP.Web.Models.ViewModels.Project;
using PAP.Web.Extensions;
using PAP.Web.Shared.Projects;

namespace PAP.Web.Test.Shared.Projects
{
    public class ProjectStatusConflictTests
    {
        [Theory]
        [InlineData(ProjectStatus.Review, 10, false)]
        [InlineData(ProjectStatus.Draft, 10, true)]
        [InlineData(ProjectStatus.Review, 11, true)]
        public void StaleForm_DetectsStatusAndTimelineChanges(ProjectStatus status, int timelineId, bool expected)
        {
            var form = new SetProjectStatusViewModel { ExpectedStatus = ProjectStatus.Review, ExpectedTimelineId = 10 };
            Assert.Equal(expected, ProjectStatusConflict.IsStale(form, status, timelineId));
        }

        [Fact]
        public void MissingOrInconsistentTimeline_DoesNotAttributeChangeToUser()
        {
            var change = new ProjectTimeline
            {
                Status = ProjectStatus.Review,
                Person = new Person { FirstName = "Wrong", LastName = "Actor" }
            };
            using var services = CreateLocalizationServices();
            var localizer = services.GetRequiredService<IStringLocalizer<Resource>>();
            Assert.DoesNotContain("Wrong Actor", ProjectStatusConflict.Describe(ProjectStatus.Draft, change, localizer));
            Assert.NotEmpty(ProjectStatusConflict.Describe(ProjectStatus.Draft, null, localizer));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task StaleStatusRequest_ReportsActorAndKeepsCurrentStatus(bool ajax)
        {
            var originalCulture = CultureInfo.CurrentCulture;
            var originalUiCulture = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = new CultureInfo("de-DE");
                await using var connection = new SqliteConnection("Data Source=:memory:");
                await connection.OpenAsync();
                await using var context = new SqlitePapContext(new DbContextOptionsBuilder<PAPContext>()
                    .UseSqlite(connection).Options);
                await context.Database.EnsureCreatedAsync();
                var actor = new Person("actor", "actor@example.test") { FirstName = "Maria", LastName = "Muster" };
                var project = new Project
                {
                    PublicID = "test-1", Name = "Test", Tenant = "tenant", Status = ProjectStatus.Draft,
                    Requester = actor,
                    Timeline = [new ProjectTimeline
                    {
                        Status = ProjectStatus.Draft, CreationDate = DateTimeOffset.UtcNow, Person = actor
                    }]
                };
                context.Projects.Add(project);
                await context.SaveChangesAsync();
                var http = new DefaultHttpContext();
                if (ajax) http.Request.Headers["X-Requested-With"] = "XMLHttpRequest";
                using var services = CreateLocalizationServices();
                var controller = new ProjectController(services.GetRequiredService<IStringLocalizer<Resource>>(), new ProjectManager(new ProjectStore(context)),
                    null!, null!, null!, null!, null!, NullLogger<ProjectController>.Instance)
                {
                    ControllerContext = new ControllerContext { HttpContext = http },
                    TempData = new TempDataDictionary(http, Mock.Of<ITempDataProvider>())
                };

                var result = await controller.SetStatus(project.ID, new SetProjectStatusViewModel
                {
                    Trigger = ProjectMachine.ProjectTriggers.ChangedNeeded,
                    ExpectedStatus = ProjectStatus.Review, ExpectedTimelineId = 0
                }, null!, null!);

                if (ajax) Assert.IsType<JsonResult>(result);
                else Assert.IsType<RedirectToActionResult>(result);
                var messages = Assert.IsType<List<string>>(controller.TempData["ProjectRequest_Core.Notifications.Warning"]);
                Assert.Contains("Maria Muster", Assert.Single(messages));
                Assert.Contains("Entwurf", messages[0]);
                Assert.Contains(project.Timeline.Single().CreationDate.ToLocalTime().ToString("g"), messages[0]);
                Assert.Equal(ProjectStatus.Draft, project.Status);
                Assert.Single(await context.ProjectTimeline.ToListAsync());
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
                CultureInfo.CurrentUICulture = originalUiCulture;
            }
        }

        [Fact]
        public async Task SuccessfulStatusChange_CommitsTimeline_AndRejectsSecondSubmission()
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            await using var context = new SqlitePapContext(new DbContextOptionsBuilder<PAPContext>()
                .UseSqlite(connection).Options);
            await context.Database.EnsureCreatedAsync();
            var actor = new Person("actor", "actor@example.test") { FirstName = "Maria", LastName = "Muster" };
            var project = new Project
            {
                PublicID = "test-1", Name = "Test", Tenant = "tenant", Status = ProjectStatus.Completed,
                Requester = actor, PrimaryCoordinator = actor, SecondaryCoordinator = actor
            };
            context.Projects.Add(project);
            await context.SaveChangesAsync();
            var manager = new ProjectManager(new ProjectStore(context));
            var machine = new ProjectMachine(manager, null!, null!, null!, null!, null!, null!, null!);
            var auth = new Mock<IAuthorizationService>();
            auth.Setup(x => x.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<object>(), It.IsAny<IEnumerable<IAuthorizationRequirement>>()))
                .ReturnsAsync(AuthorizationResult.Success());
            var evaluator = new ProjectActionEvaluator(manager, machine, auth.Object);
            var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, actor.Email)], "Test"));
            var form = new SetProjectStatusViewModel
            {
                Trigger = ProjectMachine.ProjectTriggers.Close, ExpectedStatus = ProjectStatus.Completed,
                ExpectedTimelineId = 0, Comment = "Finished"
            };

            var result = await manager.TryChangeStatusAsync(project.ID, form, user, machine, evaluator);
            Assert.Equal(ProjectStatusChangeOutcome.Changed, result.Outcome);
            Assert.Equal(ProjectStatus.Closed, project.Status);
            var change = Assert.Single(await context.ProjectTimeline.ToListAsync());
            Assert.Equal(ProjectStatus.Closed, change.Status);
            Assert.Equal(actor.ID, change.Person!.ID);

            result = await manager.TryChangeStatusAsync(project.ID, form, user, machine, evaluator);
            Assert.Equal(ProjectStatusChangeOutcome.Conflict, result.Outcome);
            Assert.Equal(ProjectStatus.Closed, result.CurrentStatus);
            Assert.Equal(actor.ID, result.LastChange!.Person!.ID);
            Assert.Single(await context.ProjectTimeline.ToListAsync());
        }

        [Fact]
        public async Task MissingProject_ReturnsNotFound()
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            await using var context = new SqlitePapContext(new DbContextOptionsBuilder<PAPContext>()
                .UseSqlite(connection).Options);
            await context.Database.EnsureCreatedAsync();
            var manager = new ProjectManager(new ProjectStore(context));

            var result = await manager.TryChangeStatusAsync(999, new SetProjectStatusViewModel(),
                new ClaimsPrincipal(), null!, null!);

            Assert.Equal(ProjectStatusChangeOutcome.NotFound, result.Outcome);
        }

        [Fact]
        public async Task FailedStatusOperation_RollsBackSavedStatus()
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            await using var context = new SqlitePapContext(new DbContextOptionsBuilder<PAPContext>()
                .UseSqlite(connection).Options);
            await context.Database.EnsureCreatedAsync();
            var project = new Project
            {
                Name = "Test", PublicID = "test-1", Tenant = "tenant", Status = ProjectStatus.Completed,
                Requester = new Person("actor", "actor@example.test") { FirstName = "Maria", LastName = "Muster" }
            };
            context.Projects.Add(project);
            await context.SaveChangesAsync();
            var store = new ProjectStore(context);

            await Assert.ThrowsAsync<InvalidOperationException>(() => store.ExecuteStatusChangeAsync(project.ID, async (_, _) =>
            {
                await store.SetStatus(project.ID, ProjectStatus.Closed);
                throw new InvalidOperationException("Timeline write failed");
            }));

            var saved = await context.Projects.AsNoTracking().SingleAsync();
            Assert.Equal(ProjectStatus.Completed, saved.Status);
            Assert.Empty(await context.ProjectTimeline.ToListAsync());
        }

        private sealed class SqlitePapContext : PAPContext
        {
            // logic test without tenant context; the tenant query filters are fail-closed
            public SqlitePapContext(DbContextOptions<PAPContext> options) : base(options, null!) => DisableTenantFilter = true;

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);
                modelBuilder.Entity<ProjectTimeline>().Property(x => x.CreationDate)
                    .HasConversion(x => x.UtcDateTime, x => new DateTimeOffset(x, TimeSpan.Zero));
            }
        }

        private static ServiceProvider CreateLocalizationServices() =>
            new ServiceCollection().AddLogging().AddLocalization().BuildServiceProvider();

        [Theory]
        [InlineData("de-DE", "Der Statuswechsel wurde nicht ausgeführt.", "Berechtigungen")]
        [InlineData("en-US", "The status change was not performed.", "permissions")]
        public void ConflictMessages_UseLocalizedResources(string culture, string expected, string permissionText)
        {
            var originalCulture = CultureInfo.CurrentCulture;
            var originalUiCulture = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = new CultureInfo(culture);
                using var services = CreateLocalizationServices();
                var localizer = services.GetRequiredService<IStringLocalizer<Resource>>();
                Assert.False(localizer["StatusChangeConflict"].ResourceNotFound);
                Assert.False(localizer["StatusChangeConflictUnknownActor"].ResourceNotFound);
                Assert.False(localizer["StatusChangeNotAllowed"].ResourceNotFound);
                var change = new ProjectTimeline
                {
                    Status = ProjectStatus.Draft, CreationDate = DateTimeOffset.UtcNow,
                    Person = new Person { FirstName = "Maria", LastName = "Muster" }
                };
                var message = ProjectStatusConflict.Describe(ProjectStatus.Draft, change, localizer);
                Assert.Contains(expected, message);
                Assert.Contains("Maria Muster", message);
                Assert.Contains(change.CreationDate.ToLocalTime().ToDisplayDateTime(seconds: false), message);
                Assert.Contains(permissionText, ProjectStatusConflict.NotAllowed(ProjectStatus.Draft, localizer));
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
                CultureInfo.CurrentUICulture = originalUiCulture;
            }
        }
    }
}
