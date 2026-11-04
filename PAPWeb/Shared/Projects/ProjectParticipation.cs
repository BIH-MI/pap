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
using PAP.Domain.Models.PAP.Request;

namespace PAP.Web.Shared.Projects
{
    /// <summary>
    /// Relations of the current user to a project. Identification by e-mail as in the existing project filters;
    /// switching to stable principal ids is part of the central access service (P1).
    /// </summary>
    public static class ProjectParticipation
    {
        public static bool IsRequester(Project project, ClaimsPrincipal user) =>
            SameEmail(project.Requester?.Email, user);

        public static bool IsCoordinator(Project project, ClaimsPrincipal user) =>
            SameEmail(project.PrimaryCoordinator?.Email, user) || SameEmail(project.SecondaryCoordinator?.Email, user);

        public static bool IsCommitteeMember(Project project, ClaimsPrincipal user) =>
            project.CommitteeMembers.Any(m => SameEmail(m?.Email, user));

        public static bool HasVoted(Project project, ClaimsPrincipal user) =>
            project.Votes.Any(v => SameEmail(v?.Person?.Email, user));

        /// <summary>Requester, assigned coordinator, current committee member or a person who voted on the project.</summary>
        public static bool IsParticipant(Project project, ClaimsPrincipal user) =>
            IsRequester(project, user) || IsCoordinator(project, user) || IsCommitteeMember(project, user) || HasVoted(project, user);

        private static bool SameEmail(string? email, ClaimsPrincipal user)
        {
            var name = user.Identity?.Name;
            return !string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(name)
                && string.Equals(email, name, StringComparison.OrdinalIgnoreCase);
        }
    }
}
