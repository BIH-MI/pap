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

using System.Collections.ObjectModel;
using PAP.Web.Shared.Authorization;

namespace PAP.Web.Test.Integration.Infrastructure
{
    /// <summary>
    /// Permissions of the standard roles before catalog v2 (formerly SeedData.*Legacy), for the tests of the role claim
    /// migration of P1. The application no longer knows them since P5.
    /// </summary>
    public static class LegacyRoleClaims
    {

        public static IReadOnlyList<string> Requester { get; } = new ReadOnlyCollection<string>(
        [
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Status, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Status, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Requests, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Requests, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Requests, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Files, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Files, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Files, PAPAction.Delete).Equals(r)),
        ]
        );

        public static IReadOnlyList<string> Coordinator { get; } = new ReadOnlyCollection<string>(
        [
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Projects, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Projects, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Projects, PAPAction.ViewAll).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Projects, PAPAction.UpdateAll).Equals(r)),

            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Actors, PAPAction.Assign).Equals(r)),


            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Status, PAPAction.UpdateAll).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Status, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Status, PAPAction.View).Equals(r)),

            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Files, PAPAction.Delete).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Files, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Files, PAPAction.View).Equals(r)),

            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.TimeLineComment, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.TimeLineComment, PAPAction.View).Equals(r)),

            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.TimeLine, PAPAction.View).Equals(r)),

            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.Approve).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.ViewAll).Equals(r)),

            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.UserRoles, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.UserRoles, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Tenants, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Tenants, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Votes, PAPAction.ViewAll).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Votes, PAPAction.View).Equals(r)),
        ]
        );

        public static IReadOnlyList<string> Administrator { get; } = new ReadOnlyCollection<string>(
            [
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Permissions, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Permissions, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Roles, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Roles, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Roles, PAPAction.Delete).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Roles, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Tenants, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Tenants, PAPAction.UpdateAll).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Tenants, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.UserRoles, PAPAction.UpdateAll).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.UserRoles, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.UserRoles, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.Approve).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Users, PAPAction.ViewAll).Equals(r)),
            LegacyPermissions.ViewOperations,
            LegacyPermissions.ControlOperations,
            ]
        );

        public static IReadOnlyList<string> Voter { get; } = new ReadOnlyCollection<string>(
        [
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Projects, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Votes, PAPAction.Create).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Votes, PAPAction.Update).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Votes, PAPAction.View).Equals(r)),
            LegacyPermissions.AllPermissions.Single(r => PAPPermissions.NameFor(PAPResource.Files, PAPAction.View).Equals(r)),
        ]
        );
    }
}
