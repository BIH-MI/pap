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

namespace PAP.Web.Services.Ldap
{
    public class LdapUser
    {
        public string DistinguishedName { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string CommonName { get; set; } = string.Empty;
        public string Land { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Department { get; set; }  = string.Empty;
        public string PersonalTitle { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{DistinguishedName},\n" +
                $"Street: {Street}\n" +
                $"Company: {Company}\n" +
                $"PostalCode: {PostalCode}\n" +
                $"CommonName: {CommonName}\n" +
                $"Land: {Land}\n" +
                $"Username: {Username}\n" +
                $"FirstName: {FirstName}\n" +
                $"LastName: {LastName}\n" +
                $"Email: {Email}\n" +
                $"PhoneNumber: {PhoneNumber}\n" +
                $"Department: {Department}\n" +
                $"PersonalTitle: {PersonalTitle}";
        }
    }
}