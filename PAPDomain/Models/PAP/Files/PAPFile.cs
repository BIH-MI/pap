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
using PAP.Domain.Models.PAP.User;
using System.ComponentModel.DataAnnotations;

namespace PAP.Domain.Models.PAP.Files
{
    public class PAPFile
    {
        public int ID { get; set; }
        [StringLength(255)]
        public string FileName { get; set; } = default!;
        [StringLength(100)]
        public string ContentType { get; set; } = default!;
        public byte[] Content { get; set; } = default!;
        public FileType FileType { get; set; }
        public DateTimeOffset UploadDate { get; set; }

        public virtual Project Project { get; set; } = default!;
        public virtual Person UploaderPerson { get; set; } = default!;
    }
}