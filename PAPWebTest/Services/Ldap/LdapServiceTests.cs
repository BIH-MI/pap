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

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using PAP.Web.Services.Ldap;

namespace PAP.Web.Test.Services.Ldap
{
    public class LdapServiceTests
    {
        private static LdapService CreateService(string domains) =>
            new(
                Options.Create(new LdapOptions
                {
                    AllowedEmailDomains = domains
                }),
                NullLogger<LdapService>.Instance);

        [Theory]
        [InlineData("user@example.test")]
        [InlineData("USER@BIH-EXAMPLE.TEST")]
        [InlineData("user@dhzc-example.test")]
        public void IsEmailFromAllowedDomain_AllowsConfiguredDomains(string email)
        {
            var service = CreateService("example.test,bih-example.test,dhzc-example.test");

            Assert.True(service.IsEmailFromAllowedDomain(email));
        }

        [Theory]
        [InlineData("user@other.de")]
        [InlineData("user@evil-bih-example.test")]
        [InlineData("user@notexample.test")]
        [InlineData("user@bih-example.test.attacker.example")]
        public void IsEmailFromAllowedDomain_RejectsUnconfiguredDomains(string email)
        {
            var service = CreateService("example.test,bih-example.test,dhzc-example.test");

            Assert.False(service.IsEmailFromAllowedDomain(email));
        }

        [Fact]
        public void IsEmailFromAllowedDomain_RejectsInvalidEmail()
        {
            var service = CreateService("example.test");

            Assert.False(service.IsEmailFromAllowedDomain("not-an-email"));
            Assert.False(service.IsEmailFromAllowedDomain("user@@example.test"));
            Assert.False(service.IsEmailFromAllowedDomain("user@"));
        }
    }
}
