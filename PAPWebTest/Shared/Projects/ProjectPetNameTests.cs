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

using PAP.Web.Shared.Projects;

namespace PAP.Web.Test.Shared.Projects
{
    public class ProjectPetNameTests
    {
        [Theory]
        [InlineData("  My_Project /2026  ", "my-project-2026")]
        [InlineData("ÄÖÜ", null)]
        [InlineData("abcdefghijklmnopqrstuvw", "abcdefghijklmnopqrst")]
        [InlineData("test--name", "test--name")]
        public void Normalize_ReplacesInvalidCharactersAndLimitsLength(string input, string? expected)
        {
            var normalized = ProjectPetName.Normalize(input);
            Assert.Equal(expected, normalized);
            if (normalized is not null)
                Assert.True(ProjectPetName.IsValid(normalized));
        }

        [Fact]
        public void CollisionSuffix_StaysWithinValidationLimit()
        {
            var alias = ProjectPetName.WithSuffix("abcdefghijklmnopqrst", 2);
            Assert.Equal("abcdefghijklmnopqr-2", alias);
            Assert.True(ProjectPetName.IsValid(alias));
        }
    }
}
