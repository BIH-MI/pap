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
    /// ParticipantCategoryOptionalDto
    /// </summary>
    public class ParticipantCategoryOptionalDto
    {
        /// <summary>
        /// Defines Category
        /// </summary>
        public enum CategoryEnum
        {
            /// <summary>
            /// Enum PROJECTLEADER for value: PROJECT_LEADER
            /// </summary>
            PROJECTLEADER = 1,

            /// <summary>
            /// Enum ADDITIONALPROJECTLEADER for value: ADDITIONAL_PROJECT_LEADER
            /// </summary>
            ADDITIONALPROJECTLEADER = 2,

            /// <summary>
            /// Enum DATARECEIVER for value: DATA_RECEIVER
            /// </summary>
            DATARECEIVER = 3,

            /// <summary>
            /// Enum BIOSAMPLERECEIVER for value: BIOSAMPLE_RECEIVER
            /// </summary>
            BIOSAMPLERECEIVER = 4,

            /// <summary>
            /// Enum DATAANDBIOSAMPLERECEIVER for value: DATA_AND_BIOSAMPLE_RECEIVER
            /// </summary>
            DATAANDBIOSAMPLERECEIVER = 5
        }

        /// <summary>
        /// Returns a <see cref="CategoryEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static CategoryEnum CategoryEnumFromString(string value)
        {
            if (value.Equals("PROJECT_LEADER"))
                return CategoryEnum.PROJECTLEADER;

            if (value.Equals("ADDITIONAL_PROJECT_LEADER"))
                return CategoryEnum.ADDITIONALPROJECTLEADER;

            if (value.Equals("DATA_RECEIVER"))
                return CategoryEnum.DATARECEIVER;

            if (value.Equals("BIOSAMPLE_RECEIVER"))
                return CategoryEnum.BIOSAMPLERECEIVER;

            if (value.Equals("DATA_AND_BIOSAMPLE_RECEIVER"))
                return CategoryEnum.DATAANDBIOSAMPLERECEIVER;

            throw new NotImplementedException($"Could not convert value to type CategoryEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="CategoryEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static CategoryEnum? CategoryEnumFromStringOrDefault(string value)
        {
            if (value.Equals("PROJECT_LEADER"))
                return CategoryEnum.PROJECTLEADER;

            if (value.Equals("ADDITIONAL_PROJECT_LEADER"))
                return CategoryEnum.ADDITIONALPROJECTLEADER;

            if (value.Equals("DATA_RECEIVER"))
                return CategoryEnum.DATARECEIVER;

            if (value.Equals("BIOSAMPLE_RECEIVER"))
                return CategoryEnum.BIOSAMPLERECEIVER;

            if (value.Equals("DATA_AND_BIOSAMPLE_RECEIVER"))
                return CategoryEnum.DATAANDBIOSAMPLERECEIVER;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="CategoryEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string CategoryEnumToJsonValue(CategoryEnum value)
        {
            if (value == CategoryEnum.PROJECTLEADER)
                return "PROJECT_LEADER";

            if (value == CategoryEnum.ADDITIONALPROJECTLEADER)
                return "ADDITIONAL_PROJECT_LEADER";

            if (value == CategoryEnum.DATARECEIVER)
                return "DATA_RECEIVER";

            if (value == CategoryEnum.BIOSAMPLERECEIVER)
                return "BIOSAMPLE_RECEIVER";

            if (value == CategoryEnum.DATAANDBIOSAMPLERECEIVER)
                return "DATA_AND_BIOSAMPLE_RECEIVER";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Gets or Sets Category
        /// </summary>
        [JsonPropertyName("category")]
        public CategoryEnum Category { get; set; }

        /// <summary>
        /// _id to be used for adding tasks. Changes will be ignored
        /// </summary>
        /// <value>_id to be used for adding tasks. Changes will be ignored</value>
        [JsonPropertyName("_id")]
        public string? Id { get; set; }

        /// <summary>
        /// Changes will be ignored
        /// </summary>
        /// <value>Changes will be ignored</value>
        [JsonPropertyName("isDone")]
        public bool? IsDone { get; set; }
    }
}