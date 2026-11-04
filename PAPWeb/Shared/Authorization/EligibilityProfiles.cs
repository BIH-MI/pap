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
    /// Named permission sets that make a person eligible for a process function in a tenant (4.3, E-3). Eligibility is
    /// derived from the effective permissions, never from role names, and decided by one rule everywhere: selection
    /// lists, assignments, notifications and later the replacement of coordinators and committee members (P4).
    /// Core sets on purpose, so that adjusting a role does not silently make all coordinators ineligible.
    /// </summary>
    public static class EligibilityProfiles
    {
        /// <summary>Coordinator (K): reads the tenant and decides on requests.</summary>
        public static IReadOnlyList<string> Coordinator { get; } =
        [
            PAPPermissions.Projects.View,
            PAPPermissions.Projects.ListTenant,
            PAPPermissions.Projects.RequestChanges,
            PAPPermissions.Projects.Accept,
            PAPPermissions.Projects.Reject,
        ];

        /// <summary>Committee member (G): reads the project and votes.</summary>
        public static IReadOnlyList<string> CommitteeMember { get; } =
        [
            PAPPermissions.Projects.View,
            PAPPermissions.Votes.CastOwn,
        ];
    }
}
