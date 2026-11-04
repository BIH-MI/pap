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
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using PAP.Domain.Tenant;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Claims;

namespace PAP.Web.Test.Shared.Authorization
{
    public class PermissionHandlerTests
    {
        private const string TenantA = "tenant-a";
        private const string TenantB = "tenant-b";
        private const string Perm = LegacyPermissions.UpdateAllProjects;
        private const string OtherPerm = LegacyPermissions.ViewProjects;

        private static ClaimsPrincipal User(string[] tenants, params string[] permissionClaims)
        {
            var claims = tenants.Select(t => new Claim(PAPClaimTypes.TenantKey, t))
                .Concat(permissionClaims.Select(p => new Claim(PAPClaimTypes.Permission, p)))
                .Append(new Claim(ClaimTypes.Name, "user@pap.test"));
            return new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"));
        }

        /// <param name="accessorTenants">tenants of the current request (http user or background scope)</param>
        private static async Task<bool> Authorize(ClaimsPrincipal user, PermissionRequirement requirement, params string[] accessorTenants)
        {
            var accessor = new Mock<ITenantAccessor<string>>();
            accessor.SetupGet(a => a.Tenants).Returns([.. accessorTenants]);

            var handler = new PermissionHandler(NullLogger<PermissionHandler>.Instance, accessor.Object);
            var context = new AuthorizationHandlerContext([requirement], user, null);
            await handler.HandleAsync(context);
            return context.HasSucceeded;
        }

        [Fact]
        public async Task PermissionInTenantA_DoesNotGrantTenantB()
        {
            var user = User([TenantA, TenantB], $"{TenantA}:{Perm}");

            Assert.False(await Authorize(user, new PermissionRequirement(Perm, TenantB), TenantA, TenantB));
        }

        [Fact]
        public async Task PermissionInRequestedTenant_IsGranted()
        {
            var user = User([TenantA, TenantB], $"{TenantA}:{OtherPerm}", $"{TenantB}:{Perm}");

            Assert.True(await Authorize(user, new PermissionRequirement(Perm, TenantB), TenantA, TenantB));
        }

        [Fact]
        public async Task RequestedTenantWithoutMembership_IsDenied()
        {
            // permission claim exists, but the principal is not member of the tenant
            var user = User([TenantA], $"{TenantB}:{Perm}");

            Assert.False(await Authorize(user, new PermissionRequirement(Perm, TenantB), TenantA));
        }

        [Fact]
        public async Task WithoutTenant_PermissionInAnyMemberTenant_IsGranted()
        {
            var user = User([TenantA, TenantB], $"{TenantB}:{Perm}");

            Assert.True(await Authorize(user, new PermissionRequirement(Perm), TenantA, TenantB));
        }

        [Fact]
        public async Task WithoutTenant_PermissionOnlyForNonMemberTenant_IsDenied()
        {
            var user = User([TenantA], $"{TenantB}:{Perm}");

            Assert.False(await Authorize(user, new PermissionRequirement(Perm), TenantA));
        }

        [Fact]
        public async Task AnyOfCommaSeparatedPermissions_IsGranted()
        {
            var user = User([TenantA], $"{TenantA}:{OtherPerm}");

            Assert.True(await Authorize(user, new PermissionRequirement($"{Perm},{OtherPerm}", TenantA), TenantA));
        }

        [Fact]
        public async Task CheckForOtherPrincipal_UsesItsOwnTenants()
        {
            // the request runs for a user of tenant A, the checked principal belongs to tenant B
            var other = User([TenantB], $"{TenantB}:{Perm}");

            Assert.True(await Authorize(other, new PermissionRequirement(Perm, TenantB), TenantA));
            Assert.False(await Authorize(other, new PermissionRequirement(Perm, TenantA), TenantA));
        }

        [Fact]
        public async Task PrincipalWithoutTenantClaims_FallsBackToRequestTenants()
        {
            // e.g. background scope: tenant comes from the execution scope
            var user = User([], $"{TenantA}:{Perm}");

            Assert.True(await Authorize(user, new PermissionRequirement(Perm, TenantA), TenantA));
            Assert.False(await Authorize(user, new PermissionRequirement(Perm, TenantA)));
        }

        [Fact]
        public async Task PermissionNameMatchesExactly()
        {
            var user = User([TenantA], $"{TenantA}:{LegacyPermissions.ViewAllProjects}");

            Assert.False(await Authorize(user, new PermissionRequirement(LegacyPermissions.ViewProjects, TenantA), TenantA));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public async Task ExplicitTenantCheck_WithoutTenant_FailsClosed(string? tenant)
        {
            var user = User([TenantA], $"{TenantA}:{Perm}");
            var accessor = new Mock<ITenantAccessor<string>>();
            accessor.SetupGet(a => a.Tenants).Returns([TenantA]);
            var authService = BuildAuthorizationService(accessor.Object);

            Assert.False(await authService.AuthorizePermissionInTenantAsync(user, tenant, Perm));
            Assert.True(await authService.AuthorizePermissionInTenantAsync(user, TenantA, Perm));
        }

        private static IAuthorizationService BuildAuthorizationService(ITenantAccessor<string> accessor)
        {
            var handler = new PermissionHandler(NullLogger<PermissionHandler>.Instance, accessor);
            var service = new Mock<IAuthorizationService>();
            service.Setup(s => s.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<object?>(), It.IsAny<IEnumerable<IAuthorizationRequirement>>()))
                .Returns(async (ClaimsPrincipal u, object? r, IEnumerable<IAuthorizationRequirement> reqs) =>
                {
                    var ctx = new AuthorizationHandlerContext(reqs, u, r);
                    await handler.HandleAsync(ctx);
                    return ctx.HasSucceeded ? AuthorizationResult.Success() : AuthorizationResult.Failed();
                });
            return service.Object;
        }
    }
}
