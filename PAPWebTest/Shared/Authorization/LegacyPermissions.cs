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
using PAP.Web.Shared.Claims;
using System.Reflection;

namespace PAP.Web.Shared.Authorization
{
    /// <summary>
    /// Permissions before catalog v2, for tests only. The application removed them with P5 (migration
    /// RemoveLegacyPermissions); the tests use them to rebuild the state before the P1 migration and to show that
    /// legacy permissions grant nothing.
    /// </summary>
    public static class LegacyPermissions
    {
        /** project rights **/
        public const string ViewProjects = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.View}";
        public const string ViewAllProjects = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.ViewAll}";
        public const string UpdateProjects = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.Update}";
        public const string UpdateAllProjects = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.UpdateAll}";
        public const string CreateProjects = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.Create}";

        /** actors rights **/
        public const string AssignActors = $"{PAPClaimTypes.Permission}.{PAPResource.Actors}.{PAPAction.Assign}";

        /** files rights **/
        public const string CreateFiles = $"{PAPClaimTypes.Permission}.{PAPResource.Files}.{PAPAction.Create}";
        public const string ViewFiles = $"{PAPClaimTypes.Permission}.{PAPResource.Files}.{PAPAction.View}";
        public const string DeleteFiles = $"{PAPClaimTypes.Permission}.{PAPResource.Files}.{PAPAction.Delete}";

        /** requests rights **/
        public const string ViewRequests = $"{PAPClaimTypes.Permission}.{PAPResource.Requests}.{PAPAction.View}";
        public const string ViewAllRequests = $"{PAPClaimTypes.Permission}.{PAPResource.Requests}.{PAPAction.ViewAll}";
        public const string UpdateRequests = $"{PAPClaimTypes.Permission}.{PAPResource.Requests}.{PAPAction.Update}";
        public const string UpdateAllRequests = $"{PAPClaimTypes.Permission}.{PAPResource.Requests}.{PAPAction.UpdateAll}";
        public const string CreateRequests = $"{PAPClaimTypes.Permission}.{PAPResource.Requests}.{PAPAction.Create}";

        /** permissions rights **/
        public const string ViewPermissions = $"{PAPClaimTypes.Permission}.{PAPResource.Permissions}.{PAPAction.View}";
        public const string UpdatePermissions = $"{PAPClaimTypes.Permission}.{PAPResource.Permissions}.{PAPAction.Update}";
        public const string CreatePermissions = $"{PAPClaimTypes.Permission}.{PAPResource.Permissions}.{PAPAction.Create}";

        /** tenants rights **/
        public const string ViewTenants = $"{PAPClaimTypes.Permission}.{PAPResource.Tenants}.{PAPAction.View}";
        public const string UpdateTenants = $"{PAPClaimTypes.Permission}.{PAPResource.Tenants}.{PAPAction.Update}";
        public const string UpdateAllTenants = $"{PAPClaimTypes.Permission}.{PAPResource.Tenants}.{PAPAction.UpdateAll}";
        public const string CreateTenants = $"{PAPClaimTypes.Permission}.{PAPResource.Tenants}.{PAPAction.Create}";

        /** roles rights **/
        public const string ViewRoles = $"{PAPClaimTypes.Permission}.{PAPResource.Roles}.{PAPAction.View}";
        public const string UpdateRoles = $"{PAPClaimTypes.Permission}.{PAPResource.Roles}.{PAPAction.Update}";
        public const string CreateRoles = $"{PAPClaimTypes.Permission}.{PAPResource.Roles}.{PAPAction.Create}";
        public const string DeleteRoles = $"{PAPClaimTypes.Permission}.{PAPResource.Roles}.{PAPAction.Delete}";

        /** userRoles rights **/
        public const string ViewUserRoles = $"{PAPClaimTypes.Permission}.{PAPResource.UserRoles}.{PAPAction.View}";
        public const string UpdateUserRoles = $"{PAPClaimTypes.Permission}.{PAPResource.UserRoles}.{PAPAction.Update}";
        public const string UpdateAllUserRoles = $"{PAPClaimTypes.Permission}.{PAPResource.UserRoles}.{PAPAction.UpdateAll}";

        /** users rights **/
        public const string ViewUsers = $"{PAPClaimTypes.Permission}.{PAPResource.Users}.{PAPAction.View}";
        public const string ViewAllUsers = $"{PAPClaimTypes.Permission}.{PAPResource.Users}.{PAPAction.ViewAll}";
        public const string UpdateUsers = $"{PAPClaimTypes.Permission}.{PAPResource.Users}.{PAPAction.Update}";
        public const string CreateUsers = $"{PAPClaimTypes.Permission}.{PAPResource.Users}.{PAPAction.Create}";
        public const string ApproveUsers = $"{PAPClaimTypes.Permission}.{PAPResource.Users}.{PAPAction.Approve}";

        /** timeLine rights **/
        public const string ViewTimeLine = $"{PAPClaimTypes.Permission}.{PAPResource.TimeLine}.{PAPAction.View}";

        /** timeLineComment rights **/
        public const string ViewTimeLineComment = $"{PAPClaimTypes.Permission}.{PAPResource.TimeLineComment}.{PAPAction.View}";
        public const string CreateTimeLineComment = $"{PAPClaimTypes.Permission}.{PAPResource.TimeLineComment}.{PAPAction.Create}";

        /** votes rights **/
        public const string ViewVotes = $"{PAPClaimTypes.Permission}.{PAPResource.Votes}.{PAPAction.View}";
        public const string ViewAllVotes = $"{PAPClaimTypes.Permission}.{PAPResource.Votes}.{PAPAction.ViewAll}";
        public const string UpdateVotes = $"{PAPClaimTypes.Permission}.{PAPResource.Votes}.{PAPAction.Update}";
        public const string CreateVotes = $"{PAPClaimTypes.Permission}.{PAPResource.Votes}.{PAPAction.Create}";

        /** status rights **/
        public const string ViewStatus = $"{PAPClaimTypes.Permission}.{PAPResource.Status}.{PAPAction.View}";
        public const string UpdateStatus = $"{PAPClaimTypes.Permission}.{PAPResource.Status}.{PAPAction.Update}";
        public const string UpdateAllStatus = $"{PAPClaimTypes.Permission}.{PAPResource.Status}.{PAPAction.UpdateAll}";

        /** operations (system administrators only, effective together with the system administrator flag) **/
        public const string ViewOperations = $"{PAPClaimTypes.Permission}.{PAPResource.Operations}.{PAPAction.View}";
        public const string ControlOperations = $"{PAPClaimTypes.Permission}.{PAPResource.Operations}.{PAPAction.Control}";

        public static string[] AllPermissions { get; } = [.. typeof(LegacyPermissions)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!)];

        public static bool IsLegacyPermission(string permission) => AllPermissions.Contains(permission);
    }
}
