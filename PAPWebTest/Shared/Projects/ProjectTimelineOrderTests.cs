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

using PAP.Domain.Models.PAP.Request;

namespace PAP.Web.Test.Shared.Projects
{
    /// <summary>The database returns the timeline unordered; the latest entry follows the creation date.</summary>
    public class ProjectTimelineOrderTests
    {
        private static readonly DateTimeOffset Day = new(2026, 10, 13, 10, 0, 0, TimeSpan.Zero);

        // Physical order as found for a reopened project: the newest entries are not at the end.
        private static Project Project() => new()
        {
            Timeline =
            [
                Entry(397, ProjectStatus.Draft, Day.AddDays(-160)),
                Entry(468, ProjectStatus.Approved, Day.AddDays(21), "genehmigt"),
                Entry(471, ProjectStatus.Review, Day.AddDays(21).AddMinutes(4), "neu eingereicht"),
                Entry(445, ProjectStatus.InCommittee, Day.AddDays(-6)),
                Entry(449, ProjectStatus.InCommittee, Day, "alt"),
            ]
        };

        [Fact]
        public void LatestTimelineEntry_FollowsTheCreationDate() =>
            Assert.Equal(471, Project().LatestTimelineEntry?.ID);

        [Fact]
        public void LatestTimelineEntry_BreaksTiesByID()
        {
            var project = new Project { Timeline = [Entry(12, ProjectStatus.Review, Day), Entry(11, ProjectStatus.Draft, Day)] };
            Assert.Equal(12, project.LatestTimelineEntry?.ID);
        }

        [Fact]
        public void LatestTimelineEntry_IsNullWithoutTimeline() =>
            Assert.Null(new Project { Timeline = [] }.LatestTimelineEntry);

        [Fact]
        public void DateInCommittee_IsTheLatestCommitteeEntry() =>
            Assert.Equal(Day, Project().DateInCommittee);

        private static ProjectTimeline Entry(int id, ProjectStatus status, DateTimeOffset date, string? comment = null) =>
            new() { ID = id, Status = status, CreationDate = date, Comment = comment };
    }
}
