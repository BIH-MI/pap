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
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Test.Shared.Permission;

namespace PAP.Web.Test.Shared
{
    public class TestDatabase : IAsyncLifetime
    {
        public PAPContext Context { get; private set; }
        public TestDatabase()
        {
            var options = new DbContextOptionsBuilder<PAPContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            Context = new PAPContext(options, new MyAccessor());
            Context.Database.EnsureCreated();
        }

        public async Task InitializeAsync()
        {
            if (!Context.Projects.Any())
            {
                Context.Projects.Add(new Project
                {
                    Name = "Test Project",
                    Description = "This is a test project",
                    EthicsCommitteeLater = true,
                    PetName = "BigBear1",
                    CentrumOther = "Other Centrum",
                    DateCreated = DateTime.UtcNow,
                    PublicID = Guid.NewGuid().ToString(),
                    Tenant = "Test",
                    DataRequests =
                    [
                        new() {
                                DateCreated = DateTime.UtcNow,
                                DataDescription = "Test Data Request",
                                Status = RequestStatus.Created,
                            }
                    ]
                });
                await Context.SaveChangesAsync();
            }
        }

        public async Task DisposeAsync()
        {
            await Context.Database.EnsureDeletedAsync();
            Context.Dispose();
        }
    }
}
