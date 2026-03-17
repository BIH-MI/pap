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

using PAP.Resources;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.Project
{
    public class DetailsProjectRequesterViewModel
    {
        [Display(Name = "Requester", ResourceType = typeof(Resource))]
        public string PersonFullName { get; set; }

        [Display(Name = "Centrum", ResourceType = typeof(Resource))]
        public string Centrum { get; set; }

        public string CentrumOther { get; set; }

        [Display(Name = "Position", ResourceType = typeof(Resource))]
        public string PositionName { get; set; }

        [Display(Name = "Superior", ResourceType = typeof(Resource))]
        public string Superior { get; set; }

        [Display(Name = "SuperiorEmail", ResourceType = typeof(Resource))]
        public string SuperiorEmail { get; set; }

        [Display(Name = "RequesterIsPI", ResourceType = typeof(Resource))]
        public bool RequesterIsPI { get; set; }

        [Display(Name = "Email", ResourceType = typeof(Resource))]
        public string PersonEmail { get; set; }

        [Display(Name = "PhoneNumber", ResourceType = typeof(Resource))]
        public string PersonTelephoneNumber { get; set; }

        public bool IsServicePrincipal { get; set; }
    }
}