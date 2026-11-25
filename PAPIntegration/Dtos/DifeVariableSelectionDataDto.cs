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
    /// DifeVariableSelectionDataDto
    /// </summary>
    public class DifeVariableSelectionDataDto
    {
        /// <summary>
        /// Defines TypeOfUse
        /// </summary>
        public enum TypeOfUseEnum
        {
            /// <summary>
            /// Enum MORBIDITYANALYSIS for value: MORBIDITY_ANALYSIS
            /// </summary>
            MORBIDITYANALYSIS = 1,

            /// <summary>
            /// Enum MORTALITYANALYSIS for value: MORTALITY_ANALYSIS
            /// </summary>
            MORTALITYANALYSIS = 2,

            /// <summary>
            /// Enum OTHER for value: OTHER
            /// </summary>
            OTHER = 3
        }

        /// <summary>
        /// Returns a <see cref="TypeOfUseEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static TypeOfUseEnum TypeOfUseEnumFromString(string value)
        {
            if (value.Equals("MORBIDITY_ANALYSIS"))
                return TypeOfUseEnum.MORBIDITYANALYSIS;

            if (value.Equals("MORTALITY_ANALYSIS"))
                return TypeOfUseEnum.MORTALITYANALYSIS;

            if (value.Equals("OTHER"))
                return TypeOfUseEnum.OTHER;

            throw new NotImplementedException($"Could not convert value to type TypeOfUseEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="TypeOfUseEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static TypeOfUseEnum? TypeOfUseEnumFromStringOrDefault(string value)
        {
            if (value.Equals("MORBIDITY_ANALYSIS"))
                return TypeOfUseEnum.MORBIDITYANALYSIS;

            if (value.Equals("MORTALITY_ANALYSIS"))
                return TypeOfUseEnum.MORTALITYANALYSIS;

            if (value.Equals("OTHER"))
                return TypeOfUseEnum.OTHER;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="TypeOfUseEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string TypeOfUseEnumToJsonValue(TypeOfUseEnum? value)
        {
            if (value == TypeOfUseEnum.MORBIDITYANALYSIS)
                return "MORBIDITY_ANALYSIS";

            if (value == TypeOfUseEnum.MORTALITYANALYSIS)
                return "MORTALITY_ANALYSIS";

            if (value == TypeOfUseEnum.OTHER)
                return "OTHER";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Gets or Sets TypeOfUse
        /// </summary>
        [JsonPropertyName("typeOfUse")]
        public TypeOfUseEnum? TypeOfUse { get; set; }

        /// <summary>
        /// Gets or Sets TypeOfUseExplanation
        /// </summary>
        [JsonPropertyName("typeOfUseExplanation")]
        public string? TypeOfUseExplanation { get; set; }
    }
}