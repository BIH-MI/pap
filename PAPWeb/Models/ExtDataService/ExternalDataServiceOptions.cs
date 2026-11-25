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

namespace PAP.Web.Models.ExtDataService
{
    public class ExternalDataServiceOptions
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string? AccessToken { get; set; }
        public string? PathSegment { get; set; }   // e.g. "projects" or "records"
        public NamespaceOptions? NameSpace { get; set; }

        /// <summary>GitLab only: label of the master issues (default "Project Master").</summary>
        public string? MasterIssueLabel { get; set; }

        /// <summary>GitLab only: title prefix of the master issues (default "Project Master Issue:").</summary>
        public string? MasterIssueTitlePrefix { get; set; }
    }
}