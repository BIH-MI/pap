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
using PAP.Resources;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.Project
{
    /// <summary>A row of the project overview: only the values the list shows, so the list loads little data.</summary>
    public class IndexProjectViewModel
    {
        public int ID { get; set; }

        [Display(Name = "PublicId", ResourceType = typeof(Resource))]
        public string PublicID { get; set; } = string.Empty;

        [Display(Name = "ProjectName", ResourceType = typeof(Resource))]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Tenant", ResourceType = typeof(Resource))]
        public string Tenant { get; set; } = string.Empty;

        public ProjectStatus Status { get; set; }

        [Display(Name = "CreationDate", ResourceType = typeof(Resource))]
        public DateTimeOffset DateCreated { get; set; }

        [Display(Name = "LastStatusChangeDate", ResourceType = typeof(Resource))]
        public DateTimeOffset LastStatusChangeDate { get; set; }

        [Display(Name = "Centrum", ResourceType = typeof(Resource))]
        public string? Centrum { get; set; }

        [Display(Name = "CentrumOther", ResourceType = typeof(Resource))]
        public string? CentrumOther { get; set; }

        [Display(Name = "Requester", ResourceType = typeof(Resource))]
        public string RequesterPersonFullName { get; set; } = string.Empty;

        public bool IsAccessable { get; set; }

        public bool Isdeletable { get; set; }
    }
}
