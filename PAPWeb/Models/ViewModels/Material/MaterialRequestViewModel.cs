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

using PAP.Domain.Models.PAP.Files;
using PAP.Resources;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.Material
{
    public class MaterialListRequestViewModel : BaseRequestViewModel
    {
        [Display(Name = "SampleFile", ResourceType = typeof(Resource))]
        public PAPFile SampleFile { get; set; } = default!;

        [Display(Name = "SampleFile", ResourceType = typeof(Resource))]
        public string SampleFileName { get; set; } = default!;

        public int FileId { get; set; }
    }
}