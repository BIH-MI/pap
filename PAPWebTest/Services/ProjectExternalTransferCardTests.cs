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
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Controllers;
using PAP.Web.Models.GitLab;
using PAP.Web.Models.ViewModels.Project;
using PAP.Web.Services.ExternalDataService;
using PAP.Web.Shared.Projects;

namespace PAP.Web.Test.Services
{
    public partial class ProjectExternalTransferTests
    {
        private static ClaimsPrincipal User(string email) =>
            new(new ClaimsIdentity([new Claim(ClaimTypes.Name, email)], "Test"));

        private ProjectExternalCardService CreateCards(bool permitted = true, ExternalIntegrationAvailability? availability = null)
        {
            var authorization = new Mock<IAuthorizationService>();
            authorization.Setup(x => x.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<object>(), It.IsAny<IEnumerable<IAuthorizationRequirement>>()))
                .ReturnsAsync(permitted ? AuthorizationResult.Success() : AuthorizationResult.Failed());
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
                { ["Hashing:Salt"] = Convert.ToBase64String([1, 2, 3]) }).Build();
            redcap.As<IExternalRecordLookup>().Setup(x => x.RecordExistsAsync(It.IsAny<string>())).ReturnsAsync(() => recordExists);
            gitlab.As<IExternalMasterIssueLookup>().Setup(x => x.FindMasterIssueAsync(It.IsAny<string>()))
                .ReturnsAsync(new GitLabIssue { Iid = 42, WebUrl = "https://gitlab.example.test/project/issues/42" });
            project.PrimaryCoordinator = project.SecondaryCoordinator = new Person("coord", "coord@example.test")
                { FirstName = "Coordinator", LastName = "Test" };
            return new(projects, requests, tenants, new IntHasher(configuration), authorization.Object, redcap.Object, gitlab.Object,
                availability ?? new ExternalIntegrationAvailability(true, true),
                NullLogger<ProjectExternalCardService>.Instance);
        }

        private ProjectController CreateController(ClaimsPrincipal user) =>
            new(null!, projects, mapper.Object, null!, null!, null!, null!, NullLogger<ProjectController>.Instance)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = user } }
            };

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Cards_InitialLoadChecksRedCapOnlyOnce(bool exists)
        {
            var cards = CreateCards();
            recordExists = exists;

            var result = await cards.GetCardsAsync(project.ID, User("coord@example.test"));

            Assert.Equal(2, result.Count);
            redcap.As<IExternalRecordLookup>().Verify(x => x.RecordExistsAsync(It.IsAny<string>()), Times.Once);
            gitlab.As<IExternalMasterIssueLookup>().Verify(x => x.FindMasterIssueAsync(It.IsAny<string>()),
                exists ? Times.Once() : Times.Never());
        }

        [Fact]
        public async Task Cards_InitialLoadDoesNotRetryFailedRedCapLookupForGitLab()
        {
            var cards = CreateCards();
            redcap.As<IExternalRecordLookup>().Setup(x => x.RecordExistsAsync(It.IsAny<string>()))
                .ThrowsAsync(new HttpRequestException());

            var result = await cards.GetCardsAsync(project.ID, User("coord@example.test"));

            Assert.Equal(2, result.Count);
            Assert.All(result, card => Assert.True(card.StatusUnavailable));
            redcap.As<IExternalRecordLookup>().Verify(x => x.RecordExistsAsync(It.IsAny<string>()), Times.Once);
            gitlab.As<IExternalMasterIssueLookup>().Verify(x => x.FindMasterIssueAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Cards_DeferredEndpointDoesNotQueryExternalServicesUntilRendered()
        {
            var cards = CreateCards();
            var controller = CreateController(User("coord@example.test"));

            var result = Assert.IsType<ViewComponentResult>(await controller.ExternalProjectCards(project.ID, cards));

            Assert.Equal("ProjectExternalCards", result.ViewComponentName);
            redcap.As<IExternalRecordLookup>().Verify(x => x.RecordExistsAsync(It.IsAny<string>()), Times.Never);
            gitlab.As<IExternalMasterIssueLookup>().Verify(x => x.FindMasterIssueAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Cards_DeferredEndpointRejectsUnrelatedUsers()
        {
            var cards = CreateCards();
            var controller = CreateController(User("outsider@example.test"));

            Assert.IsType<ForbidResult>(await controller.ExternalProjectCards(project.ID, cards));
            redcap.As<IExternalRecordLookup>().Verify(x => x.RecordExistsAsync(It.IsAny<string>()), Times.Never);
        }

        [Theory]
        [InlineData(false, false)]
        [InlineData(false, true)]
        [InlineData(true, false)]
        public async Task Cards_DisabledIntegrationsDoNotLookUpExternalProjects(bool redCapEnabled, bool gitLabEnabled)
        {
            var cards = CreateCards(availability: new ExternalIntegrationAvailability(redCapEnabled, gitLabEnabled));
            var user = User("coord@example.test");

            Assert.Equal(redCapEnabled, (await cards.GetAsync(project.ID, ProjectTransferTarget.RedCap, user)) is not null);
            Assert.Null(await cards.GetAsync(project.ID, ProjectTransferTarget.GitLab, user));
            redcap.As<IExternalRecordLookup>().Verify(x => x.RecordExistsAsync(It.IsAny<string>()),
                redCapEnabled ? Times.Once() : Times.Never());
            gitlab.As<IExternalMasterIssueLookup>().Verify(x => x.FindMasterIssueAsync(It.IsAny<string>()), Times.Never);
        }

        [Theory]
        [InlineData(ProjectTransferTarget.RedCap, false, true)]
        [InlineData(ProjectTransferTarget.GitLab, true, false)]
        [InlineData(ProjectTransferTarget.GitLab, false, true)]
        public async Task Ajax_DisabledIntegrationCannotBeRetriedOrRefreshed(
            ProjectTransferTarget target, bool redCapEnabled, bool gitLabEnabled)
        {
            var cards = CreateCards(availability: new ExternalIntegrationAvailability(redCapEnabled, gitLabEnabled));
            var controller = CreateController(User("coord@example.test"));

            Assert.IsType<NotFoundResult>(await controller.ExternalProjectCard(project.ID, target, cards));
            Assert.IsType<NotFoundResult>(await controller.RetryExternalTransfer(project.ID, target, service, cards));
            redcap.Verify(x => x.CreateProjectAsync(It.IsAny<PAP.Web.Models.RedCap.ProjectRecord>()), Times.Never);
            gitlab.As<IExternalCommentService>().Verify(x => x.AddCommentAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Cards_RequesterSeesLinksButCannotRetry()
        {
            var cards = CreateCards();
            recordExists = true;
            var card = await cards.GetAsync(project.ID, ProjectTransferTarget.RedCap, User(project.Requester.Email));
            Assert.NotNull(card);
            Assert.True(card.Visible);
            Assert.NotNull(card.ProjectUrl);
            Assert.NotNull(card.ServiceRequestUrl);
            Assert.False(card.CanManage);
            Assert.False(card.CanRetry);
        }

        [Fact]
        public async Task Cards_CoordinatorSeesRetryOnlyWhileRedCapRecordIsMissing()
        {
            var cards = CreateCards();
            var user = User("coord@example.test");
            var missing = await cards.GetAsync(project.ID, ProjectTransferTarget.RedCap, user);
            Assert.True(missing!.CanRetry);
            Assert.Null(missing.ProjectUrl);
            recordExists = true;
            var existing = await cards.GetAsync(project.ID, ProjectTransferTarget.RedCap, user);
            Assert.False(existing!.CanRetry);
            Assert.False(existing.CanRefresh);
            Assert.True(existing.Visible);
            Assert.NotNull(existing.ProjectUrl);
        }

        [Fact]
        public async Task Cards_ExternalProjectCoordinatorCanSeeRedCapTransfer()
        {
            var cards = CreateCards();
            project.Requester.PrincipalType = PrincipalType.ServicePrincipal;
            project.Status = ProjectStatus.Review;

            var card = await cards.GetAsync(project.ID, ProjectTransferTarget.RedCap, User("coord@example.test"));

            Assert.NotNull(card);
            Assert.True(card.CanRetry);
            Assert.True(card.ManualRedCapTransfer);
        }

        [Fact]
        public async Task Cards_ExternalDraftCannotTransferToRedCap()
        {
            var cards = CreateCards();
            project.Requester.PrincipalType = PrincipalType.ServicePrincipal;
            // returned for correction after the submission
            project.Timeline.Add(new ProjectTimeline { Status = ProjectStatus.Review, CreationDate = DateTimeOffset.UtcNow });
            project.Status = ProjectStatus.Draft;
            var card = await cards.GetAsync(project.ID, ProjectTransferTarget.RedCap, User("coord@example.test"));
            Assert.False(card!.CanRetry);
        }

        [Fact]
        public async Task Cards_AreNotShownBeforeTheFirstSubmission()
        {
            var cards = CreateCards();
            project.Status = ProjectStatus.Draft;
            project.Timeline.Clear();

            Assert.Empty(await cards.GetCardsAsync(project.ID, User("coord@example.test")));
            redcap.As<IExternalRecordLookup>().Verify(x => x.RecordExistsAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Cards_ReturnedDraftShowsNoGitLabCard()
        {
            var cards = CreateCards();
            project.Requester.PrincipalType = PrincipalType.ServicePrincipal;
            // returned for correction after the submission; the master issue exists
            project.Timeline.Add(new ProjectTimeline { Status = ProjectStatus.Review, CreationDate = DateTimeOffset.UtcNow });
            project.Status = ProjectStatus.Draft;
            recordExists = true;
            var user = User("coord@example.test");

            Assert.Null(await cards.GetAsync(project.ID, ProjectTransferTarget.GitLab, user));
            Assert.DoesNotContain(await cards.GetCardsAsync(project.ID, user), card => card.Target == ProjectTransferTarget.GitLab);
            gitlab.As<IExternalMasterIssueLookup>().Verify(x => x.FindMasterIssueAsync(It.IsAny<string>()), Times.Never);
        }

        [Theory]
        [InlineData(ProjectStatus.Review)]
        [InlineData(ProjectStatus.InCommittee)]
        [InlineData(ProjectStatus.Rejected)]
        [InlineData(ProjectStatus.Approved)]
        [InlineData(ProjectStatus.Completed)]
        [InlineData(ProjectStatus.Closed)]
        public async Task Cards_GitLabCardIsShownFromTheSubmissionOn(ProjectStatus status)
        {
            var cards = CreateCards();
            project.Status = status;
            recordExists = true;

            var card = await cards.GetAsync(project.ID, ProjectTransferTarget.GitLab, User("coord@example.test"));

            Assert.True(card!.Visible);
            Assert.NotNull(card.ProjectUrl);
        }

        [Fact]
        public async Task Cards_GitLabLinkRemainsVisibleBeforeApproval_WithoutCommentRetry()
        {
            var cards = CreateCards();
            project.Status = ProjectStatus.Review;
            recordExists = true;
            var card = await cards.GetAsync(project.ID, ProjectTransferTarget.GitLab, User("coord@example.test"));
            Assert.True(card!.Visible);
            Assert.NotNull(card.ProjectUrl);
            Assert.False(card.CanRetry);
        }

        [Fact]
        public async Task AjaxRetry_ExternalProjectCanTransferDuringReview()
        {
            var cards = CreateCards();
            project.Requester.PrincipalType = PrincipalType.ServicePrincipal;
            project.Status = ProjectStatus.Review;
            mapper.Setup(x => x.Map<PAP.Web.Models.RedCap.ProjectRecord>(It.IsAny<object>())).Returns(new PAP.Web.Models.RedCap.ProjectRecord
            {
                record_id = "hash", title = "Test", akronym = "test", short_desc = "Test description",
                contact_email = "coord@example.test", contact2_email = "coord@example.test", contact_pi_email = "coord@example.test",
                org_other = "", legal_basis_other = "", financing_other = "", scope_other = "", type_other = "", data_categories_other = ""
            });
            var controller = CreateController(User("coord@example.test"));
            var response = Assert.IsType<PartialViewResult>(await controller.RetryExternalTransfer(project.ID, ProjectTransferTarget.RedCap, service, cards));
            var card = Assert.IsType<ExternalProjectCardViewModel>(response.Model);
            Assert.Equal(ProjectTransferOutcome.Transferred, card.Outcome);
            Assert.False(card.CanRetry);
        }

        [Fact]
        public async Task Cards_ExistingGitLabIssueShowsLinkAndRetryUntilLatestCommentExists()
        {
            var cards = CreateCards();
            recordExists = true;
            var user = User("coord@example.test");
            var pending = await cards.GetAsync(project.ID, ProjectTransferTarget.GitLab, user);
            Assert.NotNull(pending!.ProjectUrl);
            Assert.False(pending.GitLabUnavailable);
            Assert.True(pending.CanRetry);
            gitlab.As<IExternalCommentService>().Verify(x => x.HasCommentAsync("42",
                $"<!-- pap-datarequest:{pending.RecordId}:20 -->"), Times.Once);

            gitlab.As<IExternalCommentService>().Setup(x => x.HasCommentAsync("42", It.IsAny<string>())).ReturnsAsync(true);
            var complete = await cards.GetAsync(project.ID, ProjectTransferTarget.GitLab, user);
            Assert.NotNull(complete!.ProjectUrl);
            Assert.False(complete.CanRetry);
        }

        [Fact]
        public async Task Cards_FirstRequestNeverOffersGitLabRetry()
        {
            var cards = CreateCards();
            recordExists = true;
            context.Set<DataRequest>().Remove(project.DataRequests.Single(r => r.ID == 20));
            await context.SaveChangesAsync();
            var card = await cards.GetAsync(project.ID, ProjectTransferTarget.GitLab, User("coord@example.test"));
            Assert.NotNull(card!.ProjectUrl);
            Assert.False(card.CanRetry);
            gitlab.As<IExternalCommentService>().Verify(x => x.HasCommentAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Theory]
        [InlineData("outsider@example.test", true)]
        [InlineData("coord@example.test", false)]
        public async Task Cards_RequireOwnershipOrCoordinatorPermission(string email, bool permitted)
        {
            var cards = CreateCards(permitted);
            Assert.Null(await cards.GetAsync(project.ID, ProjectTransferTarget.RedCap, User(email)));
            redcap.As<IExternalRecordLookup>().Verify(x => x.RecordExistsAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Cards_LookupFailureIsUnknownRatherThanMissing()
        {
            var cards = CreateCards();
            redcap.As<IExternalRecordLookup>().Setup(x => x.RecordExistsAsync(It.IsAny<string>())).ThrowsAsync(new HttpRequestException());
            var card = await cards.GetAsync(project.ID, ProjectTransferTarget.RedCap, User("coord@example.test"));
            Assert.True(card!.StatusUnavailable);
            Assert.Null(card.Transferred);
            Assert.False(card.CanRetry);
            Assert.True(card.CanRefresh);
        }

        [Fact]
        public async Task Cards_LinkFailureDoesNotOfferAnotherImport()
        {
            var cards = CreateCards();
            recordExists = true;
            redcap.As<IExternalSurveyLinks>().Setup(x => x.GetSurveyLinkAsync(It.IsAny<string>(), "neues_projekt"))
                .ThrowsAsync(new HttpRequestException());
            var card = await cards.GetAsync(project.ID, ProjectTransferTarget.RedCap, User("coord@example.test"));
            Assert.True(card!.LinksUnavailable);
            Assert.False(card.StatusUnavailable);
            Assert.True(card.Transferred);
            Assert.False(card.CanRetry);
            Assert.NotNull(card.ServiceRequestUrl);
            Assert.False(card.CanRefresh);
            Assert.True(card.Visible);
        }

        [Fact]
        public async Task Cards_ConfirmedWriteRemainsCompleteIfStatusRefreshFails()
        {
            var cards = CreateCards();
            redcap.As<IExternalRecordLookup>().Setup(x => x.RecordExistsAsync(It.IsAny<string>())).ThrowsAsync(new HttpRequestException());
            var card = await cards.GetAsync(project.ID, ProjectTransferTarget.RedCap, User("coord@example.test"), ProjectTransferOutcome.Transferred);
            Assert.True(card!.StatusUnavailable);
            Assert.True(card.Transferred);
            Assert.False(card.CanRetry);
            Assert.False(card.CanRefresh);
            Assert.NotNull(card.ProjectUrl);
        }

        [Theory]
        [InlineData("requester@example.test", true)]
        [InlineData("outsider@example.test", true)]
        [InlineData("coord@example.test", false)]
        public async Task AjaxRetry_RejectsUsersWithoutCoordinatorPermission(string email, bool permitted)
        {
            var cards = CreateCards(permitted);
            var controller = CreateController(User(email));
            Assert.IsType<ForbidResult>(await controller.RetryExternalTransfer(project.ID, ProjectTransferTarget.RedCap, service, cards));
            Assert.False(recordExists);
        }

        [Fact]
        public async Task AjaxRetry_ReturnsUpdatedCardWithLinks()
        {
            var cards = CreateCards();
            var controller = CreateController(User("coord@example.test"));
            var response = Assert.IsType<PartialViewResult>(await controller.RetryExternalTransfer(project.ID, ProjectTransferTarget.RedCap, service, cards));
            var card = Assert.IsType<ExternalProjectCardViewModel>(response.Model);
            Assert.Equal(ProjectTransferOutcome.Transferred, card.Outcome);
            Assert.NotNull(card.ProjectUrl);
            Assert.False(card.CanRetry);
            Assert.Equal(ProjectStatus.Approved, project.Status);
        }

        [Fact]
        public async Task AjaxRetry_FailureIsReportedAndCanBeRetried()
        {
            var cards = CreateCards();
            redcap.Setup(x => x.CreateProjectAsync(It.IsAny<PAP.Web.Models.RedCap.ProjectRecord>())).ThrowsAsync(new HttpRequestException());
            var controller = CreateController(User("coord@example.test"));
            var response = Assert.IsType<PartialViewResult>(await controller.RetryExternalTransfer(project.ID, ProjectTransferTarget.RedCap, service, cards));
            var card = Assert.IsType<ExternalProjectCardViewModel>(response.Model);
            Assert.Equal(ProjectTransferOutcome.Failed, card.Outcome);
            Assert.True(card.CanRetry);
            Assert.Equal(ProjectStatus.Approved, project.Status);
        }

        [Fact]
        public async Task AjaxRefresh_IsReadOnlyAndChecksAccess()
        {
            var cards = CreateCards();
            var outsider = CreateController(User("outsider@example.test"));
            Assert.IsType<ForbidResult>(await outsider.ExternalProjectCard(project.ID, ProjectTransferTarget.RedCap, cards));
            var coordinator = CreateController(User("coord@example.test"));
            Assert.IsType<PartialViewResult>(await coordinator.ExternalProjectCard(project.ID, ProjectTransferTarget.RedCap, cards));
            redcap.Verify(x => x.CreateProjectAsync(It.IsAny<PAP.Web.Models.RedCap.ProjectRecord>()), Times.Never);
        }

        [Fact]
        public async Task AjaxRetry_PartialFileFailureReportsManualActionInsteadOfRetryingImport()
        {
            var cards = CreateCards();
            project.Files.Add(new() { FileName = "ethics.pdf", Content = [1], FileType = PAP.Domain.Models.PAP.Files.FileType.EthicsCommittee });
            redcap.As<IExternalFileUploadService>().Setup(x => x.UploadFileAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<string>()))
                .ReturnsAsync(false);
            var controller = CreateController(User("coord@example.test"));
            var response = Assert.IsType<PartialViewResult>(await controller.RetryExternalTransfer(project.ID, ProjectTransferTarget.RedCap, service, cards));
            var card = Assert.IsType<ExternalProjectCardViewModel>(response.Model);
            Assert.Equal(ProjectTransferOutcome.FilesIncomplete, card.Outcome);
            Assert.False(card.CanRetry);
            Assert.NotNull(card.ProjectUrl);
        }

        [Fact]
        public async Task AjaxRetry_RejectsDraftProjectAndInvalidTarget()
        {
            var cards = CreateCards();
            var controller = CreateController(User("coord@example.test"));
            Assert.IsType<BadRequestResult>(await controller.RetryExternalTransfer(project.ID, (ProjectTransferTarget)99, service, cards));
            project.Status = ProjectStatus.Draft;
            Assert.IsType<BadRequestResult>(await controller.RetryExternalTransfer(project.ID, ProjectTransferTarget.RedCap, service, cards));
            Assert.False(recordExists);
        }

        [Theory]
        [InlineData(PAP.Web.Shared.Tenant.TenantManager.TENANT_DIZ)]
        [InlineData(PAP.Web.Shared.Tenant.TenantManager.TENANT_BIODIZ)]
        public async Task Cards_GitLabWaitsForRedCapAndWorker_ForBothDataTenants(string tenantName)
        {
            var cards = CreateCards();
            identity.Set<PAP.Domain.Models.Identity.ApplicationTenant>().Single().Name = tenantName;
            await identity.SaveChangesAsync();
            var user = User("coord@example.test");

            var redcapCard = await cards.GetAsync(project.ID, ProjectTransferTarget.RedCap, user);
            Assert.True(redcapCard!.CanRetry);
            var beforeRedCap = await cards.GetAsync(project.ID, ProjectTransferTarget.GitLab, user);
            Assert.True(beforeRedCap!.Visible);
            Assert.True(beforeRedCap.GitLabUnavailable);
            Assert.Null(beforeRedCap.ProjectUrl);
            Assert.False(beforeRedCap.CanRetry);
            Assert.False(beforeRedCap.CanRefresh);
            gitlab.As<IExternalMasterIssueLookup>().Verify(x => x.FindMasterIssueAsync(It.IsAny<string>()), Times.Never);

            recordExists = true;
            gitlab.As<IExternalMasterIssueLookup>().Setup(x => x.FindMasterIssueAsync(It.IsAny<string>()))
                .ReturnsAsync((GitLabIssue?)null);
            var waitingForWorker = await cards.GetAsync(project.ID, ProjectTransferTarget.GitLab, user);
            Assert.True(waitingForWorker!.Visible);
            Assert.True(waitingForWorker.PrerequisiteSatisfied);
            Assert.True(waitingForWorker.GitLabUnavailable);
            Assert.Null(waitingForWorker.ProjectUrl);
            Assert.False(waitingForWorker.CanRetry);
            Assert.False(waitingForWorker.CanRefresh);

            gitlab.As<IExternalMasterIssueLookup>().Setup(x => x.FindMasterIssueAsync(It.IsAny<string>()))
                .ReturnsAsync(new GitLabIssue { Iid = 42, WebUrl = "https://gitlab.example.test/issues/42" });
            var ready = await cards.GetAsync(project.ID, ProjectTransferTarget.GitLab, user);
            Assert.True(ready!.Visible);
            Assert.False(ready.GitLabUnavailable);
            Assert.NotNull(ready.ProjectUrl);
            Assert.True(ready.CanRetry);
        }

        [Fact]
        public async Task Cards_GitLabIsInactiveWhenRedCapExistenceCannotBeConfirmed()
        {
            var cards = CreateCards();
            redcap.As<IExternalRecordLookup>().Setup(x => x.RecordExistsAsync(It.IsAny<string>()))
                .ThrowsAsync(new HttpRequestException());
            var card = await cards.GetAsync(project.ID, ProjectTransferTarget.GitLab, User("coord@example.test"));
            Assert.True(card!.Visible);
            Assert.True(card.GitLabUnavailable);
            Assert.True(card.StatusUnavailable);
            Assert.False(card.CanRetry);
            Assert.False(card.CanRefresh);
            gitlab.As<IExternalMasterIssueLookup>().Verify(x => x.FindMasterIssueAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Cards_GitLabIsInactiveWhenIssueLookupFails()
        {
            var cards = CreateCards();
            recordExists = true;
            gitlab.As<IExternalMasterIssueLookup>().Setup(x => x.FindMasterIssueAsync(It.IsAny<string>()))
                .ThrowsAsync(new HttpRequestException());

            var card = await cards.GetAsync(project.ID, ProjectTransferTarget.GitLab, User("coord@example.test"));

            Assert.True(card!.Visible);
            Assert.True(card.PrerequisiteSatisfied);
            Assert.True(card.GitLabUnavailable);
            Assert.True(card.StatusUnavailable);
            Assert.Null(card.ProjectUrl);
            Assert.False(card.CanRetry);
            Assert.False(card.CanRefresh);
        }

        [Fact]
        public async Task Cards_GitLabDoesNotOfferActionsWhenCommentLookupFails()
        {
            var cards = CreateCards();
            recordExists = true;
            gitlab.As<IExternalCommentService>().Setup(x => x.HasCommentAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ThrowsAsync(new HttpRequestException());

            var card = await cards.GetAsync(project.ID, ProjectTransferTarget.GitLab, User("coord@example.test"));

            Assert.True(card!.GitLabUnavailable);
            Assert.True(card.StatusUnavailable);
            Assert.False(card.CanRetry);
            Assert.False(card.CanRefresh);
        }
    }
}
