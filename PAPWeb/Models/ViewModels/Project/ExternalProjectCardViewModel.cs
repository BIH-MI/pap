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

using PAP.Web.Services.ExternalDataService;

namespace PAP.Web.Models.ViewModels.Project
{
    public class ExternalProjectCardViewModel
    {
        public int ProjectId { get; set; }
        public string RecordId { get; set; } = string.Empty;
        public ProjectTransferTarget Target { get; set; }
        public bool? Exists { get; set; }
        public bool? Transferred { get; set; }
        public bool TransferApplicable { get; set; }
        public bool ManualRedCapTransfer { get; set; }
        public bool CanManage { get; set; }
        public bool PrerequisiteSatisfied { get; set; } = true;
        public bool StatusUnavailable { get; set; }
        public bool LinksUnavailable { get; set; }
        public string? ProjectUrl { get; set; }
        public string? ServiceRequestUrl { get; set; }
        public ProjectTransferOutcome? Outcome { get; set; }
        public bool GitLabUnavailable => Target == ProjectTransferTarget.GitLab
            && (!PrerequisiteSatisfied || Exists != true || StatusUnavailable);
        public bool CanRetry => !GitLabUnavailable && PrerequisiteSatisfied && CanManage && TransferApplicable && Transferred == false
            && (Target != ProjectTransferTarget.RedCap || Exists == false)
            && (Target != ProjectTransferTarget.GitLab || Exists == true);
        public bool CanRefresh => !GitLabUnavailable && (Target != ProjectTransferTarget.RedCap || Exists != true)
            && (StatusUnavailable || LinksUnavailable);
        public bool Visible => Target == ProjectTransferTarget.GitLab
            || Exists == true || CanRetry || StatusUnavailable || Outcome.HasValue;
    }
}
