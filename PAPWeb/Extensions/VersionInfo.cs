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

using System.Reflection;
using System.Text.RegularExpressions;

namespace PAP.Web.Extensions
{
    public static partial class VersionInfo
    {
        public static string GetAssemblyVersion(this Assembly assembly)
        {
            return assembly
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                ?.InformationalVersion
                ?? "unknown";
        }

        /// <summary>
        /// Version shown to users. A final release on a production system shows only "2.3.19"; release
        /// candidates (e.g. on UAT, also running as Production), commit builds and development show the
        /// full informational version with pre-release and commit ("2.3.19-rc2+abc1234").
        /// </summary>
        /// <param name="informationalVersion">Version built into the assembly.</param>
        /// <param name="environment">ASP.NET Core environment.</param>
        /// <param name="release">Deployed image tag (PAP_VERSION), e.g. "v2.3.19"; empty if unknown.</param>
        public static string ForDisplay(string informationalVersion, string? environment, string? release)
        {
            var production = string.Equals(environment, "Production", StringComparison.OrdinalIgnoreCase)
                || string.Equals(environment, "prod", StringComparison.OrdinalIgnoreCase);
            if (!production)
                return informationalVersion;

            // an image promoted from a release candidate still carries "-rcN+commit"; the tag tells the release
            if (string.IsNullOrWhiteSpace(release))
                return informationalVersion.Split('+')[0].Split('-')[0];
            var final = FinalRelease().Match(release.Trim());
            return final.Success ? final.Groups["version"].Value : informationalVersion;
        }

        [GeneratedRegex(@"^v?(?<version>\d+\.\d+\.\d+)$")]
        private static partial Regex FinalRelease();
    }
}
