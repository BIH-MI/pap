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
using PAP.Web.Test.Shared.Permission;

namespace PAP.Web.Test.Shared.User
{
    /// <summary>Every save of the identity context runs the user triggers once, synchronously and asynchronously.</summary>
    public class IdentityContextSaveTests
    {
        private static IdentityContext NewContext() => new(new DbContextOptionsBuilder<IdentityContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options, new MyAccessor());

        private static ApplicationUser NewUser() => new() { Id = Guid.NewGuid().ToString(), UserName = "user", Email = "user@example.test" };

        [Fact]
        public void SaveChanges_SavesAndRunsTheTriggers()
        {
            using var context = NewContext();
            var user = NewUser();
            context.Users.Add(user);

            Assert.Equal(1, context.SaveChanges());
            Assert.NotEqual(default, user.DateCreated);
            Assert.Equal(user.DateCreated, user.UpdatedAt);
        }

        [Fact]
        public async Task SaveChangesAsync_SavesAndRunsTheTriggers()
        {
            await using var context = NewContext();
            var user = NewUser();
            context.Users.Add(user);

            Assert.Equal(1, await context.SaveChangesAsync());
            Assert.NotEqual(default, user.DateCreated);
        }

        [Fact]
        public void SaveChangesWithAcceptFlag_RunsTheTriggers()
        {
            using var context = NewContext();
            var user = NewUser();
            context.Users.Add(user);

            context.SaveChanges(acceptAllChangesOnSuccess: true);
            Assert.NotEqual(default, user.DateCreated);
        }
    }
}
