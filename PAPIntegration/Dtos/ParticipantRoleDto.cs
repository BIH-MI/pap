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
    /// ParticipantRoleDto
    /// </summary>
    public class ParticipantRoleDto
    {
        /// <summary>
        /// Defines Role
        /// </summary>
        public enum RoleEnum
        {
            /// <summary>
            /// Enum PARTICIPATINGSCIENTIST for value: PARTICIPATING_SCIENTIST
            /// </summary>
            PARTICIPATINGSCIENTIST = 1,

            /// <summary>
            /// Enum RESEARCHER for value: RESEARCHER
            /// </summary>
            RESEARCHER = 2,

            /// <summary>
            /// Enum RESPONSIBLESCIENTIST for value: RESPONSIBLE_SCIENTIST
            /// </summary>
            RESPONSIBLESCIENTIST = 3
        }

        /// <summary>
        /// Returns a <see cref="RoleEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static RoleEnum RoleEnumFromString(string value)
        {
            if (value.Equals("PARTICIPATING_SCIENTIST"))
                return RoleEnum.PARTICIPATINGSCIENTIST;

            if (value.Equals("RESEARCHER"))
                return RoleEnum.RESEARCHER;

            if (value.Equals("RESPONSIBLE_SCIENTIST"))
                return RoleEnum.RESPONSIBLESCIENTIST;

            throw new NotImplementedException($"Could not convert value to type RoleEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="RoleEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static RoleEnum? RoleEnumFromStringOrDefault(string value)
        {
            if (value.Equals("PARTICIPATING_SCIENTIST"))
                return RoleEnum.PARTICIPATINGSCIENTIST;

            if (value.Equals("RESEARCHER"))
                return RoleEnum.RESEARCHER;

            if (value.Equals("RESPONSIBLE_SCIENTIST"))
                return RoleEnum.RESPONSIBLESCIENTIST;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="RoleEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string RoleEnumToJsonValue(RoleEnum value)
        {
            if (value == RoleEnum.PARTICIPATINGSCIENTIST)
                return "PARTICIPATING_SCIENTIST";

            if (value == RoleEnum.RESEARCHER)
                return "RESEARCHER";

            if (value == RoleEnum.RESPONSIBLESCIENTIST)
                return "RESPONSIBLE_SCIENTIST";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Gets or Sets Role
        /// </summary>
        [JsonPropertyName("role")]
        public RoleEnum Role { get; set; }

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