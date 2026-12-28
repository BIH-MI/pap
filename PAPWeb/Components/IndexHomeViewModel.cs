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

namespace PAP.Web.Components
{
    public class NavigationMenuModel
    {
        public bool MaySeeProjects { get; set; }

        public bool MayMakeRequests { get; set; }

        public bool MaySeeCommittee { get; set; }

        public bool MaySeeAdministration { get; set; }

        public bool MaySeeCoordinator { get; set; }

        public bool MayVote { get; set; }

        public int OpenCommitteeAnswers { get; set; }

        public int GivenCommitteeAnswers { get; set; }

        public int OpenCommittees { get; set; }

        public int AcceptedCommittees { get; set; }

        public int RejectedCommittees { get; set; }

        public int AllCommittees { get; set; }

        public int AllProjects { get; set; }

        public int RequestedProjects { get; set; }

        public int InCommitteeProjects { get; set; }

        public int ActiveProjects { get; set; }

        public int ClosedProjects { get; set; }

        public int CompletedProjects { get; set; }

        public int RejectedProjects { get; set; }

        public int UnassignedProjects { get; set; }

        public int AssignedProjects { get; set; }

        /// <summary>Drafts of human requesters returned for correction, assigned to the coordinator (P3).</summary>
        public int ReturnedForCorrection { get; set; }

        public int ExternalProjects { get; set; }

        public int MyProjects { get; set; }

        public int AssignedVotesCoordinator { get; set; }

        public int AssignedVotes { get; set; }

        public int AllAssignedVotes { get; set; }
    }
}