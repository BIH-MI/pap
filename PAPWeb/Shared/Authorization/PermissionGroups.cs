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

namespace PAP.Web.Shared.Authorization
{
    /// <summary>
    /// Thematic groups of the permission resources for the role and permission views only; the permissions
    /// themselves stay unchanged. Resources without a group (e.g. legacy claims) fall into <see cref="Other"/>.
    /// </summary>
    public static class PermissionGroups
    {
        /// <param name="Title">resource key of the title if an existing text fits, otherwise <c>PermissionGroup_{Key}</c></param>
        public sealed record Group(string Key, string Icon, IReadOnlyList<string> Resources, string? Title = null)
        {
            /// <summary>Resource key of the group title, e.g. <c>PermissionGroup_Committee</c>.</summary>
            public string TitleKey => Title ?? $"PermissionGroup_{Key}";
        }

        public static Group Other { get; } = new("Other", "three-dots", []);

        public static IReadOnlyList<Group> All { get; } =
        [
            new("Projects", "folder2-open",
            [
                PAPResource.Projects,
                PAPResource.ProjectAttachments,
                PAPResource.ProjectInternal,
                PAPResource.ProjectInternalComment,
                PAPResource.Timeline,
                PAPResource.TimelineComment,
            ], Title: "Projects"),
            new("Committee", "people", [PAPResource.Committee, PAPResource.CommitteeComment, PAPResource.Votes]),
            new("Users", "person-gear", [PAPResource.Users, PAPResource.Tenants]),
            new("Integration", "plug", [PAPResource.Integration]),
            Other,
        ];

        /// <summary>Group of a resource, <see cref="Other"/> for unknown resources.</summary>
        public static Group ForResource(string resource) =>
            All.FirstOrDefault(g => g.Resources.Contains(resource)) ?? Other;

        /// <summary>Group of a permission like <c>Permission.Projects.View</c>.</summary>
        public static Group ForPermission(string permission) => ForResource(ResourceOf(permission));

        /// <summary>Resource part of a permission; tolerant of legacy claims with an unexpected format.</summary>
        public static string ResourceOf(string permission)
        {
            var parts = permission.Split('.');
            return parts.Length > 1 ? parts[1] : permission;
        }

        /// <summary>Action part of a permission, e.g. <c>View</c> for <c>Permission.Projects.View</c>.</summary>
        public static string ActionOf(string permission)
        {
            var parts = permission.Split('.');
            return parts.Length > 2 ? string.Join('.', parts[2..]) : permission;
        }

        /// <summary>
        /// Permissions grouped in the order of <see cref="All"/>; inside a group by the order of its resources,
        /// then in the given order. Empty groups are left out.
        /// </summary>
        public static IReadOnlyList<(Group Group, IReadOnlyList<T> Items)> Arrange<T>(IEnumerable<T> items, Func<T, string> permissionOf)
        {
            var list = items.ToList();
            return [.. All
                .Select(g => (Group: g, Items: (IReadOnlyList<T>)[.. list
                    .Where(i => ForPermission(permissionOf(i)) == g)
                    .Select((item, position) => (item, position))
                    .OrderBy(x => IndexOf(g.Resources, ResourceOf(permissionOf(x.item))))
                    .ThenBy(x => g == Other ? ResourceOf(permissionOf(x.item)) : string.Empty, StringComparer.Ordinal)
                    .ThenBy(x => x.position)
                    .Select(x => x.item)]))
                .Where(x => x.Items.Count > 0)];
        }

        private static int IndexOf(IReadOnlyList<string> resources, string resource)
        {
            for (var i = 0; i < resources.Count; i++)
                if (resources[i] == resource) return i;
            return int.MaxValue;
        }
    }
}
