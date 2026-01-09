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
using System;
using System.Reflection;
using System.Security;

namespace PAP.Web.Shared.Authorization
{
    public static class PAPAction
    {
        public const string View = nameof(View);
        public const string ViewAll = nameof(ViewAll);
        public const string Create = nameof(Create);
        public const string Update = nameof(Update);
        public const string UpdateAll = nameof(UpdateAll);
        public const string Delete = nameof(Delete);
        public const string Approve = nameof(Approve);
        public const string Assign = nameof(Assign);
    }

    public static class PAPResource
    {
        public const string Files = nameof(Files);
        public const string Roles = nameof(Roles);
        public const string Users = nameof(Users);
        public const string UserRoles = nameof(UserRoles);
        public const string Projects = nameof(Projects);
        public const string Requests = nameof(Requests);
        public const string Votes = nameof(Votes);
        public const string Tenants = nameof(Tenants);
        public const string Status = nameof(Status);
        public const string Actors = nameof(Actors);
        public const string TimeLine = nameof(TimeLine);
        public const string TimeLineComment = nameof(TimeLineComment);
        public const string Abstractions = nameof(Abstractions);
        public const string Permissions = nameof(Permissions);
    }

    public static class PAPPermissions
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


        /** abstractions rights **/
        public const string CreateAbstractions = $"{PAPClaimTypes.Permission}.{PAPResource.Abstractions}.{PAPAction.Create}";
        public const string ViewAbstractions = $"{PAPClaimTypes.Permission}.{PAPResource.Abstractions}.{PAPAction.View}";
        public const string DeleteAbstractions = $"{PAPClaimTypes.Permission}.{PAPResource.Abstractions}.{PAPAction.Delete}";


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

        public static string[] AllPermissions
        {
            get
            {
                return GetAllConstants(typeof(PAPPermissions));
            }
        }

        public static string NameFor(string resource, string action)
        {
            if (!IsValidResource(resource) || !IsValidAction(action))
            {
                throw new ArgumentException("Invalid resource or action");
            }

            return $"{PAPClaimTypes.Permission}.{resource}.{action}";
        }

        private static bool IsValidResource(string resource)
        {
            return IsValidConstant(resource, typeof(PAPResource));
        }

        private static bool IsValidAction(string action)
        {
            return IsValidConstant(action, typeof(PAPAction));
        }

        public static bool IsValidPermission(string permission)
        {
            return IsValidConstant(permission, typeof(PAPPermissions));
        }

        private static bool IsValidConstant(string value, Type type)
        {
            return type
                .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                .ToHashSet()
                .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
                .Select(f => f.GetRawConstantValue())
                .OfType<string>() // converts all non null objects in string
                .Contains(value);
        }

        private static string[] GetAllConstants(Type type)
        {
            return [.. type
                .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                .ToHashSet()
                .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
                .Select(f => f.GetRawConstantValue())
                .OfType<string>()];
        }

        public static string JoinPermissions(params string[] permissions)
        {
            return string.Join(",", permissions);
        }
    }
}