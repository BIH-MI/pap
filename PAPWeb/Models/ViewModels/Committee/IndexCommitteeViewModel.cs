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

using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.Committee
{
    public class IndexCommitteeViewModel : BaseCommitteeViewModel
    {
        [Display(Name = "ApprovalDate", ResourceType = typeof(Resources.Resource))]
        public DateTimeOffset? DateApproved { get; set; }

        public bool IsAccessable { get; set; }

        public bool CurrentUserVoted { get; set; }

        public bool CurrentUserCoordinator { get; set; }

        public bool CurrentUserComittee { get; set; }

        /// <summary>Votes of the current voting round, answered or open.</summary>
        public int VotesTotal { get; set; }

        /// <summary>Answered votes of the current voting round.</summary>
        public int VotesAnswered => VotesTotal - OpenAnswers;
    }
}