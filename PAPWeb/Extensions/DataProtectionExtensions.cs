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

using Microsoft.AspNetCore.DataProtection;

namespace PAP.Web.Extensions
{
    /// <summary>
    /// Keys of ASP.NET Core Data Protection (authentication cookie, antiforgery tokens, tokens in mail links). In the
    /// container the default key folder is lost with the container, so every deployment signed all users out and
    /// invalidated open forms and mailed links. With <c>DataProtection:KeysPath</c> set (docker-compose: a volume) the
    /// keys survive a new container. Without it the default folder is used (user profile on a developer machine).
    /// </summary>
    public static class DataProtectionExtensions
    {
        public const string KeysPathSetting = "DataProtection:KeysPath";

        /// <summary>Fixed, so that keys stay valid when the application path or container changes.</summary>
        public const string ApplicationName = "PAP";

        public static IServiceCollection AddPapDataProtection(this IServiceCollection services, IConfiguration configuration)
        {
            var dataProtection = services.AddDataProtection().SetApplicationName(ApplicationName);

            var keysPath = configuration[KeysPathSetting];
            if (!string.IsNullOrWhiteSpace(keysPath))
                dataProtection.PersistKeysToFileSystem(new DirectoryInfo(keysPath));

            return services;
        }
    }
}
