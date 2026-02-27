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

using Microsoft.EntityFrameworkCore;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PAP.Domain.Models.PAP.Committee
{
    [PrimaryKey(nameof(ProjectID), nameof(PersonID), nameof(DateCreated))]
    public class Vote
    {
        [Column("Project_ID", Order = 0)]
        public int ProjectID { get; set; }

        [Column("Person_ID", Order = 1)]
        public int PersonID { get; set; }

        [Column("DateCreated", Order = 2)]
        public DateTimeOffset DateCreated { get; set; }

        public DateTimeOffset? DateVoted { get; set; }

        public VoteStatus Status { get; set; }

        public string? Comment { get; set; }

        public virtual Project Project { get; set; } = default!;

        public virtual Person Person { get; set; } = default!;
    }
}