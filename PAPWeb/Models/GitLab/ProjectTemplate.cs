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

namespace PAP.Web.Models.GitLab
{
    public class ProjectTemplate
    {
        // Project information
        public string RecordId { get; set; }
        public string Title { get; set; }
        public string Akronym { get; set; }
        public string ShortDesc { get; set; }
        public string BeginDate { get; set; }
        public string EndDate { get; set; }

        // Services
        public string HdpInvolvement { get; set; }
        public string PseudoType { get; set; }
        public string HpcNeeded { get; set; }

        // Contacts
        public ContactInfo Contact1 { get; set; }
        public ContactInfo Contact2 { get; set; }
        public ContactInfo Contact3 { get; set; }
        public ContactInfo Contact4 { get; set; }
        public ContactInfo Contact5 { get; set; }

        // data categories
        public string DataCategories { get; set; }

        // Ethics und data protection
        public string LegalBasis { get; set; }
        public string EthicsClearance { get; set; }
        public string PrivacyClearance { get; set; }
        public string PrivacyClearanceCtoCode { get; set; }
        public string Tbc { get; set; }

        // Links
        public string RcUrl { get; set; }
        public string WikiUrl { get; set; }
    }
}