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

using PAP.Web.Services.Common;

namespace PAP.Web.Test.Services
{
    public sealed class ProjectAliasServiceTests
    {
        private readonly IProjectAliasService _sut = new ProjectAliasService();

        [Fact]
        public void CreatePetName_WithSameProjectId_ReturnsSameValue()
        {
            var projectId = "DZ_000004_2025";

            var result1 = _sut.CreatePetName(projectId);
            var result2 = _sut.CreatePetName(projectId);

            Assert.Equal(result1, result2);
        }

        [Fact]
        public void CreatePetName_WithDifferentProjectIds_ReturnsDifferentValues()
        {
            var result1 = _sut.CreatePetName("DZ_000004_2025");
            var result2 = _sut.CreatePetName("DZ_000005_2025");

            Assert.NotEqual(result1, result2);
        }

        [Fact]
        public void CreatePetName_WithSuffix_MatchesExpectedPattern()
        {
            var result = _sut.CreatePetName("DZ_000004_2025", includeSuffix: true);

            Assert.Matches("^[a-z]+-[a-z]+-[0-9]{2}-[0-9]+$", result);
        }

        [Fact]
        public void CreateAcronymFromTitle_WithUniqueId_MatchesExpectedPattern()
        {
            var result = _sut.CreateAcronymFromTitle(
                "Digitales Zentrum für Molekulare Onkologie",
                "DZ_000004_2025");

            Assert.Matches("^[A-Z0-9]{1,8}-[A-Z2-9]+$", result);
        }

        [Fact]
        public void CreatePetName_WithSuffix_ReturnsFourParts()
        {
            var result = _sut.CreatePetName("DZ_000004_2025", includeSuffix: true);

            var parts = result.Split('-');

            Assert.Equal(4, parts.Length);
            Assert.False(string.IsNullOrWhiteSpace(parts[0]));
            Assert.False(string.IsNullOrWhiteSpace(parts[1]));
            Assert.Matches(@"^\d{2}$", parts[2]);
            Assert.Matches(@"^\d+$", parts[3]);
        }

        [Fact]
        public void CreatePetName_WithoutSuffix_ReturnsTwoParts()
        {
            var result = _sut.CreatePetName("DZ_000004_2025", includeSuffix: false);

            var parts = result.Split('-');

            Assert.Equal(2, parts.Length);
            Assert.False(string.IsNullOrWhiteSpace(parts[0]));
            Assert.False(string.IsNullOrWhiteSpace(parts[1]));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void CreatePetName_WithInvalidProjectId_ThrowsArgumentException(string? projectId)
        {
            Assert.Throws<ArgumentException>(() => _sut.CreatePetName(projectId!));
        }

        [Fact]
        public void CreateDisplayName_WithSuffix_ReturnsReadableFormat()
        {
            var result = _sut.CreateDisplayName("DZ_000004_2025", includeSuffix: true);

            Assert.Contains("(", result);
            Assert.Contains(")", result);
            Assert.Matches(@".+\(\d{2}-\d+\)$", result);
        }

        [Fact]
        public void CreateDisplayName_WithoutSuffix_ReturnsReadableFormatWithoutParentheses()
        {
            var result = _sut.CreateDisplayName("DZ_000004_2025", includeSuffix: false);

            Assert.DoesNotContain("(", result);
            Assert.DoesNotContain(")", result);
            Assert.DoesNotContain("-", result);
            Assert.Contains(" ", result);
        }

        [Fact]
        public void CreateShortCode_WithSameProjectId_ReturnsSameValue()
        {
            var projectId = "DZ_000004_2025";

            var result1 = _sut.CreateShortCode(projectId);
            var result2 = _sut.CreateShortCode(projectId);

            Assert.Equal(result1, result2);
        }

        [Fact]
        public void CreateShortCode_WithRequestedLength_ReturnsCorrectLength()
        {
            var result = _sut.CreateShortCode("DZ_000004_2025", 6);

            Assert.Equal(6, result.Length);
        }

        [Theory]
        [InlineData(4)]
        [InlineData(6)]
        [InlineData(12)]
        public void CreateShortCode_WithValidLength_ReturnsCorrectLength(int length)
        {
            var result = _sut.CreateShortCode("DZ_000004_2025", length);

            Assert.Equal(length, result.Length);
        }

        [Theory]
        [InlineData(3)]
        [InlineData(13)]
        public void CreateShortCode_WithInvalidLength_ThrowsArgumentOutOfRangeException(int length)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _sut.CreateShortCode("DZ_000004_2025", length));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void CreateShortCode_WithInvalidProjectId_ThrowsArgumentException(string? projectId)
        {
            Assert.Throws<ArgumentException>(() => _sut.CreateShortCode(projectId!));
        }

        [Fact]
        public void CreateAcronymFromTitle_WithoutUniqueId_ReturnsAcronym()
        {
            var result = _sut.CreateAcronymFromTitle("Digitales Zentrum für Molekulare Onkologie");

            Assert.False(string.IsNullOrWhiteSpace(result));
            Assert.DoesNotContain("-", result);
            Assert.True(result.All(char.IsLetterOrDigit));
        }

        [Fact]
        public void CreateAcronymFromTitle_WithUniqueId_ReturnsAcronymWithSuffix()
        {
            var result = _sut.CreateAcronymFromTitle(
                "Digitales Zentrum für Molekulare Onkologie",
                "DZ_000004_2025");

            var parts = result.Split('-');

            Assert.Equal(2, parts.Length);
            Assert.False(string.IsNullOrWhiteSpace(parts[0]));
            Assert.False(string.IsNullOrWhiteSpace(parts[1]));
        }

        [Fact]
        public void CreateAcronymFromTitle_WithSameInput_ReturnsSameValue()
        {
            var title = "Digitales Zentrum für Molekulare Onkologie";
            var uniqueId = "DZ_000004_2025";

            var result1 = _sut.CreateAcronymFromTitle(title, uniqueId);
            var result2 = _sut.CreateAcronymFromTitle(title, uniqueId);

            Assert.Equal(result1, result2);
        }

        [Fact]
        public void CreateAcronymFromTitle_WithDifferentUniqueIds_ReturnsDifferentValues()
        {
            var title = "Digitales Zentrum für Molekulare Onkologie";

            var result1 = _sut.CreateAcronymFromTitle(title, "DZ_000004_2025");
            var result2 = _sut.CreateAcronymFromTitle(title, "DZ_000005_2025");

            Assert.NotEqual(result1, result2);
        }

        [Fact]
        public void CreateAcronymFromTitle_RemovesGermanStopWords()
        {
            var result = _sut.CreateAcronymFromTitle("Register für die klinische und molekulare Forschung");

            Assert.False(string.IsNullOrWhiteSpace(result));
            Assert.DoesNotContain("U", result); // "und" should be removed as a stopword
        }

        [Fact]
        public void CreateAcronymFromTitle_ReplacesUmlautsAndSpecialCharacters()
        {
            var result = _sut.CreateAcronymFromTitle("Übergreifende klinische Früherkennung & Präzision");

            Assert.False(string.IsNullOrWhiteSpace(result));
            Assert.True(result.All(char.IsLetterOrDigit));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void CreateAcronymFromTitle_WithInvalidTitle_ThrowsArgumentException(string? title)
        {
            Assert.Throws<ArgumentException>(() => _sut.CreateAcronymFromTitle(title!));
        }

        [Fact]
        public void CreateAcronymFromTitle_WithKnownTitle_ReturnsExpectedAcronymPrefix()
        {
            var result = _sut.CreateAcronymFromTitle("Digitales Zentrum für Molekulare Onkologie");

            Assert.Equal("DZMO", result);
        }
    }
}
