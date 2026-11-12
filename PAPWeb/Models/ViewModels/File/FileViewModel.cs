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
using System.Globalization;

namespace PAP.Web.Models.ViewModels.File
{
    public class FileViewModel
    {
        public FileType FileType { get; set; }
        public string Name { get; set; }
        public string Id { get; set; }
        public string LabelColor { get; set; }
        public long SizeBytes { get; set; }

        /// <summary>Label without remove button, e.g. for files of the FDPG import.</summary>
        public bool ReadOnly { get; set; }

        /// <summary>Optional tooltip of the label.</summary>
        public string? Hint { get; set; }
        public string SizeMbString =>
            string.Format(CultureInfo.CurrentUICulture, "{0:0.0} MB", SizeBytes / 1024d / 1024d);
    }
}