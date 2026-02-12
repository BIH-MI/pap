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

using Microsoft.AspNetCore.Http;
using PAP.Web.Models.ViewModels.Project;
using System.Text;

namespace PAP.Web.Test.Validation
{
    public class CustomValidationTests
    {
        [Fact]
        public void Project_Create_ShouldNotPassValidation_WhenNameIsEmpty()
        {
            var model = new CreateProjectViewModel()
            {
                Name = "",
                Description = "Beschreibung",
                EthicsCommitteeLater = true,
                RequesterIsPI = true,
            };

            var results = ModelValidationHelper.ValidateModel(model);
            Assert.NotEmpty(results);
        }

        [Fact]
        public void Project_Create_ShouldPassValidation_WhenDescriptionFileIsPresent()
        {
            var bytes = Encoding.UTF8.GetBytes("This is a dummy file");
            IFormFile file1 = new FormFile(new MemoryStream(bytes), 0, bytes.Length, "Data", "dummy.txt");

            var model = new CreateProjectViewModel()
            {
                Name = "ee",
                Description = "",
                DescriptionFiles = [file1],
                EthicsCommitteeLater = true,
                RequesterIsPI = true,
                CentrumsId = byte.MaxValue,
                CentrumOther = "Andere Einrichtung"
            };

            var results = ModelValidationHelper.ValidateModel(model);
            Assert.Empty(results);
        }

        [Fact]
        public void Project_Create_ShouldPassValidation_WhenEthicFileIsPresent()
        {
            var bytes = Encoding.UTF8.GetBytes("This is a dummy file");
            IFormFile file1 = new FormFile(new MemoryStream(bytes), 0, bytes.Length, "Data", "dummy.txt");

            var model = new CreateProjectViewModel()
            {
                Name = "ee",
                Description = "Beschreibung",
                EthicsCommitteeFiles = [file1],
                EthicsCommitteeLater = false,
                RequesterIsPI = true,
                CentrumsId = byte.MaxValue,
                CentrumOther = "Andere Einrichtung"
            };

            var results = ModelValidationHelper.ValidateModel(model);
            Assert.Empty(results);
        }

        [Fact]
        public void Project_Create_ShouldFailValidation_WhenCentrumOtherisEmpty()
        {
            var model = new CreateProjectViewModel()
            {
                Name = "ee",
                Description = "Beschreibung",
                CentrumsId = null,
                EthicsCommitteeLater = true,
                RequesterIsPI = true,
            };

            var results = ModelValidationHelper.ValidateModel(model);
            Assert.NotEmpty(results);
        }
    }
}