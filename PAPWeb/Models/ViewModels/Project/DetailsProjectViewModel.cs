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

using PAP.Web.Models.ViewModels.Abstraction;
using PAP.Web.Models.ViewModels.Committee;
using PAP.Web.Models.ViewModels.Material;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.Project
{
    public class DetailsProjectViewModel : InDepthProjectViewModel
    {
        /** Requester **/
        [Display(Name = "Requester", ResourceType = typeof(Resources.Resource))]
        public DetailsProjectRequesterViewModel Requester { get; set; }

        /** Votes **/
        public List<KeyValuePair<DateTimeOffset, List<VoteViewModel>>> VotesCluster { get; set; } = default!;

        /** Materials **/
        [Display(Name = "Materials", ResourceType = typeof(Resources.Resource))]
        public List<IndexMaterialRequestViewModel> Materials { get; set; }

        /** Sample lists */
        [Display(Name = "SampleFiles", ResourceType = typeof(Resources.Resource))]
        public List<IndexMaterialListRequestViewModel> SampleLists { get; set; }

        [Display(Name = "DataRequest", ResourceType = typeof(Resources.Resource))]
        public List<IndexDataRequestViewModel> Data { get; set; }

        /** Abstractions **/
        [Display(Name = "Abstractions", ResourceType = typeof(Resources.Resource))]
        public List<MaterialAbstractionViewModel> Abstractions { get; set; }

        [Display(Name = "Abstractions", ResourceType = typeof(Resources.Resource))]
        public List<DataAbstractionViewModel> DataAbstraction { get; set; }

        /** Timeline **/
        [Display(Name = "ProjectTimeline", ResourceType = typeof(Resources.Resource))]
        public List<ProjectTimelineViewModel> Timeline { get; set; }
    }
}
