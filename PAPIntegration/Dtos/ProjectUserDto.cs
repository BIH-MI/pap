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
    /// ProjectUserDto
    /// </summary>
    public class ProjectUserDto
    {
        /// <summary>
        /// Defines ProjectUserType
        /// </summary>
        public enum ProjectUserTypeEnum
        {
            /// <summary>
            /// Enum APPLICANTASPRIVATEPERSON for value: APPLICANT_AS_PRIVATE_PERSON
            /// </summary>
            APPLICANTASPRIVATEPERSON = 1,

            /// <summary>
            /// Enum ORGANIZATIONOFPROJECTRESPONSIBLE for value: ORGANIZATION_OF_PROJECT_RESPONSIBLE
            /// </summary>
            ORGANIZATIONOFPROJECTRESPONSIBLE = 2
        }

        /// <summary>
        /// Returns a <see cref="ProjectUserTypeEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static ProjectUserTypeEnum ProjectUserTypeEnumFromString(string value)
        {
            if (value.Equals("APPLICANT_AS_PRIVATE_PERSON"))
                return ProjectUserTypeEnum.APPLICANTASPRIVATEPERSON;

            if (value.Equals("ORGANIZATION_OF_PROJECT_RESPONSIBLE"))
                return ProjectUserTypeEnum.ORGANIZATIONOFPROJECTRESPONSIBLE;

            throw new NotImplementedException($"Could not convert value to type ProjectUserTypeEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="ProjectUserTypeEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static ProjectUserTypeEnum? ProjectUserTypeEnumFromStringOrDefault(string value)
        {
            if (value.Equals("APPLICANT_AS_PRIVATE_PERSON"))
                return ProjectUserTypeEnum.APPLICANTASPRIVATEPERSON;

            if (value.Equals("ORGANIZATION_OF_PROJECT_RESPONSIBLE"))
                return ProjectUserTypeEnum.ORGANIZATIONOFPROJECTRESPONSIBLE;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="ProjectUserTypeEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string ProjectUserTypeEnumToJsonValue(ProjectUserTypeEnum value)
        {
            if (value == ProjectUserTypeEnum.APPLICANTASPRIVATEPERSON)
                return "APPLICANT_AS_PRIVATE_PERSON";

            if (value == ProjectUserTypeEnum.ORGANIZATIONOFPROJECTRESPONSIBLE)
                return "ORGANIZATION_OF_PROJECT_RESPONSIBLE";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Gets or Sets ProjectUserType
        /// </summary>
        [JsonPropertyName("projectUserType")]
        public ProjectUserTypeEnum ProjectUserType { get; set; }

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