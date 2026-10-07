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

using static PAP.Web.Shared.Projects.ProjectMachine;
using PAP.Domain.Models.PAP.Request;

namespace PAP.Web.Models.ViewModels.Project
{
    public class SetProjectStatusViewModel
    {
        public ProjectTriggers Trigger { get; set; }
        public string? Comment { get; set; }
        public ProjectStatus? ExpectedStatus { get; set; }
        public int? ExpectedTimelineId { get; set; }
    }
}
