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

using AutoMapper;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Models.ViewModels.Committee;

namespace PAP.Web.Extensions
{
    public static class DomainExtensions
    {
        public static List<KeyValuePair<DateTimeOffset, IEnumerable<VoteViewModel>>> ToVotesCluster(
        this Project src, IRuntimeMapper mapper)
        {
            var clusters = new List<KeyValuePair<DateTimeOffset, IEnumerable<VoteViewModel>>>();

            var timeline = src.Timeline
                .Where(t => t.Status == ProjectStatus.Review
                         || t.Status == ProjectStatus.InCommittee
                         || t.Status == ProjectStatus.Approved
                         || t.Status == ProjectStatus.Rejected)
                .OrderBy(t => t.CreationDate)
                .ToList();

            // All review points followed by InCommittee
            var reviewPoints = timeline
                .Select((t, i) => new { t, i })
                .Where(x => x.t.Status == ProjectStatus.Review
                         && x.i < timeline.Count - 1
                         && timeline[x.i + 1].Status == ProjectStatus.InCommittee)
                .Select(x => x.t.CreationDate)
                .ToList();

            foreach (var start in reviewPoints)
            {
                // End of round: first Approved/Rejected after start or last vote
                var endEvent = timeline.FirstOrDefault(t => t.CreationDate > start
                                                        && (t.Status == ProjectStatus.Approved
                                                            || t.Status == ProjectStatus.Rejected));
                var end = endEvent?.CreationDate ?? src.Votes.Max(v => v.DateCreated);

                var votesInCluster = src.Votes
                    .Where(v => v.DateCreated >= start && v.DateCreated <= end)
                    .OrderBy(v => v.DateCreated)
                    .ToList();

                // Only add cluster if there are votes without a vote date <-- openvotes
                if (votesInCluster.Count != 0 && votesInCluster.Any(v => !v.DateVoted.HasValue))
                {
                    clusters.Add(new KeyValuePair<DateTimeOffset, IEnumerable<VoteViewModel>>(
                        start,
                        mapper.Map<IEnumerable<VoteViewModel>>(votesInCluster)
                    ));
                }
            }

            return clusters;
        }
    }
}