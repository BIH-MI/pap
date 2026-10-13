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

namespace PAP.Web.Services.ExternalDataService
{
    public sealed class ExternalIntegrationAvailability(bool redCapEnabled, bool gitLabEnabled)
    {
        public bool RedCapEnabled { get; } = redCapEnabled;
        // GitLab master issues are provisioned only after a REDCap record exists.
        public bool GitLabEnabled { get; } = redCapEnabled && gitLabEnabled;

        public bool IsEnabled(ProjectTransferTarget target) => target switch
        {
            ProjectTransferTarget.RedCap => RedCapEnabled,
            ProjectTransferTarget.GitLab => GitLabEnabled,
            _ => false
        };
    }
}
