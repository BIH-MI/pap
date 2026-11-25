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
    /// DeclineReasonDto
    /// </summary>
    public class DeclineReasonDto
    {
        /// <summary>
        /// Defines Type
        /// </summary>
        public enum TypeEnum
        {
            /// <summary>
            /// Enum DIZAPPROVE for value: DIZ_APPROVE
            /// </summary>
            DIZAPPROVE = 1,

            /// <summary>
            /// Enum UACAPPROVE for value: UAC_APPROVE
            /// </summary>
            UACAPPROVE = 2,

            /// <summary>
            /// Enum LOCATIONSIGN for value: LOCATION_SIGN
            /// </summary>
            LOCATIONSIGN = 3,

            /// <summary>
            /// Enum FDPGUNSELECTED for value: FDPG_UNSELECTED
            /// </summary>
            FDPGUNSELECTED = 4
        }

        /// <summary>
        /// Returns a <see cref="TypeEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static TypeEnum TypeEnumFromString(string value)
        {
            if (value.Equals("DIZ_APPROVE"))
                return TypeEnum.DIZAPPROVE;

            if (value.Equals("UAC_APPROVE"))
                return TypeEnum.UACAPPROVE;

            if (value.Equals("LOCATION_SIGN"))
                return TypeEnum.LOCATIONSIGN;

            if (value.Equals("FDPG_UNSELECTED"))
                return TypeEnum.FDPGUNSELECTED;

            throw new NotImplementedException($"Could not convert value to type TypeEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="TypeEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static TypeEnum? TypeEnumFromStringOrDefault(string value)
        {
            if (value.Equals("DIZ_APPROVE"))
                return TypeEnum.DIZAPPROVE;

            if (value.Equals("UAC_APPROVE"))
                return TypeEnum.UACAPPROVE;

            if (value.Equals("LOCATION_SIGN"))
                return TypeEnum.LOCATIONSIGN;

            if (value.Equals("FDPG_UNSELECTED"))
                return TypeEnum.FDPGUNSELECTED;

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
            if (value == TypeEnum.DIZAPPROVE)
                return "DIZ_APPROVE";

            if (value == TypeEnum.UACAPPROVE)
                return "UAC_APPROVE";

            if (value == TypeEnum.LOCATIONSIGN)
                return "LOCATION_SIGN";

            if (value == TypeEnum.FDPGUNSELECTED)
                return "FDPG_UNSELECTED";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Gets or Sets Type
        /// </summary>
        [JsonPropertyName("type")]
        public TypeEnum Type { get; set; }

        /// <summary>
        /// Gets or Sets Reason
        /// </summary>
        [JsonPropertyName("reason")]
        public string Reason { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets Location
        /// </summary>
        [JsonPropertyName("location")]
        public string Location { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets CreatedAt
        /// </summary>
        [JsonPropertyName("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }

        /// <summary>
        /// Gets or Sets Owner
        /// </summary>
        [JsonPropertyName("owner")]
        public Owner? Owner { get; set; }

        /// <summary>
        /// Gets or Sets IsLate
        /// </summary>
        [JsonPropertyName("isLate")]
        public bool? IsLate { get; set; }
    }
}