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
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PAP.Web.Extensions;

namespace PAP.Web.Test.Shared
{
    /// <summary>
    /// Data Protection keys in the configured folder survive a new container: what one instance protected (sign-in
    /// cookie, antiforgery token, mail link) the next instance can still read.
    /// </summary>
    public sealed class DataProtectionExtensionsTests : IDisposable
    {
        private readonly DirectoryInfo _keys = Directory.CreateTempSubdirectory("pap-dpkeys-");

        public void Dispose() => _keys.Delete(recursive: true);

        private ServiceProvider Instance(string? keysPath) =>
            new ServiceCollection()
                .AddLogging()
                .AddPapDataProtection(new ConfigurationBuilder()
                    .AddInMemoryCollection(new Dictionary<string, string?> { [DataProtectionExtensions.KeysPathSetting] = keysPath })
                    .Build())
                .BuildServiceProvider();

        private static IDataProtector Protector(IServiceProvider services) =>
            services.GetRequiredService<IDataProtectionProvider>().CreateProtector("test");

        [Fact]
        public void TokenOfTheOldInstance_IsReadByTheNewInstance()
        {
            string token;
            using (var before = Instance(_keys.FullName))
                token = Protector(before).Protect("signed in");

            using var after = Instance(_keys.FullName);

            Assert.Equal("signed in", Protector(after).Unprotect(token));
            Assert.NotEmpty(_keys.GetFiles("key-*.xml"));
        }

        [Fact]
        public void ApplicationName_IsFixed() =>
            Assert.Equal(DataProtectionExtensions.ApplicationName,
                Instance(_keys.FullName).GetRequiredService<Microsoft.Extensions.Options.IOptions<DataProtectionOptions>>().Value.ApplicationDiscriminator);
    }
}
