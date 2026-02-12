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

using Microsoft.Extensions.Localization;
using Moq;
using PAP.Resources;
using PAP.Web.Models.ViewModels.Project;
using PAP.Web.Validators;

namespace PAP.Web.Test.Validation
{
    public class FluentValidatorTests
    {
        private readonly ProjectCoordiatorValidator _validator;

        public FluentValidatorTests()
        {
            // Mock IStringLocalizer
            var mockLocalizer = new Mock<IStringLocalizer<Resource>>();
            mockLocalizer.Setup(l => l["ChooseDifferentCoordinator"])
                         .Returns(new LocalizedString("ChooseDifferentCoordinator", "Select another coordinator as a substitute. {0} must be different from {1}."));

            // Validator mit Mock injizieren
            _validator = new ProjectCoordiatorValidator(mockLocalizer.Object);
        }

        [Fact]
        public void Should_Have_Error_When_Coordinators_Are_Equal()
        {
            var model = new AssignCoordinatorsProjectViewModel { SelectedPrimaryCoordinatorID = 1, SelectedSecondaryCoordinatorID = 1 };

            var result = _validator.Validate(model);

            Assert.False(result.IsValid);
        }
    }
}