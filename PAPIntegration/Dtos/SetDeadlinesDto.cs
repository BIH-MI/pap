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

using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    /// <summary>
    /// SetDeadlinesDto
    /// </summary>
    public class SetDeadlinesDto
    {
        /// <summary>
        /// A map of due dates with their corresponding deadline values.
        /// </summary>
        /// <value>A map of due dates with their corresponding deadline values.</value>
        /* <example>{&quot;DUE_DAYS_FDPG_CHECK&quot;:null,&quot;DUE_DAYS_LOCATION_CHECK&quot;:null,&quot;DUE_DAYS_LOCATION_CONTRACTING&quot;:null,&quot;DUE_DAYS_EXPECT_DATA_DELIVERY&quot;:null,&quot;DUE_DAYS_DATA_CORRUPT&quot;:null,&quot;DUE_DAYS_FINISHED_PROJECT&quot;:null}</example> */
        [JsonPropertyName("deadlines")]
        public Object? Deadlines { get; set; }
    }
}