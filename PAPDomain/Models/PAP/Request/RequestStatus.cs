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

namespace PAP.Domain.Models.PAP.Request
{
    public enum RequestStatus : byte
    {
        [Display(Name = "MaterialStatus_Created", ResourceType = typeof(EnumResource))]
        Created,
        [Display(Name = "MaterialStatus_Requested", ResourceType = typeof(EnumResource))]
        Requested,
        [Display(Name = "MaterialStatus_NotAvailable", ResourceType = typeof(EnumResource))]
        NotAvailable,
        [Display(Name = "MaterialStatus_PartiallyDelivered", ResourceType = typeof(EnumResource))]
        PartiallyDelivered,
        [Display(Name = "MaterialStatus_Delivered", ResourceType = typeof(EnumResource))]
        Delivered,
        [Display(Name = "MaterialStatus_Completed", ResourceType = typeof(EnumResource))]
        Completed
    }
}