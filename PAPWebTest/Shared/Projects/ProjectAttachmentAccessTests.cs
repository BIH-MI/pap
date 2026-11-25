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
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Controllers;
using PAP.Web.Models.Profiles;
using PAP.Web.Models.ViewModels.Project;
using PAP.Web.Shared.Projects;
using PAP.Web.Shared.Person;
using PAP.Web.Test.Shared.Permission;

namespace PAP.Web.Test.Shared.Projects
{
    public class ProjectAttachmentAccessTests : IDisposable
    {
        private readonly PAPContext context = new(new DbContextOptionsBuilder<PAPContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options, new MyAccessor());
        private readonly Project project;
        private readonly ProjectManager projects;
        private readonly IAuthorizationService authorization;
        private readonly IMapper mapper;
        private readonly PAPFile attachment;

        public ProjectAttachmentAccessTests()
        {
            context.DisableTenantFilter = true;
            var requester = new Person("requester", "requester@example.test") { FirstName = "Request", LastName = "User" };
            var primary = new Person("primary", "primary@example.test") { FirstName = "Primary", LastName = "Coordinator" };
            var secondary = new Person("secondary", "secondary@example.test") { FirstName = "Secondary", LastName = "Coordinator" };
            attachment = new PAPFile
            {
                FileName = "report.pdf", FileType = FileType.ProjectAttachment, ContentType = "application/pdf",
                Content = [1, 2], UploaderPerson = primary
            };
            project = new Project
            {
                PublicID = "T-1", Name = "Test", Tenant = "tenant", Requester = requester,
                PrimaryCoordinator = primary, SecondaryCoordinator = secondary,
                Files = [attachment, new PAPFile
                {
                    FileName = "description.pdf", FileType = FileType.ProjectDescription,
                    ContentType = "application/pdf", Content = [3], UploaderPerson = requester
                }]
            };
            context.Projects.Add(project);
            context.SaveChanges();
            projects = new ProjectManager(new ProjectStore(context));
            var auth = new Mock<IAuthorizationService>();
            auth.Setup(a => a.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<object>(),
                    It.IsAny<IEnumerable<IAuthorizationRequirement>>()))
                .ReturnsAsync(AuthorizationResult.Success());
            authorization = auth.Object;
            var config = new MapperConfiguration(cfg => cfg.AddProfile<ProjectProfile>(), NullLoggerFactory.Instance);
            mapper = config.CreateMapper();
        }

        private static ClaimsPrincipal User(string email) =>
            new(new ClaimsIdentity([new Claim(ClaimTypes.Name, email)], "Test"));

        [Fact]
        public async Task UnassignedCoordinator_CanListAttachmentsButCannotManageThem()
        {
            var user = User("other-coordinator@example.test");
            Assert.True(await ProjectAttachmentAccess.CanViewAsync(project, user, authorization));
            Assert.False(await ProjectAttachmentAccess.CanManageAsync(project, user, authorization));

            var details = mapper.Map<DetailsProjectViewModel>(project);
            Assert.Equal("report.pdf", Assert.Single(details.ProjectAttachments).FileName);
            Assert.DoesNotContain(details.ProjectAttachments, file => file.FileName == "description.pdf");

            var projectController = new ProjectController(null!, projects, mapper, null!, null!, authorization, null!,
                NullLogger<ProjectController>.Instance)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = user } }
            };
            Assert.IsType<ForbidResult>(await projectController.Attachments(project.ID, projects));

            var files = FileController(user);
            Assert.IsType<ForbidResult>(await files.Delete(attachment.ID, authorization));
            Assert.IsType<ForbidResult>(await files.Create(project.ID, new AttachmentViewModel
            {
                FileType = FileType.ProjectAttachment, UploadedFile = Upload()
            }, authorization));
            Assert.Equal(2, project.Files.Count);
            Assert.Equal(2, context.Files.Count());
        }

        [Fact]
        public async Task AssignedCoordinator_CanManageProjectAttachments()
        {
            var user = User(project.PrimaryCoordinator!.Email);
            Assert.True(await ProjectAttachmentAccess.CanManageAsync(project, user, authorization));
            var projectController = new ProjectController(null!, projects, mapper, null!, null!, authorization, null!,
                NullLogger<ProjectController>.Instance)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = user } }
            };
            var result = Assert.IsType<ViewResult>(await projectController.Attachments(project.ID, projects));
            Assert.Equal("report.pdf", Assert.Single(Assert.IsType<DetailsProjectAttachmentViewModel>(result.Model).Attachments).FileName);
        }

        [Fact]
        public async Task AssignedCoordinator_CanUploadAndDeleteProjectAttachments()
        {
            var user = User(project.PrimaryCoordinator!.Email);
            var controller = new FileController(new PersonManager(new PersonStore(context)), projects,
                NullLogger<FileController>.Instance)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = user } }
            };

            var uploaded = Assert.IsType<PartialViewResult>(await controller.Create(project.ID, new AttachmentViewModel
            {
                FileType = FileType.ProjectAttachment, UploadedFile = Upload()
            }, authorization));
            var added = Assert.IsType<AttachmentViewModel>(uploaded.Model);
            Assert.Equal("new.pdf", added.FileName);
            Assert.True(added.ID > 0);
            Assert.IsType<JsonResult>(await controller.Delete(added.ID, authorization));
            Assert.DoesNotContain(context.Files, f => f.ID == added.ID);
        }

        [Fact]
        public async Task OtherFileTypes_AreNotManagedByTheAttachmentEndpoints()
        {
            // request documents are only changed through the request forms (S4)
            var files = FileController(User(project.Requester.Email));
            var description = project.Files.Single(f => f.FileType == FileType.ProjectDescription);
            Assert.IsType<BadRequestResult>(await files.Delete(description.ID, authorization));
            Assert.Contains(context.Files, f => f.ID == description.ID);
        }

        private FileController FileController(ClaimsPrincipal user) => new(null!, projects, NullLogger<FileController>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = user } }
        };

        private static IFormFile Upload() => new FormFile(new MemoryStream([4, 5]), 0, 2, "UploadedFile", "new.pdf")
        {
            Headers = new HeaderDictionary(), ContentType = "application/pdf"
        };

        public void Dispose() => context.Dispose();
    }
}
