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

namespace PAP.Web.Test.Shared.Authorization
{
    /// <summary>
    /// Since P1-3 the application checks catalog v2 only, and since P5 it does not know the legacy permissions at all
    /// (migration RemoveLegacyPermissions). They exist only in the test project, for the tests of the P1 migration.
    /// </summary>
    public class LegacyPermissionUsageTests
    {
        [Fact]
        public void ApplicationCode_DoesNotCheckLegacyPermissions()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "PAP.sln")))
                dir = dir.Parent;
            var web = Path.Combine(dir!.FullName, "PAPWeb");

            var offenders = Directory.EnumerateFiles(web, "*.*", SearchOption.AllDirectories)
                .Where(f => f.EndsWith(".cs") || f.EndsWith(".cshtml"))
                .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
                         && !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
                .Where(f => File.ReadAllText(f).Contains("LegacyPermissions") || File.ReadAllText(f).Contains("NameFor(PAPResource."))
                .Select(f => Path.GetRelativePath(dir.FullName, f))
                .ToList();

            Assert.Empty(offenders);
        }
    }
}
