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

namespace PAP.Web.Models.ViewModels.Email
{
    public class SendEmailModel
    {
        public string Subject { get; set; }
        public string Header { get; set; }
        public string Link { get; set; }
        public string LinkText { get; set; }
        public string Salutation { get; set; }
        public string Fullname { get; set; }
        public string Message { get; set; }
        public string BaseUrl { get; set; }
        public string Year { get; set; }
        public string Organisation { get; set; }
        public string FinalFooter { get; set; }
    }
}