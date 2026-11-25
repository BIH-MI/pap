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

namespace PAP.Web.Models.GitLab
{
    public class UpdateIssueModel
    {
        public required string Tttle { get; set; }
        public required string description { get; set; }
        public required string state_event { get; set; }
        public required string labels { get; set; }
        public required string add_labels { get; set; }
        public required string remove_labels { get; set; }
        public required int[] assignee_ids { get; set; }
        public int milestone_id { get; set; }
        public required string due_date { get; set; }
        public bool confidential { get; set; }
        public int weight { get; set; }
        public bool discussion_locked { get; set; }
        public int epic_id { get; set; }
        public required string issue_type { get; set; }
        public int relative_position { get; set; }
    }
}