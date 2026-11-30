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

using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Models.GitLab;
using PAP.Web.Models.Mappers;
using PAP.Web.Models.RedCap;
using PAP.Web.Services.EmailService;
using PAP.Web.Services.ExternalDataService;
using PAP.Web.Services.Ldap;
using PAP.Web.Shared.Projects;
using PAP.Web.Shared.Requests;
using PAP.Web.Shared.Tenant;
using PAP.Web.Test.Shared.Permission;

namespace PAP.Web.Test.Services
{
    public partial class ProjectExternalTransferTests : IDisposable
    {
        private readonly PAPContext context = new(new DbContextOptionsBuilder<PAPContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options, new MyAccessor());
        private readonly IdentityContext identity = new(new DbContextOptionsBuilder<IdentityContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options, new MyAccessor());
        private readonly Mock<IExternalService<ProjectRecord, ProjectRecord, ProjectRecord>> redcap = new();
        private readonly Mock<IExternalService<ProjectTemplate, UpdateIssueModel, GitLabIssue>> gitlab = new();
        private static readonly IntHasher Hasher = new(new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string, string?> { ["Hashing:Salt"] = Convert.ToBase64String([1, 2, 3]) }).Build());
        private readonly Mock<DataRequestExportMapper> mapper = new(Hasher);
        private readonly Mock<ILdapService> ldap = new();
        private readonly Project project;
        private readonly ProjectManager projects;
        private readonly RequestManager requests;
        private readonly TenantManager tenants;
        private readonly ProjectExternalTransferService service;
        private readonly HashSet<string> comments = [];
        private bool recordExists;

        public ProjectExternalTransferTests()
        {
            context.DisableTenantFilter = true;
            identity.DisableTenantFilter = true;
            identity.Set<ApplicationTenant>().Add(new() { Id = "Test", Name = TenantManager.TENANT_DIZ });
            identity.SaveChanges(acceptAllChangesOnSuccess: true);
            var person = new Person("requester", "requester@example.test") { FirstName = "Test", LastName = "User" };
            project = new Project
            {
                Tenant = "Test", Name = "Test", PublicID = "Test-1", Status = ProjectStatus.Approved,
                Requester = person, RequesterIsPI = true, PrimaryCoordinator = person, SecondaryCoordinator = person,
                DataRequests = [new() { ID = 10, DataDescription = "Old", Status = RequestStatus.Completed }, new() { ID = 20, DataDescription = "Latest", Status = RequestStatus.Requested }]
            };
            context.Projects.Add(project);
            context.SaveChanges();
            projects = new(new ProjectStore(context));
            requests = new(new RequestStore(context));
            tenants = new(new TenantStore(identity));

            redcap.As<IExternalRecordLookup>().Setup(x => x.RecordExistsAsync("hash")).ReturnsAsync(() => recordExists);
            redcap.As<IExternalSurveyLinks>().Setup(x => x.GetSurveyLinkAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync("https://redcap.example.test/survey");
            redcap.As<IExternalFileUploadService>().Setup(x => x.UploadFileAsync("hash", It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<string>()))
                .ReturnsAsync(true);
            redcap.Setup(x => x.CreateProjectAsync(It.IsAny<ProjectRecord>()))
                .Callback(() => recordExists = true)
                .ReturnsAsync(new ExternalProjectResult<ProjectRecord> { Success = true, ExternalId = "hash" });
            gitlab.As<IExternalMasterIssueLookup>().Setup(x => x.FindMasterIssueAsync("hash")).ReturnsAsync(new GitLabIssue { Iid = 42 });
            gitlab.As<IExternalCommentService>().Setup(x => x.HasCommentAsync("42", It.IsAny<string>()))
                .ReturnsAsync((string _, string marker) => comments.Any(c => c.Contains(marker, StringComparison.Ordinal)));
            gitlab.As<IExternalCommentService>().Setup(x => x.AddCommentAsync("42", It.IsAny<string>()))
                .Callback((string _, string body) => comments.Add(body)).ReturnsAsync(true);
            mapper.Setup(x => x.ToProjectTemplate(It.IsAny<DataRequest>())).Returns(new ProjectTemplate { RecordId = "hash" });
            mapper.Setup(x => x.ToProjectRecord(It.IsAny<DataRequest>())).Returns(new ProjectRecord
            {
                record_id = "hash", title = "Test", akronym = "test", short_desc = "Test description",
                contact_pi_email = "pi@example.test", contact_email = "requester@example.test", org_other = "",
                legal_basis_other = "", financing_other = "", scope_other = "", type_other = "", data_categories_other = ""
            });
            ldap.Setup(x => x.IsEmailFromAllowedDomain(It.IsAny<string>())).Returns(true);
            service = new(projects, requests, tenants, mapper.Object, redcap.Object, gitlab.Object, ldap.Object,
                new ExternalIntegrationAvailability(true, true),
                NullLogger<ProjectExternalTransferService>.Instance);
        }

        [Theory]
        [InlineData(false, false)]
        [InlineData(false, true)]
        [InlineData(true, false)]
        public async Task DisabledIntegrations_AreSkippedWithoutCallingExternalServices(bool redCapEnabled, bool gitLabEnabled)
        {
            var transfers = new ProjectExternalTransferService(projects, requests, tenants,
                mapper.Object, redcap.Object, gitlab.Object, ldap.Object,
                new ExternalIntegrationAvailability(redCapEnabled, gitLabEnabled),
                NullLogger<ProjectExternalTransferService>.Instance);

            if (!redCapEnabled)
                Assert.Equal(ProjectTransferOutcome.NotApplicable,
                    await transfers.TransferAsync(project.ID, ProjectTransferTarget.RedCap));
            Assert.Equal(ProjectTransferOutcome.NotApplicable,
                await transfers.TransferAsync(project.ID, ProjectTransferTarget.GitLab));
            redcap.As<IExternalRecordLookup>().Verify(x => x.RecordExistsAsync(It.IsAny<string>()), Times.Never);
            gitlab.As<IExternalMasterIssueLookup>().Verify(x => x.FindMasterIssueAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task RepeatedTransfer_CreatesOneRecordAndOneCommentForLatestRequest()
        {
            await service.TransferAsync(project.ID, ProjectTransferTarget.RedCap);
            await service.TransferApprovedAsync(project.ID);
            await service.TransferAsync(project.ID, ProjectTransferTarget.RedCap);
            await service.TransferApprovedAsync(project.ID);
            redcap.Verify(x => x.CreateProjectAsync(It.IsAny<ProjectRecord>()), Times.Once);
            Assert.Contains("<!-- pap-datarequest:hash:20 -->", Assert.Single(comments));
            mapper.Verify(x => x.ToProjectTemplate(It.Is<DataRequest>(r => r.ID == 20)), Times.Exactly(2));
        }

        [Fact]
        public async Task NewDataRequest_ProducesNewCommentWithoutOverwritingRedCap()
        {
            await service.TransferAsync(project.ID, ProjectTransferTarget.RedCap);
            await service.TransferApprovedAsync(project.ID);
            context.Set<DataRequest>().Add(new() { ID = 30, Project = project, DataDescription = "Follow-up", Status = RequestStatus.Requested });
            await context.SaveChangesAsync();
            await service.TransferApprovedAsync(project.ID);
            Assert.Equal(2, comments.Count);
            Assert.Contains(comments, c => c.Contains("<!-- pap-datarequest:hash:30 -->"));
            redcap.Verify(x => x.CreateProjectAsync(It.IsAny<ProjectRecord>()), Times.Once);
        }

        [Fact]
        public async Task ExistingRedCapRecord_IsNotImportedAndFilesAreNotUploaded()
        {
            recordExists = true;
            await service.TransferAsync(project.ID, ProjectTransferTarget.RedCap);
            redcap.Verify(x => x.CreateProjectAsync(It.IsAny<ProjectRecord>()), Times.Never);
            redcap.As<IExternalFileUploadService>().Verify(x => x.UploadFileAsync(It.IsAny<string>(), It.IsAny<string>(),
                It.IsAny<byte[]>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task FailedRedCapLookup_DoesNotCreateRecordOrPreventGitLabTransfer()
        {
            redcap.As<IExternalRecordLookup>().Setup(x => x.RecordExistsAsync("hash")).ThrowsAsync(new HttpRequestException());
            await service.TransferApprovedAsync(project.ID);
            redcap.Verify(x => x.CreateProjectAsync(It.IsAny<ProjectRecord>()), Times.Never);
            Assert.Single(comments);
            Assert.Equal(ProjectStatus.Approved, project.Status);
        }

        [Fact]
        public async Task FailedCommentLookup_DoesNotPostComment()
        {
            gitlab.As<IExternalCommentService>().Setup(x => x.HasCommentAsync("42", It.IsAny<string>()))
                .ThrowsAsync(new HttpRequestException());
            await service.TransferApprovedAsync(project.ID);
            Assert.Empty(comments);
            Assert.False(recordExists);
            Assert.Equal(ProjectStatus.Approved, project.Status);
        }

        [Fact]
        public async Task PartialFileFailure_RetryDoesNotModifyExistingRecord()
        {
            project.Files.Add(new PAPFile { FileName = "ethics.pdf", Content = [1], FileType = FileType.EthicsCommittee });
            redcap.As<IExternalFileUploadService>().Setup(x => x.UploadFileAsync("hash", It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<string>()))
                .ThrowsAsync(new HttpRequestException());
            await service.TransferAsync(project.ID, ProjectTransferTarget.RedCap);
            await service.TransferApprovedAsync(project.ID);
            await service.TransferAsync(project.ID, ProjectTransferTarget.RedCap);
            await service.TransferApprovedAsync(project.ID);
            redcap.As<IExternalFileUploadService>().Verify(x => x.UploadFileAsync("hash", "ethics_clearance_upload2", It.IsAny<byte[]>(), "ethics.pdf"), Times.Once);
            Assert.Single(comments);
        }

        [Theory]
        [InlineData(ProjectStatus.Draft)]
        [InlineData(ProjectStatus.Review)]
        [InlineData(ProjectStatus.InCommittee)]
        [InlineData(ProjectStatus.Completed)]
        public async Task OtherStatuses_DoNotTransfer(ProjectStatus status)
        {
            project.Status = status;
            await service.TransferApprovedAsync(project.ID);
            mapper.Verify(x => x.ToProjectRecord(It.IsAny<DataRequest>()), Times.Never);
            mapper.Verify(x => x.ToProjectTemplate(It.IsAny<DataRequest>()), Times.Never);
        }

        [Fact]
        public async Task ServicePrincipal_TransfersOnlyManually()
        {
            project.Requester.PrincipalType = PrincipalType.ServicePrincipal;
            project.PetName = "Bad Name/2026";
            mapper.Setup(x => x.ToProjectRecord(It.IsAny<DataRequest>())).Returns(new ProjectRecord
            {
                record_id = "hash", title = "Test", akronym = "test", short_desc = "Test description",
                contact_email = "coord1@example.test", contact2_email = "coord2@example.test",
                org_other = "", legal_basis_other = "", financing_other = "", scope_other = "",
                type_other = "", data_categories_other = "", contact_pi_email = "coord1@example.test"
            });
            await service.TransferSubmittedAsync(project.ID);
            await service.TransferApprovedAsync(project.ID);
            Assert.False(recordExists);
            await service.TransferAsync(project.ID, ProjectTransferTarget.RedCap);
            Assert.True(recordExists);
            Assert.Single(comments);
            Assert.Equal("bad-name-2026", project.PetName);
            redcap.Verify(x => x.CreateProjectAsync(It.Is<ProjectRecord>(r => r.akronym == "bad-name-2026")), Times.Once);
        }

        [Theory]
        [InlineData("contact_email")]
        [InlineData("contact2_email")]
        [InlineData("contact_pi_email")]
        public async Task ServicePrincipal_RejectsDisallowedContactDomain(string field)
        {
            project.Requester.PrincipalType = PrincipalType.ServicePrincipal;
            var record = new ProjectRecord
            {
                record_id = "hash", title = "Test", akronym = "test", short_desc = "Test description",
                contact_email = "coord1@example.test", contact2_email = "coord2@example.test",
                contact_pi_email = "pi@example.test", org_other = "", legal_basis_other = "",
                financing_other = "", scope_other = "", type_other = "", data_categories_other = ""
            };
            mapper.Setup(x => x.ToProjectRecord(It.IsAny<DataRequest>())).Returns(record);
            ldap.Setup(x => x.IsEmailFromAllowedDomain(It.IsAny<string>())).Returns<string>(email => !email.EndsWith("@other.de"));
            if (field == "contact_email") record.contact_email = "coord1@other.de";
            if (field == "contact2_email") record.contact2_email = "coord2@other.de";
            if (field == "contact_pi_email") record.contact_pi_email = "pi@other.de";

            Assert.Equal(ProjectTransferOutcome.Failed, await service.TransferAsync(project.ID, ProjectTransferTarget.RedCap));
            redcap.Verify(x => x.CreateProjectAsync(It.IsAny<ProjectRecord>()), Times.Never);
        }

        [Fact]
        public void ServicePrincipal_MapsCoordinatorsAndOptionalPiToRedCap()
        {
            project.Requester.PrincipalType = PrincipalType.ServicePrincipal;
            project.PrimaryCoordinator = new Person("coord1", "coord1@example.test") { FirstName = "Primary", LastName = "Coordinator" };
            project.SecondaryCoordinator = new Person("coord2", "coord2@example.test") { FirstName = "Secondary", LastName = "Coordinator" };
            project.SuperiorEmail = "pi@example.test";
            project.Superior = "Research Lead";
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
                { ["Hashing:Salt"] = Convert.ToBase64String([1, 2, 3]) }).Build();
            var exportMapper = new DataRequestExportMapper(new IntHasher(configuration));

            var record = exportMapper.ToProjectRecord(project.DataRequests.First());
            Assert.Equal("coord1@example.test", record.contact_email);
            Assert.Equal("Primary Coordinator", record.contact);
            Assert.Equal("coord2@example.test", record.contact2_email);
            Assert.Equal("Secondary Coordinator", record.contact2);
            Assert.Equal("pi@example.test", record.contact_pi_email);
            Assert.Equal("Research Lead", record.contact_pi);

            project.SuperiorEmail = null;
            record = exportMapper.ToProjectRecord(project.DataRequests.First());
            Assert.Equal("coord1@example.test", record.contact_pi_email);
            Assert.Equal("Primary Coordinator", record.contact_pi);

            project.Superior = null;
            record = exportMapper.ToProjectRecord(project.DataRequests.First());
            Assert.Equal("coord1@example.test", record.contact_pi_email);
            Assert.Equal("Primary Coordinator", record.contact_pi);

            project.SuperiorEmail = "pi@example.test";
            record = exportMapper.ToProjectRecord(project.DataRequests.First());
            Assert.Equal("coord1@example.test", record.contact_pi_email);
            Assert.Equal("Primary Coordinator", record.contact_pi);
        }

        [Theory]
        [InlineData(255, false)]
        [InlineData(256, false)]
        [InlineData(0, true)]
        [InlineData(0, false)]
        public void DescriptionFields_HandleTextAndDocuments(int length, bool hasDocument)
        {
            project.Description = length == 0 ? null : new string('x', length);
            if (hasDocument)
                project.Files.Add(new PAPFile
                {
                    FileType = FileType.ProjectDescription, FileName = "description.pdf",
                    ContentType = "application/pdf", Content = [1], Project = project,
                    UploaderPerson = project.Requester
                });

            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
                { ["Hashing:Salt"] = Convert.ToBase64String([1, 2, 3]) }).Build();
            var exportMapper = new DataRequestExportMapper(new IntHasher(configuration));
            var record = exportMapper.ToProjectRecord(project.DataRequests.First());

            Assert.Equal(length > 255 ? "Siehe Beschreibung!" : hasDocument ? "Siehe beigefügte Projektbeschreibung."
                : project.Description ?? "", record.short_desc);
            Assert.Equal(length > 255 ? project.Description : "", record.desc);
        }

        [Fact]
        public async Task NoDescriptionOrDocument_RejectsRedCapTransfer()
        {
            mapper.Setup(x => x.ToProjectRecord(It.IsAny<DataRequest>())).Returns(new ProjectRecord
            {
                record_id = "hash", title = "Test", akronym = "test", short_desc = "",
                contact_pi_email = "pi@example.test", contact_email = "requester@example.test", org_other = "",
                legal_basis_other = "", financing_other = "", scope_other = "", type_other = "", data_categories_other = ""
            });

            Assert.Equal(ProjectTransferOutcome.Failed, await service.TransferAsync(project.ID, ProjectTransferTarget.RedCap));
            redcap.Verify(x => x.CreateProjectAsync(It.IsAny<ProjectRecord>()), Times.Never);
        }

        [Fact]
        public void WhitespaceDescription_UsesDocumentReference()
        {
            project.Description = " \n ";
            project.Files.Add(new PAPFile
            {
                FileType = FileType.ProjectDescription, FileName = "description.pdf",
                ContentType = "application/pdf", Content = [1], Project = project,
                UploaderPerson = project.Requester
            });
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
                { ["Hashing:Salt"] = Convert.ToBase64String([1, 2, 3]) }).Build();
            var exportMapper = new DataRequestExportMapper(new IntHasher(configuration));

            var record = exportMapper.ToProjectRecord(project.DataRequests.First());
            Assert.Equal("Siehe beigefügte Projektbeschreibung.", record.short_desc);
            Assert.Equal("", record.desc);
        }

        [Fact]
        public void ExternalProjectWithOnlyGenericAttachmentNote_UsesDocumentReference()
        {
            project.Requester.PrincipalType = PrincipalType.ServicePrincipal;
            project.Description = "\n\nSiehe Anlage Projektantrag";
            project.Files.Add(new PAPFile
            {
                FileType = FileType.ProjectDescription, FileName = "description.pdf",
                ContentType = "application/pdf", Content = [1], Project = project,
                UploaderPerson = project.Requester
            });
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
                { ["Hashing:Salt"] = Convert.ToBase64String([1, 2, 3]) }).Build();
            var exportMapper = new DataRequestExportMapper(new IntHasher(configuration));

            var record = exportMapper.ToProjectRecord(project.DataRequests.First());
            Assert.Equal("Siehe beigefügte Projektbeschreibung.", record.short_desc);
            Assert.Equal("", record.desc);
        }

        [Fact]
        public async Task OtherTenant_DoesNotTransfer()
        {
            identity.Set<ApplicationTenant>().Single().Name = TenantManager.TENANT_BIOBANK;
            await identity.SaveChangesAsync();
            await service.TransferApprovedAsync(project.ID);
            Assert.False(recordExists);
            Assert.Empty(comments);
        }

        [Fact]
        public async Task InternalReviewEntry_TransfersToRedCap_ApprovalOnlyPostsGitLabComment()
        {
            project.Status = ProjectStatus.Draft;
            var machine = new ProjectMachine(projects, requests, Mock.Of<IEmailService>(), null!, null!, tenants, service, null!);
            Assert.True(machine.InitializeMachine(project.ID));
            await machine.SubmitDraftAsync();
            Assert.True(recordExists);
            Assert.Empty(comments);
            await machine.AcceptRequestAsync();
            Assert.True(recordExists);
            Assert.Single(comments);
            Assert.Equal(ProjectStatus.Approved, project.Status);
            redcap.Verify(x => x.CreateProjectAsync(It.IsAny<ProjectRecord>()), Times.Once);
        }

        [Fact]
        public async Task ExternalReviewEntry_DoesNotAutomaticallyTransferToRedCap()
        {
            project.Requester.PrincipalType = PrincipalType.ServicePrincipal;
            project.Status = ProjectStatus.Draft;
            var machine = new ProjectMachine(projects, requests, Mock.Of<IEmailService>(), null!, null!, tenants, service, null!);
            Assert.True(machine.InitializeMachine(project.ID));

            await machine.SubmitDraftAsync();

            Assert.Equal(ProjectStatus.Review, project.Status);
            redcap.Verify(x => x.CreateProjectAsync(It.IsAny<ProjectRecord>()), Times.Never);
            Assert.Empty(comments);
        }

        [Theory]
        [InlineData(ProjectStatus.Review)]
        [InlineData(ProjectStatus.InCommittee)]
        [InlineData(ProjectStatus.Approved)]
        public async Task ExternalProject_ManualRedCapTransferAllowedInSubmittedStates(ProjectStatus status)
        {
            project.Status = status;
            project.Requester.PrincipalType = PrincipalType.ServicePrincipal;
            mapper.Setup(x => x.ToProjectRecord(It.IsAny<DataRequest>())).Returns(new ProjectRecord
            {
                record_id = "hash", title = "Test", akronym = "test", short_desc = "Test description",
                contact_email = "coord1@example.test", contact2_email = "coord2@example.test", contact_pi_email = "coord1@example.test",
                org_other = "", legal_basis_other = "", financing_other = "", scope_other = "", type_other = "", data_categories_other = ""
            });

            Assert.Equal(ProjectTransferOutcome.Transferred, await service.TransferAsync(project.ID, ProjectTransferTarget.RedCap));
            Assert.Empty(comments);
        }

        [Fact]
        public async Task ExternalProject_RequiresBothCoordinatorsBeforeManualTransfer()
        {
            project.Status = ProjectStatus.Review;
            project.Requester.PrincipalType = PrincipalType.ServicePrincipal;
            project.SecondaryCoordinator = null;

            Assert.Equal(ProjectTransferOutcome.NotApplicable, await service.TransferAsync(project.ID, ProjectTransferTarget.RedCap));
            redcap.Verify(x => x.CreateProjectAsync(It.IsAny<ProjectRecord>()), Times.Never);
        }

        [Fact]
        public async Task InternalSubmission_OutageDoesNotPreventReview()
        {
            project.Status = ProjectStatus.Draft;
            redcap.As<IExternalRecordLookup>().Setup(x => x.RecordExistsAsync("hash")).ThrowsAsync(new HttpRequestException());
            var machine = new ProjectMachine(projects, requests, Mock.Of<IEmailService>(), null!, null!, tenants, service, null!);
            machine.InitializeMachine(project.ID);

            await machine.SubmitDraftAsync();

            Assert.Equal(ProjectStatus.Review, project.Status);
            Assert.Empty(comments);
        }

        [Fact]
        public async Task InternalSubmission_RedCapRunsAfterStatusAndTimelineCommit()
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            await using var pap = new SqliteTransferContext(new DbContextOptionsBuilder<PAPContext>()
                .UseSqlite(connection).Options);
            await pap.Database.EnsureCreatedAsync();
            var actor = new Person("local", "local@example.test") { FirstName = "Local", LastName = "User" };
            var submitted = new Project
            {
                Name = "Local", PublicID = "local-1", Tenant = "Test", Status = ProjectStatus.Draft,
                Requester = actor, RequesterIsPI = true, PrimaryCoordinator = actor, SecondaryCoordinator = actor,
                DataRequests = [new DataRequest { DataDescription = "Data", Status = RequestStatus.Requested }]
            };
            pap.Projects.Add(submitted);
            await pap.SaveChangesAsync();
            var localProjects = new ProjectManager(new ProjectStore(pap));
            var localRequests = new RequestManager(new RequestStore(pap));
            var transfers = new ProjectExternalTransferService(localProjects, localRequests, tenants,
                mapper.Object, redcap.Object, gitlab.Object, ldap.Object, new ExternalIntegrationAvailability(true, true),
                NullLogger<ProjectExternalTransferService>.Instance);
            var committedStateObserved = false;
            redcap.Setup(x => x.CreateProjectAsync(It.IsAny<ProjectRecord>()))
                .Callback(() =>
                {
                    Assert.Null(pap.Database.CurrentTransaction);
                    Assert.Equal(ProjectStatus.Review, pap.Projects.AsNoTracking().Single().Status);
                    Assert.Equal(ProjectStatus.Review, pap.ProjectTimeline.AsNoTracking().Single().Status);
                    committedStateObserved = true;
                })
                .ReturnsAsync(new ExternalProjectResult<ProjectRecord> { Success = true, ExternalId = "hash" });
            var machine = new ProjectMachine(localProjects, localRequests, Mock.Of<IEmailService>(),
                null!, null!, tenants, transfers, null!);
            var authorization = new Mock<IAuthorizationService>();
            authorization.Setup(x => x.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<object>(), It.IsAny<IEnumerable<IAuthorizationRequirement>>()))
                .ReturnsAsync(AuthorizationResult.Success());
            var evaluator = new ProjectActionEvaluator(localProjects, machine, authorization.Object);
            var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, actor.Email)], "Test"));

            var result = await localProjects.TryChangeStatusAsync(submitted.ID,
                new PAP.Web.Models.ViewModels.Project.SetProjectStatusViewModel
                {
                    ExpectedStatus = ProjectStatus.Draft, ExpectedTimelineId = 0,
                    Trigger = ProjectMachine.ProjectTriggers.BeginReview
                }, user, machine, evaluator);

            Assert.Equal(ProjectStatusChangeOutcome.Changed, result.Outcome);
            Assert.True(committedStateObserved);
            redcap.Verify(x => x.CreateProjectAsync(It.IsAny<ProjectRecord>()), Times.Once);
            Assert.Empty(comments);
        }

        [Theory]
        [InlineData(true, "requester@example.test", "Test User")]
        [InlineData(false, "pi@example.test", "Research Lead")]
        public void InternalProject_MapsRequesterOrNamedPi(bool requesterIsPi, string email, string name)
        {
            project.RequesterIsPI = requesterIsPi;
            project.SuperiorEmail = "pi@example.test";
            project.Superior = "Research Lead";
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
                { ["Hashing:Salt"] = Convert.ToBase64String([1, 2, 3]) }).Build();
            var exportMapper = new DataRequestExportMapper(new IntHasher(configuration));

            var record = exportMapper.ToProjectRecord(project.DataRequests.First());
            Assert.Equal(email, record.contact_pi_email);
            Assert.Equal(name, record.contact_pi);
            Assert.Equal("requester@example.test", record.contact_email);
        }

        [Theory]
        [InlineData(ProjectStatus.Review)]
        [InlineData(ProjectStatus.InCommittee)]
        public async Task Approval_FromEitherState_SurvivesOutageAndAllowsTimelineEntry(ProjectStatus initialStatus)
        {
            project.Status = initialStatus;
            project.Votes.Add(new()
            {
                Project = project, Person = project.Requester, PersonID = project.Requester.ID,
                DateCreated = DateTimeOffset.UtcNow
            });
            redcap.As<IExternalRecordLookup>().Setup(x => x.RecordExistsAsync("hash"))
                .ThrowsAsync(new TaskCanceledException("timeout"));
            var machine = new ProjectMachine(projects, requests, Mock.Of<IEmailService>(), null!, null!, tenants, service, null!);
            machine.InitializeMachine(project.ID);
            await machine.AcceptRequestAsync();
            await projects.AddTimeLineEntry(project.ID, machine.GetStatus(), project.Requester.Email, "Approved");
            Assert.Equal(ProjectStatus.Approved, project.Status);
            Assert.Equal(ProjectStatus.Approved, Assert.Single(project.Timeline).Status);
            Assert.Single(comments);
        }

        [Fact]
        public async Task ProjectWithoutDataRequests_DoesNotTransfer()
        {
            context.Set<DataRequest>().RemoveRange(project.DataRequests);
            await context.SaveChangesAsync();
            await service.TransferApprovedAsync(project.ID);
            Assert.False(recordExists);
            Assert.Empty(comments);
        }

        [Fact]
        public async Task MissingIssue_DoesNotPostComment_ManualRetryCanSendItLater()
        {
            gitlab.As<IExternalMasterIssueLookup>().SetupSequence(x => x.FindMasterIssueAsync("hash"))
                .ReturnsAsync((GitLabIssue?)null).ReturnsAsync(new GitLabIssue { Iid = 42 });
            await service.TransferApprovedAsync(project.ID);
            Assert.Empty(comments);
            await service.TransferAsync(project.ID, ProjectTransferTarget.GitLab);
            Assert.Single(comments);
        }

        [Fact]
        public async Task FirstDataRequest_OnlyTransfersToRedCap_EvenOnManualGitLabRetry()
        {
            context.Set<DataRequest>().Remove(project.DataRequests.Single(r => r.ID == 20));
            project.DataRequests.Single(r => r.ID == 10).Status = RequestStatus.Requested;
            await context.SaveChangesAsync();

            project.Status = ProjectStatus.Review;
            await service.TransferSubmittedAsync(project.ID);
            project.Status = ProjectStatus.Approved;
            await service.TransferApprovedAsync(project.ID);
            await service.TransferAsync(project.ID, ProjectTransferTarget.GitLab);

            Assert.True(recordExists);
            Assert.Empty(comments);
            gitlab.As<IExternalMasterIssueLookup>().Verify(x => x.FindMasterIssueAsync(It.IsAny<string>()), Times.Never);

            context.Set<DataRequest>().Add(new() { ID = 30, Project = project, DataDescription = "Follow-up", Status = RequestStatus.Requested });
            await context.SaveChangesAsync();
            await service.TransferApprovedAsync(project.ID);

            Assert.Contains("<!-- pap-datarequest:hash:30 -->", Assert.Single(comments));
            redcap.Verify(x => x.CreateProjectAsync(It.IsAny<ProjectRecord>()), Times.Once);
        }

        [Fact]
        public async Task FollowUpDataRequest_IsNotSentToRedCapOnSubmission_ButToGitLabOnApproval()
        {
            // reopened project: the first round was completed, the follow-up brings a new data request
            project.Timeline.Add(new ProjectTimeline { Status = ProjectStatus.Completed, CreationDate = DateTimeOffset.UtcNow.AddDays(-2) });
            project.Timeline.Add(new ProjectTimeline { Status = ProjectStatus.Draft, CreationDate = DateTimeOffset.UtcNow.AddDays(-1) });
            await context.SaveChangesAsync();

            project.Status = ProjectStatus.Review;
            await service.TransferSubmittedAsync(project.ID);
            redcap.As<IExternalRecordLookup>().Verify(x => x.RecordExistsAsync(It.IsAny<string>()), Times.Never);
            redcap.Verify(x => x.CreateProjectAsync(It.IsAny<ProjectRecord>()), Times.Never);

            project.Status = ProjectStatus.Approved;
            await service.TransferApprovedAsync(project.ID);
            Assert.Contains("<!-- pap-datarequest:hash:20 -->", Assert.Single(comments));
        }

        public void Dispose()
        {
            context.Dispose();
            identity.Dispose();
        }

        private sealed class SqliteTransferContext : PAPContext
        {
            // logic test without tenant context; the tenant query filters are fail-closed
            public SqliteTransferContext(DbContextOptions<PAPContext> options) : base(options, null!) => DisableTenantFilter = true;

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);
                modelBuilder.Entity<ProjectTimeline>().Property(x => x.CreationDate)
                    .HasConversion(x => x.UtcDateTime, x => new DateTimeOffset(x, TimeSpan.Zero));
            }
        }
    }
}
