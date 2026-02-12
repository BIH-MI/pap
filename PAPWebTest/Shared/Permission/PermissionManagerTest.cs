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
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Claims;
using PAP.Web.Shared.Permission;

namespace PAP.Web.Test.Shared.Permission
{

    [Collection("Sequential")]
    public class PermissionManagerTestGetUserPermission : IDisposable
    {
        private readonly DbContextOptions<IdentityContext> _options;

        private const string TestUserId = "123456";
        private const string TestRoleName = "TestRole";
        private static readonly string TestRoleNameNormalized = TestRoleName.ToUpper();
        private readonly string testPermission = PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View);

        public PermissionManagerTestGetUserPermission()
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
        public async Task Default()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);

                var user = await context.Users.AddAsync(new ApplicationUser
                {
                    Id = TestUserId,
                    UserName = "testuser@charite.de",
                });

                var role = await context.Roles.AddAsync(new ApplicationRole
                { Name = TestRoleName, NormalizedName = TestRoleNameNormalized });

                await context.SaveChangesAsync();

                context.UserRoleTenants.Add(new ApplicationUserRoleTenant
                {
                    Role = role.Entity,
                    RoleId = role.Entity.Id,
                    User = user.Entity,
                    UserId = user.Entity.Id,
                    Tenant = await context.Tenants.FirstAsync()
                });

                await context.RoleClaims.AddAsync(new ApplicationRoleClaim()
                {
                    RoleId = role.Entity.Id,
                    ClaimType = PAPClaimTypes.Permission,
                    ClaimValue = PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View)
                });

                await context.SaveChangesAsync();

                Assert.Single(context.Users);
                Assert.Single(user.Entity.UserRoleTenants);
                Assert.Single(context.Roles);
                Assert.Single(context.RoleClaims);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                var user = await context.Users.FirstOrDefaultAsync();

                var result = await manager.GetUserPermissionsAsync(user!);
                Assert.Single(result);
                Assert.Equal(testPermission, result[0]);
            }
        }

        [Fact]
        public async Task Null()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                await Assert.ThrowsAnyAsync<ArgumentException>(() => manager.GetUserPermissionsAsync((string)null!));
            }
        }

        [Fact]
        public async Task Empty()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
                var user = await context.Users.AddAsync(new ApplicationUser { Id = TestUserId, UserName = "testuser@charite.de" });

                var role = await context.Roles.AddAsync(new ApplicationRole
                { Name = TestRoleName, NormalizedName = TestRoleNameNormalized });
                await context.SaveChangesAsync();

                context.UserRoleTenants.Add(new ApplicationUserRoleTenant
                {
                    Role = role.Entity,
                    RoleId = role.Entity.Id,
                    User = user.Entity,
                    UserId = user.Entity.Id,
                    Tenant = await context.Tenants.FirstAsync()
                });
                await context.SaveChangesAsync();

                Assert.Single(context.Users);
                Assert.Single(context.Roles);
                Assert.Empty(context.RoleClaims);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                var user = await context.Users.FirstOrDefaultAsync();

                var result = await manager.GetUserPermissionsAsync(user?.Id!);
                Assert.Empty(result);
            }
        }

        [Fact]
        public async Task NoUser()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
                Assert.Empty(context.Users);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                await Assert.ThrowsAnyAsync<ArgumentException>(() => manager.GetUserPermissionsAsync("foo")
                );
            }
        }
    }

    [Collection("Sequential")]
    public class PermissionManagerTestGetPermissionsAsync : IDisposable
    {
        private readonly DbContextOptions<IdentityContext> _options;

        private const string TestRoleName = "TestRole";
        private static readonly string TestRoleNameNormalized = TestRoleName.ToUpper();
        private readonly string testPermission = PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View);

        public PermissionManagerTestGetPermissionsAsync()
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
        public async Task Default()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
                var role = await context.Roles.AddAsync(new ApplicationRole
                { Name = TestRoleName, NormalizedName = TestRoleNameNormalized });
                await context.SaveChangesAsync();

                await context.RoleClaims.AddAsync(new ApplicationRoleClaim
                { ClaimType = PAPClaimTypes.Permission, ClaimValue = testPermission, RoleId = role.Entity.Id });
                await context.SaveChangesAsync();

                Assert.Single(context.Roles);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                var result = await manager.GetPermissionsAsync(TestRoleName);
                Assert.Single(result);
                Assert.Equal(testPermission, result[0]);
            }
        }

        [Fact]
        public async Task Null()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                await Assert.ThrowsAnyAsync<ArgumentException>(() => manager.GetPermissionsAsync((string)null!));
            }
        }

        [Fact]
        public async Task Empty()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
                await context.Roles.AddAsync(new ApplicationRole
                { Name = TestRoleName, NormalizedName = TestRoleNameNormalized });
                await context.SaveChangesAsync();

                Assert.Single(context.Roles);
                Assert.Empty(context.RoleClaims);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                var result = await manager.GetPermissionsAsync(TestRoleName);
                Assert.Empty(result);
            }
        }

        [Fact]
        public async Task NoRole()
        {
            await using var context = new IdentityContext(_options, new MyAccessor());
            var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
            await Assert.ThrowsAnyAsync<ArgumentException>(() => manager.GetPermissionsAsync("foo"));
        }
    }

    [Collection("Sequential")]
    public class PermissionManagerTestHasPermissionAsync : IDisposable
    {
        private readonly DbContextOptions<IdentityContext> _options;

        private const string TestRoleName = "TestRole";
        private static readonly string TestRoleNameNormalized = TestRoleName.ToUpper();
        private readonly string testPermission = PAPPermissions.ViewProjects;

        public PermissionManagerTestHasPermissionAsync()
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
        public async Task RoleNameNull()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
                await context.Roles.AddAsync(new ApplicationRole
                { Name = TestRoleName, NormalizedName = TestRoleNameNormalized });
                await context.SaveChangesAsync();

                Assert.Single(context.Roles);
                Assert.Empty(context.RoleClaims);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                await Assert.ThrowsAnyAsync<ArgumentException>(() =>
                    manager.HasPermissionAsync((string)null!, testPermission));
            }
        }

        [Fact]
        public async Task NoPermissionByName()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
                await context.Roles.AddAsync(new ApplicationRole
                { Name = TestRoleName, NormalizedName = TestRoleNameNormalized });
                await context.SaveChangesAsync();

                Assert.Single(context.Roles);
                Assert.Empty(context.RoleClaims);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                var result = await manager.HasPermissionAsync(TestRoleName, testPermission);
                Assert.False(result);
            }
        }

        [Fact]
        public async Task NoPermissionByRole()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
                await context.Roles.AddAsync(new ApplicationRole
                { Name = TestRoleName, NormalizedName = TestRoleNameNormalized });
                await context.SaveChangesAsync();

                Assert.Single(context.Roles);
                Assert.Empty(context.RoleClaims);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                var role = await context.Roles.FirstOrDefaultAsync();

                var result = await manager.HasPermissionAsync(role!, testPermission);
                Assert.False(result);
            }
        }

        [Fact]
        public async Task HasPermissionByName()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
                var role = await context.Roles.AddAsync(new ApplicationRole
                { Name = TestRoleName, NormalizedName = TestRoleNameNormalized });
                await context.SaveChangesAsync();

                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                await manager.AddToPermissionAsync(role.Entity, testPermission);

                Assert.Single(context.Roles);
                Assert.Single(context.RoleClaims);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                var result = await manager.HasPermissionAsync(TestRoleName, testPermission);
                Assert.True(result);
            }
        }

        [Fact]
        public async Task HasPermissionByRole()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
                var role = await context.Roles.AddAsync(new ApplicationRole
                { Name = TestRoleName, NormalizedName = TestRoleNameNormalized });
                await context.SaveChangesAsync();

                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                await manager.AddToPermissionAsync(role.Entity, testPermission);

                Assert.Single(context.Roles);
                Assert.Single(context.RoleClaims);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                var role = await context.Roles.FirstOrDefaultAsync();

                var result = await manager.HasPermissionAsync(role!, testPermission);
                Assert.True(result);
            }
        }
    }

    [Collection("Sequential")]
    public class PermissionManagerTestAddToPermissionAsync : IDisposable
    {
        private readonly DbContextOptions<IdentityContext> _options;

        private const string TestRoleName = "TestRole";
        private static readonly string TestRoleNameNormalized = TestRoleName.ToUpper();
        private readonly string testPermission = PAPPermissions.ViewProjects;

        public PermissionManagerTestAddToPermissionAsync()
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
        public async Task RoleNameNull()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
                await context.Roles.AddAsync(new ApplicationRole
                { Name = TestRoleName, NormalizedName = TestRoleNameNormalized });
                await context.SaveChangesAsync();

                Assert.Single(context.Roles);
                Assert.Empty(context.RoleClaims);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                await Assert.ThrowsAnyAsync<ArgumentException>(() =>
                    manager.AddToPermissionAsync((string)null!, testPermission));
            }
        }

        [Fact]
        public async Task NotExist()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
                await context.Roles.AddAsync(new ApplicationRole
                { Name = TestRoleName, NormalizedName = TestRoleNameNormalized });
                await context.SaveChangesAsync();

                Assert.Single(context.Roles);
                Assert.Empty(context.RoleClaims);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                var result = await manager.AddToPermissionAsync(TestRoleName, testPermission);
                Assert.True(result.Succeeded);
                Assert.Single(context.RoleClaims);
                Assert.Equal(testPermission, (await context.RoleClaims.FirstAsync()).ClaimValue);
            }
        }

        [Fact]
        public async Task AlreadyExists()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
                var role = await context.Roles.AddAsync(new ApplicationRole
                { Name = TestRoleName, NormalizedName = TestRoleNameNormalized });
                await context.SaveChangesAsync();

                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                await manager.AddToPermissionAsync(role.Entity, testPermission);

                Assert.Single(context.Roles);
                Assert.Single(context.RoleClaims);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                var result = await manager.AddToPermissionAsync(TestRoleName, testPermission); // testrolename
                Assert.False(result.Succeeded);
                Assert.Single(context.RoleClaims);
            }
        }
    }

    [Collection("Sequential")]
    public class PermissionManagerTestRemoveFromPermissionAsync : IDisposable
    {
        private readonly DbContextOptions<IdentityContext> _options;

        private const string TestRoleName = "TestRole";
        private static readonly string TestRoleNameNormalized = TestRoleName.ToUpper();
        private readonly string testPermission = PAPPermissions.ViewProjects;

        public PermissionManagerTestRemoveFromPermissionAsync()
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
        public async Task RoleNameNull()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
                await context.Roles.AddAsync(new ApplicationRole
                { Name = TestRoleName, NormalizedName = TestRoleNameNormalized });
                await context.SaveChangesAsync();

                Assert.Single(context.Roles);
                Assert.Empty(context.RoleClaims);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                await Assert.ThrowsAnyAsync<ArgumentException>(() =>
                    manager.RemoveFromPermissionAsync((string)null!, testPermission));
            }
        }

        [Fact]
        public async Task NotExist()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
                await context.Roles.AddAsync(new ApplicationRole
                { Name = TestRoleName, NormalizedName = TestRoleNameNormalized });
                await context.SaveChangesAsync();

                Assert.Single(context.Roles);
                Assert.Empty(context.RoleClaims);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                var result = await manager.RemoveFromPermissionAsync(TestRoleName, testPermission);
                Assert.False(result.Succeeded);
            }
        }

        [Fact]
        public async Task AlreadyExists()
        {
            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                await PermissionManagerExtension.DBContextInitialized(context);
                var role = await context.Roles.AddAsync(new ApplicationRole
                { Name = TestRoleName, NormalizedName = TestRoleNameNormalized });
                await context.SaveChangesAsync();

                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                await manager.AddToPermissionAsync(role.Entity, testPermission);

                Assert.Single(context.Roles);
                Assert.Single(context.RoleClaims);
            }

            await using (var context = new IdentityContext(_options, new MyAccessor()))
            {
                var manager = new PermissionManager { Store = new PermissionStore { Context = context } };
                var result = await manager.RemoveFromPermissionAsync(TestRoleName, testPermission);
                Assert.True(result.Succeeded);
                Assert.Empty(context.RoleClaims);
            }
        }
    }
}