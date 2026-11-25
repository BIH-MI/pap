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
    /// BiosampleDto
    /// </summary>
    public class BiosampleDto
    {
        /// <summary>
        /// Defines Type
        /// </summary>
        public enum TypeEnum
        {
            /// <summary>
            /// Enum FLUID for value: FLUID
            /// </summary>
            FLUID = 1,

            /// <summary>
            /// Enum TISSUE for value: TISSUE
            /// </summary>
            TISSUE = 2,

            /// <summary>
            /// Enum DRIVATIVE for value: DRIVATIVE
            /// </summary>
            DRIVATIVE = 3
        }

        /// <summary>
        /// Returns a <see cref="TypeEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static TypeEnum TypeEnumFromString(string value)
        {
            if (value.Equals("FLUID"))
                return TypeEnum.FLUID;

            if (value.Equals("TISSUE"))
                return TypeEnum.TISSUE;

            if (value.Equals("DRIVATIVE"))
                return TypeEnum.DRIVATIVE;

            throw new NotImplementedException($"Could not convert value to type TypeEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="TypeEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static TypeEnum? TypeEnumFromStringOrDefault(string value)
        {
            if (value.Equals("FLUID"))
                return TypeEnum.FLUID;

            if (value.Equals("TISSUE"))
                return TypeEnum.TISSUE;

            if (value.Equals("DRIVATIVE"))
                return TypeEnum.DRIVATIVE;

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
            if (value == TypeEnum.FLUID)
                return "FLUID";

            if (value == TypeEnum.TISSUE)
                return "TISSUE";

            if (value == TypeEnum.DRIVATIVE)
                return "DRIVATIVE";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Gets or Sets Type
        /// </summary>
        [JsonPropertyName("type")]
        public TypeEnum Type { get; set; }

        /// <summary>
        /// Defines SampleCode
        /// </summary>
        public enum SampleCodeEnum
        {
            /// <summary>
            /// Enum SNOMED for value: SNOMED
            /// </summary>
            SNOMED = 1,

            /// <summary>
            /// Enum SPREC for value: SPREC
            /// </summary>
            SPREC = 2
        }

        /// <summary>
        /// Returns a <see cref="SampleCodeEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static SampleCodeEnum SampleCodeEnumFromString(string value)
        {
            if (value.Equals("SNOMED"))
                return SampleCodeEnum.SNOMED;

            if (value.Equals("SPREC"))
                return SampleCodeEnum.SPREC;

            throw new NotImplementedException($"Could not convert value to type SampleCodeEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="SampleCodeEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static SampleCodeEnum? SampleCodeEnumFromStringOrDefault(string value)
        {
            if (value.Equals("SNOMED"))
                return SampleCodeEnum.SNOMED;

            if (value.Equals("SPREC"))
                return SampleCodeEnum.SPREC;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="SampleCodeEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string SampleCodeEnumToJsonValue(SampleCodeEnum? value)
        {
            if (value == SampleCodeEnum.SNOMED)
                return "SNOMED";

            if (value == SampleCodeEnum.SPREC)
                return "SPREC";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Gets or Sets TypeDetails
        /// </summary>
        [JsonPropertyName("typeDetails")]
        public string TypeDetails { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets Count
        /// </summary>
        [JsonPropertyName("count")]
        public string Count { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets Parameter
        /// </summary>
        [JsonPropertyName("parameter")]
        public string Parameter { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets Requirements
        /// </summary>
        [JsonPropertyName("requirements")]
        public string Requirements { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets SampleCode
        /// </summary>
        [JsonPropertyName("sampleCode")]
        public List<BiosampleDto.SampleCodeEnum> SampleCode { get; set; } = new();

        /// <summary>
        /// Gets or Sets Method
        /// </summary>
        [JsonPropertyName("method")]
        public string Method { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets ExternalLabTransferDetails
        /// </summary>
        [JsonPropertyName("externalLabTransferDetails")]
        public string ExternalLabTransferDetails { get; set; } = string.Empty;

        /// <summary>
        /// _id to be used for adding tasks. If you like to push a new item into the array: Use \&quot;NEW_ID\&quot; as the value for \&quot;_id\&quot;. Id keeps reference inside the array. Make sure to pass it on update and not to on creation of proposal
        /// </summary>
        /// <value>_id to be used for adding tasks. If you like to push a new item into the array: Use \&quot;NEW_ID\&quot; as the value for \&quot;_id\&quot;. Id keeps reference inside the array. Make sure to pass it on update and not to on creation of proposal</value>
        [JsonPropertyName("_id")]
        public string? Id { get; set; }

        /// <summary>
        /// Gets or Sets OptionalBiosample
        /// </summary>
        [JsonPropertyName("optionalBiosample")]
        public bool OptionalBiosample { get; set; }

        /// <summary>
        /// Gets or Sets ExternalLabTransfer
        /// </summary>
        [JsonPropertyName("externalLabTransfer")]
        public bool ExternalLabTransfer { get; set; }
    }
}