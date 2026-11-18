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
    /// Approved permissions of the standard roles in catalog v2 (Katalog_v2_Rollen). Relation and status conditions
    /// are not part of the permission and are checked where the action is decided.
    /// </summary>
    public static class StandardRolePermissions
    {
        public const string IntegrationRole = "Integration";

        /// <summary>human requester</summary>
        public static IReadOnlyList<string> Requester { get; } =
        [
            PAPPermissions.Projects.View,
            PAPPermissions.Projects.Create,
            PAPPermissions.Projects.Delete,
            PAPPermissions.Projects.Edit,
            PAPPermissions.Projects.Submit,
            PAPPermissions.Projects.Reopen,
            PAPPermissions.Projects.ViewExternalTransfer,
        ];

        /// <summary>coordinator (K)</summary>
        public static IReadOnlyList<string> Coordinator { get; } =
        [
            PAPPermissions.Projects.View,
            PAPPermissions.Projects.ListTenant,
            PAPPermissions.Projects.Edit,
            PAPPermissions.Projects.Submit,
            PAPPermissions.Projects.RequestChanges,
            PAPPermissions.Projects.BeginVote,
            PAPPermissions.Projects.Accept,
            PAPPermissions.Projects.Reject,
            PAPPermissions.Projects.Complete,
            PAPPermissions.Projects.Close,
            PAPPermissions.Projects.AssignCoordinators,
            PAPPermissions.Projects.RetryExternalTransfer,
            PAPPermissions.Projects.ViewExternalTransfer,
            PAPPermissions.ProjectAttachments.View,
            PAPPermissions.ProjectAttachments.Edit,
            PAPPermissions.ProjectInternalComment.View,
            PAPPermissions.ProjectInternal.Comment,
            PAPPermissions.Timeline.View,
            PAPPermissions.TimelineComment.View,
            PAPPermissions.Committee.AssignMembers,
            PAPPermissions.Committee.ManageLists,
            PAPPermissions.Committee.ManageSubstitutes,
            PAPPermissions.Committee.SendReminder,
            PAPPermissions.Committee.Comment,
            PAPPermissions.CommitteeComment.View,
            PAPPermissions.Votes.ViewResults,
            PAPPermissions.Votes.CastRepresented,
            PAPPermissions.Users.View,
            PAPPermissions.Users.Create,
            PAPPermissions.Users.Approve,
            PAPPermissions.Users.AssignRoles,
            PAPPermissions.Users.AssignTenants,
        ];

        /// <summary>committee member (G)</summary>
        public static IReadOnlyList<string> Voter { get; } =
        [
            PAPPermissions.Projects.View,
            PAPPermissions.ProjectInternalComment.View,
            PAPPermissions.Timeline.View,
            PAPPermissions.TimelineComment.View,
            PAPPermissions.Committee.Comment,
            PAPPermissions.CommitteeComment.View,
            PAPPermissions.Votes.ViewOwn,
            PAPPermissions.Votes.ViewResults,
            PAPPermissions.Votes.CastOwn,
        ];

        /// <summary>tenant administrator</summary>
        public static IReadOnlyList<string> Administrator { get; } =
        [
            PAPPermissions.Users.View,
            PAPPermissions.Users.Create,
            PAPPermissions.Users.Edit,
            PAPPermissions.Users.Approve,
            PAPPermissions.Users.AssignRoles,
            PAPPermissions.Users.AssignTenants,
            PAPPermissions.Tenants.View,
        ];

        /// <summary>interface; assigned to service principals only</summary>
        public static IReadOnlyList<string> Integration { get; } =
        [
            PAPPermissions.Integration.Create,
            PAPPermissions.Integration.Submit,
        ];
        public static IReadOnlyDictionary<string, IReadOnlyList<string>> ByRole { get; } = new Dictionary<string, IReadOnlyList<string>>
        {
            ["Requester"] = Requester,
            ["Coordinator"] = Coordinator,
            ["Voter"] = Voter,
            ["Administrator"] = Administrator,
            [IntegrationRole] = Integration,
        };

        /// <summary>Standard role closest to a set of permissions, with the differences to it.</summary>
        /// <param name="Role">key of <see cref="ByRole"/></param>
        /// <param name="Missing">permissions of the standard role the set does not contain</param>
        /// <param name="Extra">permissions of the set the standard role does not contain</param>
        public sealed record Match(string Role, IReadOnlyList<string> Missing, IReadOnlyList<string> Extra)
        {
            public bool IsExact => Missing.Count == 0 && Extra.Count == 0;
        }

        /// <summary>
        /// The standard role sharing the most permissions with <paramref name="permissions"/>; on a tie the one
        /// with the fewest differences. <c>null</c> if no standard role shares a permission.
        /// </summary>
        public static Match? FindClosest(IEnumerable<string> permissions)
        {
            var set = permissions.ToHashSet(StringComparer.Ordinal);

            return ByRole
                .Select(r => (r.Key, Common: r.Value.Count(set.Contains),
                    Missing: (IReadOnlyList<string>)[.. r.Value.Where(p => !set.Contains(p))],
                    Extra: (IReadOnlyList<string>)[.. set.Where(p => !r.Value.Contains(p)).Order(StringComparer.Ordinal)]))
                .Where(r => r.Common > 0)
                .OrderByDescending(r => r.Common)
                .ThenBy(r => r.Missing.Count + r.Extra.Count)
                .Select(r => new Match(r.Key, r.Missing, r.Extra))
                .FirstOrDefault();
        }
    }
}
