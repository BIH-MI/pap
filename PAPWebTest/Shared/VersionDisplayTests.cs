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

using PAP.Web.Extensions;

namespace PAP.Web.Test.Shared
{
    /// <summary>
    /// Production shows "2.3.19" for a final release, although the promoted image was built as an RC;
    /// UAT (also Production) and development show pre-release and commit.
    /// </summary>
    public class VersionDisplayTests
    {
        private const string RcBuild = "2.3.19-rc2+abc1234";

        [Theory]
        [InlineData("v2.3.19")]
        [InlineData("2.3.19")]
        [InlineData(" v2.3.19 ")]
        public void FinalRelease_OnProduction_ShowsOnlyTheVersion(string release) =>
            Assert.Equal("2.3.19", VersionInfo.ForDisplay(RcBuild, "Production", release));

        [Theory]
        [InlineData("v2.3.19-rc2")]
        [InlineData("abc1234")]
        public void ReleaseCandidateOrCommit_OnProduction_ShowsTheFullVersion(string release) =>
            Assert.Equal(RcBuild, VersionInfo.ForDisplay(RcBuild, "Production", release));

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void UnknownRelease_OnProduction_KeepsTheShortVersion(string? release) =>
            Assert.Equal("2.3.19", VersionInfo.ForDisplay(RcBuild, "production", release));

        [Theory]
        [InlineData("Development", "v2.3.19")]
        [InlineData("Development", null)]
        [InlineData("Testing", "v2.3.19")]
        public void OtherEnvironments_ShowTheFullVersion(string environment, string? release) =>
            Assert.Equal(RcBuild, VersionInfo.ForDisplay(RcBuild, environment, release));
    }
}
