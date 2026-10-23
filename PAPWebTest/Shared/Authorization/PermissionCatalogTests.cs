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

using System.Text.RegularExpressions;
using System.Xml.Linq;
using PAP.Web.Shared.Authorization;

namespace PAP.Web.Test.Shared.Authorization
{
    /// <summary>
    /// Catalog v2 (F15): 41 permissions, unique, each with a description in German and English.
    /// </summary>
    public class PermissionCatalogTests
    {
        public static TheoryData<string> Catalog() => [.. PAPPermissions.AllPermissions];

        // the OSS resource files; a private branding package may replace them at build time
        private static readonly Lazy<(Dictionary<string, string> German, Dictionary<string, string> English)> Texts = new(() =>
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "PAP.sln")))
                dir = dir.Parent;
            Dictionary<string, string> Load(string file) => XDocument.Load(Path.Combine(dir!.FullName, "PAPResources", file))
                .Root!.Elements("data").ToDictionary(d => (string)d.Attribute("name")!, d => (string)d.Element("value")!);
            return (Load("Resource.resx"), Load("Resource.en.resx"));
        });

        [Fact]
        public void Catalog_HasTheApprovedPermissions()
        {
            Assert.Equal(41, PAPPermissions.AllPermissions.Length);
            Assert.Equal(PAPPermissions.AllPermissions.Length, PAPPermissions.AllPermissions.Distinct().Count());
            Assert.All(PAPPermissions.AllPermissions, p => Assert.Matches(new Regex(@"^Permission\.[A-Z][A-Za-z]+\.[A-Z][A-Za-z]+$"), p));
        }

        [Fact]
        public void Catalog_SharesOnlyUnchangedNamesWithTheLegacyPermissions()
        {
            var shared = PAPPermissions.AllPermissions.Intersect(LegacyPermissions.AllPermissions).Order();

            Assert.Equal(
                new[] { PAPPermissions.Projects.Create, PAPPermissions.Projects.View, PAPPermissions.Tenants.View,
                    PAPPermissions.Users.Approve, PAPPermissions.Users.Create, PAPPermissions.Users.View }.Order(),
                shared);
        }

        [Fact]
        public void Catalog_ContainsNoSystemFunctions()
        {
            Assert.DoesNotContain(PAPPermissions.AllPermissions, p =>
                p.StartsWith($"Permission.{PAPResource.Roles}.") || p.StartsWith($"Permission.{PAPResource.Permissions}.")
                || p.StartsWith($"Permission.{PAPResource.Operations}.") || p == LegacyPermissions.UpdateTenants);
        }

        [Theory]
        [MemberData(nameof(Catalog))]
        public void EveryPermission_HasGermanAndEnglishDescription(string permission)
        {
            var key = PAPPermissions.DescriptionKey(permission);
            var german = Texts.Value.German.GetValueOrDefault(key);
            var english = Texts.Value.English.GetValueOrDefault(key);

            Assert.False(string.IsNullOrWhiteSpace(german), key);
            Assert.False(string.IsNullOrWhiteSpace(english), key);
            Assert.NotEqual(german, english);
        }

        [Fact]
        public void IsValidPermission_AcceptsOnlyCatalogPermissions()
        {
            Assert.True(PAPPermissions.IsValidPermission(PAPPermissions.Projects.Edit));
            Assert.False(PAPPermissions.IsValidPermission(LegacyPermissions.UpdateAllProjects));
            Assert.False(PAPPermissions.IsValidPermission("Permission.Projects.Everything"));
        }

        [Fact]
        public void PermissionAttribute_RejectsUnknownPermissions()
        {
            Assert.Throws<ArgumentException>(() => new PermissionAttribute("Permission.Projects.Everything"));
        }
    }
}
