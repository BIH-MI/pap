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

namespace PAP.Web.Test.Shared.Role
{
    [Collection("Sequential")]
    public class RoleManagerTest : IDisposable
    {
        private readonly DbContextOptions<IdentityContext> _options;

        private const string RoleName = "TestRole";
        private const string RoleDescription = "TestRoleDescription";
        private static readonly string RoleNameNormalized = RoleName.ToUpper();

        public RoleManagerTest()
        {
            _options = new DbContextOptionsBuilder<IdentityContext>()
                .UseInMemoryDatabase("TestDatabase")
                .Options;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                using var context = new IdentityContext(_options, new MyAccessor());
                context.Database.EnsureDeleted();
            }
        }

        [Fact]
        public async Task Create()
        {
            await using var context = new IdentityContext(_options, new MyAccessor());

            await context.Database.EnsureCreatedAsync();
            Assert.Empty(context.Roles);

            var manager = RoleManagerExtension.CreateFromContext(context);

            Assert.Empty(manager.Roles);

            var result = await manager.CreateAsync(new ApplicationRole() { Name = RoleName, NormalizedName = RoleNameNormalized, Description = RoleDescription });
            Assert.NotNull(result);
            Assert.True(result.Succeeded);

            Assert.Single(manager.Roles);
            Assert.Equal(RoleName, (await manager.Roles.FirstAsync()).Name);
            Assert.Equal(RoleNameNormalized, (await manager.Roles.FirstAsync()).NormalizedName);
        }

        [Fact]
        public async Task Delete()
        {
            ApplicationRole role;
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await context.Database.EnsureCreatedAsync();
                await context.Roles.AddAsync(new ApplicationRole() { Name = RoleName, NormalizedName = RoleNameNormalized, Description = RoleDescription });
                await context.SaveChangesAsync();
                Assert.Single(context.Roles);

                var manager = RoleManagerExtension.CreateFromContext(context);
                Assert.Single(manager.Roles);

                role = await context.Roles.FirstAsync();
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = RoleManagerExtension.CreateFromContext(context);

                var result = await manager.DeleteAsync(role);
                Assert.NotNull(result);
                Assert.True(result.Succeeded);

                Assert.Empty(manager.Roles);
            }
        }

        [Fact]
        public async Task DeleteNull()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await context.Database.EnsureCreatedAsync();
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = RoleManagerExtension.CreateFromContext(context);
                await Assert.ThrowsAnyAsync<ArgumentException>(() => manager.DeleteAsync(null!));
            }
        }

        [Fact]
        public async Task FindByNameAsync()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await context.Database.EnsureCreatedAsync();
                await context.Roles.AddAsync(new ApplicationRole() { Name = RoleName, NormalizedName = RoleNameNormalized, Description = RoleDescription });
                await context.SaveChangesAsync();
                Assert.Single(context.Roles);

                var manager = RoleManagerExtension.CreateFromContext(context);
                Assert.Single(manager.Roles);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = RoleManagerExtension.CreateFromContext(context);

                var role = await manager.FindByNameAsync(RoleName);
                Assert.NotNull(role);
                Assert.Equal(RoleName, role.Name);
            }
        }

        [Fact]
        public async Task FindByNameAsyncNull()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await context.Database.EnsureCreatedAsync();
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = RoleManagerExtension.CreateFromContext(context);
                await Assert.ThrowsAnyAsync<ArgumentException>(() => manager.FindByNameAsync(null!));
            }
        }

        [Fact]
        public async Task FindByIdAsync()
        {
            string roleId;
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await context.Database.EnsureCreatedAsync();
                var role = await context.Roles.AddAsync(new ApplicationRole() { Name = RoleName, NormalizedName = RoleNameNormalized, Description = RoleDescription });
                await context.SaveChangesAsync();
                Assert.Single(context.Roles);
                roleId = role.Entity.Id;
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = RoleManagerExtension.CreateFromContext(context);

                var role = await manager.FindByIdAsync(roleId);
                Assert.NotNull(role);
                Assert.Equal(roleId, role.Id);
                Assert.Equal(RoleName, role.Name);
            }
        }
    }
}