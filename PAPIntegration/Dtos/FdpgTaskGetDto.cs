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
    /// FdpgTaskGetDto
    /// </summary>
    public class FdpgTaskGetDto
    {
        /// <summary>
        /// Defines Type
        /// </summary>
        public enum TypeEnum
        {
            /// <summary>
            /// Enum COMMENT for value: COMMENT
            /// </summary>
            COMMENT = 1,

            /// <summary>
            /// Enum CONDITIONAPPROVAL for value: CONDITION_APPROVAL
            /// </summary>
            CONDITIONAPPROVAL = 2,

            /// <summary>
            /// Enum UACAPPROVALCOMPLETE for value: UAC_APPROVAL_COMPLETE
            /// </summary>
            UACAPPROVALCOMPLETE = 3,

            /// <summary>
            /// Enum DATAAMOUNTREACHED for value: DATA_AMOUNT_REACHED
            /// </summary>
            DATAAMOUNTREACHED = 4,

            /// <summary>
            /// Enum CONTRACTCOMPLETE for value: CONTRACT_COMPLETE
            /// </summary>
            CONTRACTCOMPLETE = 5,

            /// <summary>
            /// Enum DUEDATEREACHED for value: DUE_DATE_REACHED
            /// </summary>
            DUEDATEREACHED = 6
        }

        /// <summary>
        /// Returns a <see cref="TypeEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static TypeEnum TypeEnumFromString(string value)
        {
            if (value.Equals("COMMENT"))
                return TypeEnum.COMMENT;

            if (value.Equals("CONDITION_APPROVAL"))
                return TypeEnum.CONDITIONAPPROVAL;

            if (value.Equals("UAC_APPROVAL_COMPLETE"))
                return TypeEnum.UACAPPROVALCOMPLETE;

            if (value.Equals("DATA_AMOUNT_REACHED"))
                return TypeEnum.DATAAMOUNTREACHED;

            if (value.Equals("CONTRACT_COMPLETE"))
                return TypeEnum.CONTRACTCOMPLETE;

            if (value.Equals("DUE_DATE_REACHED"))
                return TypeEnum.DUEDATEREACHED;

            throw new NotImplementedException($"Could not convert value to type TypeEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="TypeEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static TypeEnum? TypeEnumFromStringOrDefault(string value)
        {
            if (value.Equals("COMMENT"))
                return TypeEnum.COMMENT;

            if (value.Equals("CONDITION_APPROVAL"))
                return TypeEnum.CONDITIONAPPROVAL;

            if (value.Equals("UAC_APPROVAL_COMPLETE"))
                return TypeEnum.UACAPPROVALCOMPLETE;

            if (value.Equals("DATA_AMOUNT_REACHED"))
                return TypeEnum.DATAAMOUNTREACHED;

            if (value.Equals("CONTRACT_COMPLETE"))
                return TypeEnum.CONTRACTCOMPLETE;

            if (value.Equals("DUE_DATE_REACHED"))
                return TypeEnum.DUEDATEREACHED;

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
            if (value == TypeEnum.COMMENT)
                return "COMMENT";

            if (value == TypeEnum.CONDITIONAPPROVAL)
                return "CONDITION_APPROVAL";

            if (value == TypeEnum.UACAPPROVALCOMPLETE)
                return "UAC_APPROVAL_COMPLETE";

            if (value == TypeEnum.DATAAMOUNTREACHED)
                return "DATA_AMOUNT_REACHED";

            if (value == TypeEnum.CONTRACTCOMPLETE)
                return "CONTRACT_COMPLETE";

            if (value == TypeEnum.DUEDATEREACHED)
                return "DUE_DATE_REACHED";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Gets or Sets Type
        /// </summary>
        [JsonPropertyName("type")]
        public TypeEnum Type { get; set; }

        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        [JsonPropertyName("_id")]
        public string Id { get; set; }
    }
}