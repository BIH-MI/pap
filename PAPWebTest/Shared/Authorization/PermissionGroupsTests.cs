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

using PAP.Web.Shared.Authorization;

namespace PAP.Web.Test.Shared.Authorization
{
    /// <summary>Thematic groups of the role and permission views and the standard role comparison.</summary>
    public class PermissionGroupsTests
    {
        [Fact]
        public void EveryCatalogPermission_HasAThematicGroup()
        {
            Assert.All(PAPPermissions.AllPermissions, p => Assert.NotSame(PermissionGroups.Other, PermissionGroups.ForPermission(p)));
        }

        [Fact]
        public void UnknownResource_FallsIntoOther()
        {
            Assert.Same(PermissionGroups.Other, PermissionGroups.ForPermission("Permission.Operations.Control"));
            Assert.Same(PermissionGroups.Other, PermissionGroups.ForPermission("malformed"));
        }

        [Fact]
        public void Arrange_KeepsEveryItemOnce_InGroupOrder()
        {
            string[] permissions = ["Permission.Users.View", "Permission.Operations.View", PAPPermissions.Votes.CastOwn, PAPPermissions.Projects.View];

            var groups = PermissionGroups.Arrange(permissions, p => p);

            Assert.Equal(["Projects", "Committee", "Users", "Other"], groups.Select(g => g.Group.Key));
            Assert.Equal(permissions.Order(), groups.SelectMany(g => g.Items).Order());
        }

        [Fact]
        public void Arrange_OrdersByResourceInsideAGroup()
        {
            string[] permissions = [PAPPermissions.Timeline.View, PAPPermissions.Projects.Edit, PAPPermissions.Projects.View];

            var items = Assert.Single(PermissionGroups.Arrange(permissions, p => p)).Items;

            Assert.Equal([PAPPermissions.Projects.Edit, PAPPermissions.Projects.View, PAPPermissions.Timeline.View], items);
        }

        [Fact]
        public void ActionOf_ReturnsTheActionPart()
        {
            Assert.Equal("View", PermissionGroups.ActionOf(PAPPermissions.Projects.View));
            Assert.Equal("Projects", PermissionGroups.ResourceOf(PAPPermissions.Projects.View));
        }

        [Fact]
        public void FindClosest_ExactStandardRole()
        {
            var match = StandardRolePermissions.FindClosest(StandardRolePermissions.Coordinator);

            Assert.NotNull(match);
            Assert.Equal("Coordinator", match.Role);
            Assert.True(match.IsExact);
        }

        [Fact]
        public void FindClosest_SimilarRole_ListsTheDifferences()
        {
            var permissions = StandardRolePermissions.Requester.Skip(1).Append(PAPPermissions.Tenants.View).ToList();

            var match = StandardRolePermissions.FindClosest(permissions);

            Assert.NotNull(match);
            Assert.Equal("Requester", match.Role);
            Assert.False(match.IsExact);
            Assert.Equal([StandardRolePermissions.Requester[0]], match.Missing);
            Assert.Equal([PAPPermissions.Tenants.View], match.Extra);
        }

        [Fact]
        public void FindClosest_NoCommonPermission_ReturnsNull()
        {
            Assert.Null(StandardRolePermissions.FindClosest(["Permission.Operations.Control"]));
            Assert.Null(StandardRolePermissions.FindClosest([]));
        }
    }
}
