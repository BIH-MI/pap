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

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Moq;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Projects;
using PAP.Web.Shared.Tenant;
using PAP.Web.Models.ViewModels.Project;

namespace PAP.Web.Test.Shared.Projects
{
    public class ProjectActionEvaluatorTests
    {
        [Theory]
        [InlineData("first@example.test", true)]
        [InlineData("second@example.test", true)]
        [InlineData("outsider@example.test", false)]
        public async Task ExternalDraft_AssignedCoordinatorsCanSubmit(string email, bool expected)
        {
            await using var context = new PAPContext(new DbContextOptionsBuilder<PAPContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options, null!);
            var project = new Project
            {
                PublicID = "draft-1", Name = "External", Tenant = "tenant", Status = ProjectStatus.Draft,
                Requester = new Person("external", "external@example.test")
                {
                    FirstName = "External", LastName = "Requester", PrincipalType = PrincipalType.ServicePrincipal
                },
                PrimaryCoordinator = new Person("first", "first@example.test") { FirstName = "First", LastName = "Coordinator" },
                SecondaryCoordinator = new Person("second", "second@example.test") { FirstName = "Second", LastName = "Coordinator" },
                DataRequests = [new DataRequest { DataDescription = "Requested data", Status = RequestStatus.Requested }]
            };
            context.Projects.Add(project);
            await context.SaveChangesAsync();

            var auth = new Mock<IAuthorizationService>();
            auth.Setup(x => x.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<object>(), It.IsAny<IEnumerable<IAuthorizationRequirement>>()))
                .ReturnsAsync((ClaimsPrincipal _, object _, IEnumerable<IAuthorizationRequirement> requirements) =>
                    requirements.OfType<PermissionRequirement>().Any(r => r.Permission == PAPPermissions.Projects.Submit)
                        ? AuthorizationResult.Success() : AuthorizationResult.Failed());
            var manager = new ProjectManager(new ProjectStore(context));
            var machine = new ProjectMachine(manager, null!, null!, null!, null!, null!, null!, null!);
            var evaluator = new ProjectActionEvaluator(manager, machine, auth.Object);
            var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, email)], "Test"));

            Assert.Equal(expected, await evaluator.CanExecuteStatusTransitionAsync(
                project.ID, user, ProjectMachine.ProjectTriggers.BeginReview));
        }

        [Fact]
        public async Task DraftWithoutRequests_OffersSubmissionButDoesNotExecuteIt()
        {
            await using var context = new PAPContext(new DbContextOptionsBuilder<PAPContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options, null!);
            var project = new Project
            {
                PublicID = "draft-1", Name = "Draft", Tenant = "tenant", Status = ProjectStatus.Draft,
                Requester = new Person("requester", "requester@example.test") { FirstName = "Test", LastName = "Requester" }
            };
            context.Projects.Add(project);
            await context.SaveChangesAsync();

            var auth = new Mock<IAuthorizationService>();
            auth.Setup(x => x.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<object>(), It.IsAny<IEnumerable<IAuthorizationRequirement>>()))
                .ReturnsAsync(AuthorizationResult.Success());
            var identity = new IdentityContext(new DbContextOptionsBuilder<IdentityContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options, null!) { DisableTenantFilter = true };
            identity.Tenants.Add(new ApplicationTenant { Id = "tenant", Name = "Biobank" });
            await identity.SaveChangesAsync();
            var manager = new ProjectManager(new ProjectStore(context));
            var machine = new ProjectMachine(manager, null!, null!, null!, null!, new TenantManager(new TenantStore(identity)), null!, null!);
            var evaluator = new ProjectActionEvaluator(manager, machine, auth.Object);
            var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, "requester@example.test")], "Test"));

            // the button is shown; pressing it names the missing requests instead of submitting
            Assert.Contains(await evaluator.EvaluateAsync(project.ID, user), a => a.Trigger == ProjectMachine.ProjectTriggers.BeginReview);
            Assert.False(await evaluator.CanExecuteStatusTransitionAsync(project.ID, user, ProjectMachine.ProjectTriggers.BeginReview));
        }

        [Fact]
        public async Task AssignedCoordinator_GetsOnlyTheTransitionsOfHisPermissions()
        {
            await using var context = new PAPContext(new DbContextOptionsBuilder<PAPContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options, null!);
            var project = new Project
            {
                PublicID = "review-1", Name = "Review", Tenant = "tenant", Status = ProjectStatus.Review,
                Requester = new Person("requester", "requester@example.test") { FirstName = "Test", LastName = "Requester" },
                PrimaryCoordinator = new Person("first", "first@example.test") { FirstName = "First", LastName = "Coordinator" },
                SecondaryCoordinator = new Person("second", "second@example.test") { FirstName = "Second", LastName = "Coordinator" },
                DataRequests = [new DataRequest { DataDescription = "Requested data", Status = RequestStatus.Requested }]
            };
            context.Projects.Add(project);
            await context.SaveChangesAsync();

            // one permission per trigger (F06): this coordinator may only return the request for changes
            var auth = new Mock<IAuthorizationService>();
            auth.Setup(x => x.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<object>(), It.IsAny<IEnumerable<IAuthorizationRequirement>>()))
                .ReturnsAsync((ClaimsPrincipal _, object _, IEnumerable<IAuthorizationRequirement> requirements) =>
                    requirements.OfType<PermissionRequirement>().Any(r => r.Permission == PAPPermissions.Projects.RequestChanges)
                        ? AuthorizationResult.Success() : AuthorizationResult.Failed());
            var manager = new ProjectManager(new ProjectStore(context));
            var machine = new ProjectMachine(manager, null!, null!, null!, null!, null!, null!, null!);
            var evaluator = new ProjectActionEvaluator(manager, machine, auth.Object);
            var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, "first@example.test")], "Test"));

            var triggers = (await evaluator.EvaluateAsync(project.ID, user))
                .Where(a => a.Type == ProjectActionType.StatusTransition).Select(a => a.Trigger).ToList();

            Assert.Equal([ProjectMachine.ProjectTriggers.ChangedNeeded], triggers);
        }

        [Theory]
        [InlineData("Biobank", "none", false)]
        [InlineData("Biobank", "data", true)]
        [InlineData("Biobank", "material", true)]
        [InlineData("Biobank", "material-list", true)]
        // a mixed request needs a data request and a material or material list request
        [InlineData("BiobankDIZ", "data", false)]
        [InlineData("BiobankDIZ", "material", false)]
        [InlineData("BiobankDIZ", "data+material", true)]
        [InlineData("BiobankDIZ", "data+material-list", true)]
        public async Task Draft_CanOnlyBeSubmittedWithTheRequiredRequests(string tenantName, string requestTypes, bool expected)
        {
            await using var context = new PAPContext(new DbContextOptionsBuilder<PAPContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options, null!);
            var requester = new Person("requester", "requester@example.test")
            {
                FirstName = "Test", LastName = "Requester"
            };
            var project = new Project
            {
                PublicID = "draft-1", Name = "Test", Tenant = "tenant", Status = ProjectStatus.Draft,
                Requester = requester
            };
            context.Projects.Add(project);
            foreach (var requestType in requestTypes.Split('+'))
            switch (requestType)
            {
                case "data":
                    project.DataRequests.Add(new DataRequest { DataDescription = "Requested data" });
                    break;
                case "material":
                    project.MaterialRequests.Add(new MaterialRequest
                    {
                        Material = new Material { Name = "Sample", Description = "Sample" }
                    });
                    break;
                case "material-list":
                    project.MaterialListRequests.Add(new MaterialListRequest
                    {
                        File = new PAPFile
                        {
                            FileName = "samples.csv", ContentType = "text/csv", Content = [1],
                            UploaderPerson = requester, Project = project
                        }
                    });
                    break;
            }
            await context.SaveChangesAsync();

            var identity = new IdentityContext(new DbContextOptionsBuilder<IdentityContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options, null!) { DisableTenantFilter = true };
            identity.Tenants.Add(new ApplicationTenant { Id = "tenant", Name = tenantName });
            await identity.SaveChangesAsync();

            var manager = new ProjectManager(new ProjectStore(context));
            var machine = new ProjectMachine(manager, null!, null!, null!, null!, new TenantManager(new TenantStore(identity)), null!, null!);
            Assert.True(machine.InitializeMachine(project.ID));
            Assert.Equal(expected, machine.IstriggerAllowed(ProjectMachine.ProjectTriggers.BeginReview));
            Assert.Equal(expected, machine.GetPermittedTriggers().Contains(ProjectMachine.ProjectTriggers.BeginReview));

            if (!expected)
            {
                await Assert.ThrowsAsync<InvalidOperationException>(() => machine.SetTriggerAsync(ProjectMachine.ProjectTriggers.BeginReview));
                Assert.Equal(ProjectStatus.Draft, project.Status);
            }
        }

        [Theory]
        // the follow-up needs new requests of the kinds of the initial request; completed requests do not count
        [InlineData("data", "", "SubmitFollowUpRequiresDataRequest")]
        [InlineData("data", "data", null)]
        [InlineData("data", "material", "SubmitFollowUpRequiresDataRequest")]
        [InlineData("material", "", "SubmitFollowUpRequiresMaterialRequest")]
        [InlineData("material", "material", null)]
        [InlineData("data+material", "", "SubmitFollowUpRequiresDataAndMaterialRequest")]
        [InlineData("data+material", "data", "SubmitFollowUpRequiresMaterialRequest")]
        [InlineData("data+material", "data+material", null)]
        public async Task ReopenedDraft_NeedsNewRequestsOfTheInitialKinds(string initial, string followUp, string? missing)
        {
            await using var context = new PAPContext(new DbContextOptionsBuilder<PAPContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options, null!);
            var requester = new Person("requester", "requester@example.test") { FirstName = "Test", LastName = "Requester" };
            var project = new Project
            {
                PublicID = "reopened-1", Name = "Test", Tenant = "tenant", Status = ProjectStatus.Draft, Requester = requester
            };
            project.Timeline.Add(new ProjectTimeline { Status = ProjectStatus.Completed, CreationDate = DateTimeOffset.UtcNow.AddDays(-2) });
            project.Timeline.Add(new ProjectTimeline { Status = ProjectStatus.Draft, CreationDate = DateTimeOffset.UtcNow.AddDays(-1) });
            if (initial.Contains("data"))
                project.DataRequests.Add(new DataRequest { DataDescription = "First round" });
            if (initial.Contains("material"))
                project.MaterialRequests.Add(new MaterialRequest { Material = new Material { Name = "Sample", Description = "Sample" } });
            context.Projects.Add(project);
            await context.SaveChangesAsync();

            // the context sets new requests to "requested"; the requests of the first round were completed since
            foreach (var request in project.DataRequests) request.Status = RequestStatus.Completed;
            foreach (var request in project.MaterialRequests) request.Status = RequestStatus.Completed;
            if (followUp.Contains("data"))
                project.DataRequests.Add(new DataRequest { DataDescription = "Follow-up" });
            if (followUp.Contains("material"))
                project.MaterialRequests.Add(new MaterialRequest { Material = new Material { Name = "Sample 2", Description = "Sample" } });
            await context.SaveChangesAsync();

            var identity = new IdentityContext(new DbContextOptionsBuilder<IdentityContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options, null!) { DisableTenantFilter = true };
            identity.Tenants.Add(new ApplicationTenant { Id = "tenant", Name = "BiobankDIZ" });
            await identity.SaveChangesAsync();

            var machine = new ProjectMachine(new ProjectManager(new ProjectStore(context)), null!, null!, null!, null!,
                new TenantManager(new TenantStore(identity)), null!, null!);
            Assert.True(machine.InitializeMachine(project.ID));
            Assert.Equal(missing, machine.MissingRequestsMessageKey());
            Assert.Equal(missing is null, machine.IstriggerAllowed(ProjectMachine.ProjectTriggers.BeginReview));
        }
    }
}
