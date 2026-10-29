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
    public class DetailsCommitteeViewModel : BaseCommitteeViewModel
    {
        public DetailsCommitteeViewModel()
        {
            LastVotes = [];
            CommitteeComments = [];
        }

        public DateTimeOffset? VoteDeadline { get; set; }

        public List<VoteViewModel> LastVotes { get; set; }

        public List<KeyValuePair<DateTimeOffset, List<VoteViewModel>>> VotesCluster { get; set; } = default!;

        public List<CommitteeCommentViewModel> CommitteeComments { get; set; }

        public CreateVoteViewModel? UserVote { get; set; }

        public CreateCommitteeCommentViewModel? UserComment { get; set; }

        /// <summary>Assigned coordinator or current committee member who may write in the committee discussion.</summary>
        public bool CanComment { get; set; }

        /// <summary>Participants who can be mentioned in the discussion, named without academic title.</summary>
        public List<MentionViewModel> Mentionable { get; set; } = [];
    }

    public record MentionViewModel(int PersonId, string Name);
}