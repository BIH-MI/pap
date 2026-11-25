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
    public class ExternalProjectResult<T>
    {
        /// <summary>
        /// The unique ID assigned by the external system.
        /// </summary>
        public string ExternalId { get; set; } = string.Empty;

        /// <summary>
        /// Indicates whether the operation was successful.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Error message if <see cref="Success"/> = false.
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// The actual result object from the external system.
        /// </summary>
        public T? Data { get; set; }

        /// <summary>
        /// Optional additional data returned by the external system.
        /// </summary>
        public Dictionary<string, object>? Metadata { get; set; }
    }
}