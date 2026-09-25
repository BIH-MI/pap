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
using Moq;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Services.EmailService;
using PAP.Web.Shared.Projects;
using PAP.Web.Shared.Requests;
using PAP.Web.Test.Shared.Permission;

namespace PAP.Web.Test.Shared.Projects
{
    public class ProjectLifecycleTests
    {
        [Fact]
        public async Task CompleteAndReopen_ClosesOutstandingRequestsAndAllowsNewDataRequest()
        {
            await using var context = new PAPContext(new DbContextOptionsBuilder<PAPContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options, new MyAccessor());
            context.DisableTenantFilter = true;
            var requester = new Person("requester", "requester@example.test") { FirstName = "Test", LastName = "User" };
            var project = new Project
            {
                Name = "Lifecycle", PublicID = "DIZ-1", Tenant = "Test", Status = ProjectStatus.Approved,
                Requester = requester, PrimaryCoordinator = requester, SecondaryCoordinator = requester,
                DataRequests = [new() { DataDescription = "Requested data" }],
                MaterialRequests = [new() { Material = new() { Name = "Sample", Description = "Sample" } }],
                MaterialListRequests = [new() { File = new()
                {
                    FileName = "samples.csv", ContentType = "text/csv", Content = [1],
                    FileType = FileType.MaterialList, UploaderPerson = requester
                } }]
            };
            context.Projects.Add(project);
            await context.SaveChangesAsync();
            var projects = new ProjectManager(new ProjectStore(context));
            var requests = new RequestManager(new RequestStore(context));
            var machine = new ProjectMachine(projects, requests, Mock.Of<IEmailService>(), null!, null!, null!, null!, null!);
            Assert.True(machine.InitializeMachine(project.ID));

            await machine.CompleteRequestAsync();
            Assert.Equal(ProjectStatus.Completed, project.Status);
            Assert.All(project.DataRequests, r => Assert.Equal(RequestStatus.Completed, r.Status));
            Assert.All(project.MaterialRequests, r => Assert.Equal(RequestStatus.Completed, r.Status));
            Assert.All(project.MaterialListRequests, r => Assert.Equal(RequestStatus.Completed, r.Status));
            Assert.Equal(4, (byte)project.MaterialListRequests.Single().File.FileType);

            await machine.ReopenRequest();
            Assert.Equal(ProjectStatus.Draft, project.Status);
            await requests.AddDataRequestAsync(project.ID, new() { DataDescription = "Follow-up" });
            Assert.Single(await requests.GetDataRequestsForProjectAsync(project.ID, RequestStatus.Requested));
            Assert.Single(await requests.GetDataRequestsForProjectAsync(project.ID, RequestStatus.Completed));
        }
    }
}
