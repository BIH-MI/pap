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
    /// Owner
    /// </summary>
    public class Owner
    {
        /// <summary>
        /// Defines Role
        /// </summary>
        public enum RoleEnum
        {
            /// <summary>
            /// Enum Admin for value: Admin
            /// </summary>
            Admin = 1,

            /// <summary>
            /// Enum FdpgMember for value: FdpgMember
            /// </summary>
            FdpgMember = 2,

            /// <summary>
            /// Enum DataSourceMember for value: DataSourceMember
            /// </summary>
            DataSourceMember = 3,

            /// <summary>
            /// Enum Researcher for value: Researcher
            /// </summary>
            Researcher = 4,

            /// <summary>
            /// Enum DizMember for value: DizMember
            /// </summary>
            DizMember = 5,

            /// <summary>
            /// Enum UacMember for value: UacMember
            /// </summary>
            UacMember = 6,

            /// <summary>
            /// Enum RegisteringMember for value: RegisteringMember
            /// </summary>
            RegisteringMember = 7,

            /// <summary>
            /// Enum DataManagementOffice for value: DataManagementOffice
            /// </summary>
            DataManagementOffice = 8
        }

        /// <summary>
        /// Returns a <see cref="RoleEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static RoleEnum RoleEnumFromString(string value)
        {
            if (value.Equals("Admin"))
                return RoleEnum.Admin;

            if (value.Equals("FdpgMember"))
                return RoleEnum.FdpgMember;

            if (value.Equals("DataSourceMember"))
                return RoleEnum.DataSourceMember;

            if (value.Equals("Researcher"))
                return RoleEnum.Researcher;

            if (value.Equals("DizMember"))
                return RoleEnum.DizMember;

            if (value.Equals("UacMember"))
                return RoleEnum.UacMember;

            if (value.Equals("RegisteringMember"))
                return RoleEnum.RegisteringMember;

            if (value.Equals("DataManagementOffice"))
                return RoleEnum.DataManagementOffice;

            throw new NotImplementedException($"Could not convert value to type RoleEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="RoleEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static RoleEnum? RoleEnumFromStringOrDefault(string value)
        {
            if (value.Equals("Admin"))
                return RoleEnum.Admin;

            if (value.Equals("FdpgMember"))
                return RoleEnum.FdpgMember;

            if (value.Equals("DataSourceMember"))
                return RoleEnum.DataSourceMember;

            if (value.Equals("Researcher"))
                return RoleEnum.Researcher;

            if (value.Equals("DizMember"))
                return RoleEnum.DizMember;

            if (value.Equals("UacMember"))
                return RoleEnum.UacMember;

            if (value.Equals("RegisteringMember"))
                return RoleEnum.RegisteringMember;

            if (value.Equals("DataManagementOffice"))
                return RoleEnum.DataManagementOffice;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="RoleEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string RoleEnumToJsonValue(RoleEnum? value)
        {
            if (value == RoleEnum.Admin)
                return "Admin";

            if (value == RoleEnum.FdpgMember)
                return "FdpgMember";

            if (value == RoleEnum.DataSourceMember)
                return "DataSourceMember";

            if (value == RoleEnum.Researcher)
                return "Researcher";

            if (value == RoleEnum.DizMember)
                return "DizMember";

            if (value == RoleEnum.UacMember)
                return "UacMember";

            if (value == RoleEnum.RegisteringMember)
                return "RegisteringMember";

            if (value == RoleEnum.DataManagementOffice)
                return "DataManagementOffice";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Gets or Sets Role
        /// </summary>
        [JsonPropertyName("role")]
        public RoleEnum? Role { get; set; }

        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets FirstName
        /// </summary>
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets LastName
        /// </summary>
        [JsonPropertyName("lastName")]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets Email
        /// </summary>
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets Username
        /// </summary>
        [JsonPropertyName("username")]
        public string? Username { get; set; }

        /// <summary>
        /// Gets or Sets MiiLocation
        /// </summary>
        [JsonPropertyName("miiLocation")]
        public string? MiiLocation { get; set; }
    }
}