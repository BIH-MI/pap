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
    /// PublicationDto
    /// </summary>
    public class PublicationDto
    {
        /// <summary>
        /// Defines Type
        /// </summary>
        public enum TypeEnum
        {
            /// <summary>
            /// Enum JOURNALARTICLE for value: JOURNAL_ARTICLE
            /// </summary>
            JOURNALARTICLE = 1,

            /// <summary>
            /// Enum POSTER for value: POSTER
            /// </summary>
            POSTER = 2,

            /// <summary>
            /// Enum CONFERENCEARTICLE for value: CONFERENCE_ARTICLE
            /// </summary>
            CONFERENCEARTICLE = 3,

            /// <summary>
            /// Enum THESIS for value: THESIS
            /// </summary>
            THESIS = 4,

            /// <summary>
            /// Enum REPORT for value: REPORT
            /// </summary>
            REPORT = 5,

            /// <summary>
            /// Enum OTHER for value: OTHER
            /// </summary>
            OTHER = 6
        }

        /// <summary>
        /// Returns a <see cref="TypeEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static TypeEnum TypeEnumFromString(string value)
        {
            if (value.Equals("JOURNAL_ARTICLE"))
                return TypeEnum.JOURNALARTICLE;

            if (value.Equals("POSTER"))
                return TypeEnum.POSTER;

            if (value.Equals("CONFERENCE_ARTICLE"))
                return TypeEnum.CONFERENCEARTICLE;

            if (value.Equals("THESIS"))
                return TypeEnum.THESIS;

            if (value.Equals("REPORT"))
                return TypeEnum.REPORT;

            if (value.Equals("OTHER"))
                return TypeEnum.OTHER;

            throw new NotImplementedException($"Could not convert value to type TypeEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="TypeEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static TypeEnum? TypeEnumFromStringOrDefault(string value)
        {
            if (value.Equals("JOURNAL_ARTICLE"))
                return TypeEnum.JOURNALARTICLE;

            if (value.Equals("POSTER"))
                return TypeEnum.POSTER;

            if (value.Equals("CONFERENCE_ARTICLE"))
                return TypeEnum.CONFERENCEARTICLE;

            if (value.Equals("THESIS"))
                return TypeEnum.THESIS;

            if (value.Equals("REPORT"))
                return TypeEnum.REPORT;

            if (value.Equals("OTHER"))
                return TypeEnum.OTHER;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="TypeEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string TypeEnumToJsonValue(TypeEnum value)
        {
            if (value == TypeEnum.JOURNALARTICLE)
                return "JOURNAL_ARTICLE";

            if (value == TypeEnum.POSTER)
                return "POSTER";

            if (value == TypeEnum.CONFERENCEARTICLE)
                return "CONFERENCE_ARTICLE";

            if (value == TypeEnum.THESIS)
                return "THESIS";

            if (value == TypeEnum.REPORT)
                return "REPORT";

            if (value == TypeEnum.OTHER)
                return "OTHER";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Gets or Sets Type
        /// </summary>
        [JsonPropertyName("type")]
        public TypeEnum Type { get; set; }

        /// <summary>
        /// Gets or Sets Description
        /// </summary>
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets Authors
        /// </summary>
        [JsonPropertyName("authors")]
        public string Authors { get; set; } = string.Empty;

        /// <summary>
        /// _id to be used for adding tasks. If you like to push a new item into the array: Use \&quot;NEW_ID\&quot; as the value for \&quot;_id\&quot;. Id keeps reference inside the array. Make sure to pass it on update and not to on creation of proposal
        /// </summary>
        /// <value>_id to be used for adding tasks. If you like to push a new item into the array: Use \&quot;NEW_ID\&quot; as the value for \&quot;_id\&quot;. Id keeps reference inside the array. Make sure to pass it on update and not to on creation of proposal</value>
        [JsonPropertyName("_id")]
        public string? Id { get; set; }
    }
}