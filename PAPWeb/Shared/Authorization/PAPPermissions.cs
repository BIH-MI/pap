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
        public const string Control = nameof(Control);
        public const string ListTenant = nameof(ListTenant);
        public const string Edit = nameof(Edit);
        public const string Submit = nameof(Submit);
        public const string RequestChanges = nameof(RequestChanges);
        public const string BeginVote = nameof(BeginVote);
        public const string Accept = nameof(Accept);
        public const string Reject = nameof(Reject);
        public const string Complete = nameof(Complete);
        public const string Close = nameof(Close);
        public const string Reopen = nameof(Reopen);
        public const string AssignCoordinators = nameof(AssignCoordinators);
        public const string RetryExternalTransfer = nameof(RetryExternalTransfer);
        public const string ViewExternalTransfer = nameof(ViewExternalTransfer);
        public const string Comment = nameof(Comment);
        public const string AssignMembers = nameof(AssignMembers);
        public const string ManageLists = nameof(ManageLists);
        public const string ManageSubstitutes = nameof(ManageSubstitutes);
        public const string SendReminder = nameof(SendReminder);
        public const string ViewOwn = nameof(ViewOwn);
        public const string ViewResults = nameof(ViewResults);
        public const string CastOwn = nameof(CastOwn);
        public const string CastRepresented = nameof(CastRepresented);
        public const string AssignRoles = nameof(AssignRoles);
        public const string AssignTenants = nameof(AssignTenants);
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
        public const string Permissions = nameof(Permissions);
        public const string Operations = nameof(Operations);
        public const string Integration = nameof(Integration);
        public const string ProjectAttachments = nameof(ProjectAttachments);
        public const string ProjectInternalComment = nameof(ProjectInternalComment);
        public const string ProjectInternal = nameof(ProjectInternal);
        public const string Timeline = nameof(Timeline);
        public const string TimelineComment = nameof(TimelineComment);
        public const string Committee = nameof(Committee);
        public const string CommitteeComment = nameof(CommitteeComment);
    }

    /// <summary>
    /// Permission catalog v2 (F15): the only permissions the application checks and the only values a role can hold
    /// in the role editor. Permissions describe what may be done; relation, status and tenant are checked separately.
    /// System functions (roles, permissions, tenant description, worker) are not permissions but require the system
    /// administrator flag.
    /// </summary>
    public static class PAPPermissions
    {
        public static class Projects
        {
            public const string View = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.View}";
            public const string ListTenant = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.ListTenant}";
            public const string Create = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.Create}";
            public const string Delete = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.Delete}";
            public const string Edit = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.Edit}";
            public const string Submit = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.Submit}";
            public const string RequestChanges = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.RequestChanges}";
            public const string BeginVote = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.BeginVote}";
            public const string Accept = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.Accept}";
            public const string Reject = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.Reject}";
            public const string Complete = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.Complete}";
            public const string Close = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.Close}";
            public const string Reopen = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.Reopen}";
            public const string AssignCoordinators = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.AssignCoordinators}";
            public const string RetryExternalTransfer = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.RetryExternalTransfer}";
            public const string ViewExternalTransfer = $"{PAPClaimTypes.Permission}.{PAPResource.Projects}.{PAPAction.ViewExternalTransfer}";
        }

        public static class Integration
        {
            public const string Create = $"{PAPClaimTypes.Permission}.{PAPResource.Integration}.{PAPAction.Create}";
            public const string Submit = $"{PAPClaimTypes.Permission}.{PAPResource.Integration}.{PAPAction.Submit}";
        }

        public static class ProjectAttachments
        {
            public const string View = $"{PAPClaimTypes.Permission}.{PAPResource.ProjectAttachments}.{PAPAction.View}";
            public const string Edit = $"{PAPClaimTypes.Permission}.{PAPResource.ProjectAttachments}.{PAPAction.Edit}";
        }

        public static class ProjectInternalComment
        {
            public const string View = $"{PAPClaimTypes.Permission}.{PAPResource.ProjectInternalComment}.{PAPAction.View}";
        }

        public static class ProjectInternal
        {
            public const string Comment = $"{PAPClaimTypes.Permission}.{PAPResource.ProjectInternal}.{PAPAction.Comment}";
        }

        public static class Timeline
        {
            public const string View = $"{PAPClaimTypes.Permission}.{PAPResource.Timeline}.{PAPAction.View}";
        }

        public static class TimelineComment
        {
            public const string View = $"{PAPClaimTypes.Permission}.{PAPResource.TimelineComment}.{PAPAction.View}";
        }

        public static class Committee
        {
            public const string AssignMembers = $"{PAPClaimTypes.Permission}.{PAPResource.Committee}.{PAPAction.AssignMembers}";
            public const string ManageLists = $"{PAPClaimTypes.Permission}.{PAPResource.Committee}.{PAPAction.ManageLists}";
            public const string ManageSubstitutes = $"{PAPClaimTypes.Permission}.{PAPResource.Committee}.{PAPAction.ManageSubstitutes}";
            public const string SendReminder = $"{PAPClaimTypes.Permission}.{PAPResource.Committee}.{PAPAction.SendReminder}";
            public const string Comment = $"{PAPClaimTypes.Permission}.{PAPResource.Committee}.{PAPAction.Comment}";
        }

        public static class CommitteeComment
        {
            public const string View = $"{PAPClaimTypes.Permission}.{PAPResource.CommitteeComment}.{PAPAction.View}";
        }

        public static class Votes
        {
            public const string ViewOwn = $"{PAPClaimTypes.Permission}.{PAPResource.Votes}.{PAPAction.ViewOwn}";
            public const string ViewResults = $"{PAPClaimTypes.Permission}.{PAPResource.Votes}.{PAPAction.ViewResults}";
            public const string CastOwn = $"{PAPClaimTypes.Permission}.{PAPResource.Votes}.{PAPAction.CastOwn}";
            public const string CastRepresented = $"{PAPClaimTypes.Permission}.{PAPResource.Votes}.{PAPAction.CastRepresented}";
        }

        public static class Users
        {
            public const string View = $"{PAPClaimTypes.Permission}.{PAPResource.Users}.{PAPAction.View}";
            public const string Create = $"{PAPClaimTypes.Permission}.{PAPResource.Users}.{PAPAction.Create}";
            public const string Edit = $"{PAPClaimTypes.Permission}.{PAPResource.Users}.{PAPAction.Edit}";
            public const string Approve = $"{PAPClaimTypes.Permission}.{PAPResource.Users}.{PAPAction.Approve}";
            public const string AssignRoles = $"{PAPClaimTypes.Permission}.{PAPResource.Users}.{PAPAction.AssignRoles}";
            public const string AssignTenants = $"{PAPClaimTypes.Permission}.{PAPResource.Users}.{PAPAction.AssignTenants}";
        }

        public static class Tenants
        {
            public const string View = $"{PAPClaimTypes.Permission}.{PAPResource.Tenants}.{PAPAction.View}";
        }

        public static string[] AllPermissions { get; } = [.. typeof(PAPPermissions)
            .GetNestedTypes(BindingFlags.Public)
            .SelectMany(t => t.GetFields(BindingFlags.Public | BindingFlags.Static))
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!)];

        /// <summary>Resource key of the description shown in the role editor, e.g. <c>Permission_Projects_View</c>.</summary>
        public static string DescriptionKey(string permission) => permission.Replace('.', '_');

        /// <summary>Resource part of a permission, e.g. <c>Projects</c> for <c>Permission.Projects.View</c>.</summary>
        public static string ResourceOf(string permission) => permission.Split('.')[1];

        public static string NameFor(string resource, string action)
        {
            if (!IsValidConstant(resource, typeof(PAPResource)) || !IsValidConstant(action, typeof(PAPAction)))
            {
                throw new ArgumentException("Invalid resource or action");
            }

            return $"{PAPClaimTypes.Permission}.{resource}.{action}";
        }

        /// <summary>True for permissions of catalog v2 only.</summary>
        public static bool IsValidPermission(string permission) => AllPermissions.Contains(permission);

        private static bool IsValidConstant(string value, Type type)
        {
            return type
                .GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(f => f.IsLiteral && f.FieldType == typeof(string))
                .Select(f => f.GetRawConstantValue())
                .OfType<string>()
                .Contains(value);
        }

        public static string JoinPermissions(params string[] permissions)
        {
            return string.Join(",", permissions);
        }
    }
}
