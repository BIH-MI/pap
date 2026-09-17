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
        [InlineData("user@charite.de")]
        [InlineData("USER@BIH-CHARITE.DE")]
        [InlineData("user@dhzc-charite.de")]
        public void IsEmailFromAllowedDomain_AllowsConfiguredDomains(string email)
        {
            var service = CreateService("charite.de,bih-charite.de,dhzc-charite.de");

            Assert.True(service.IsEmailFromAllowedDomain(email));
        }

        [Theory]
        [InlineData("user@other.de")]
        [InlineData("user@evil-bih-charite.de")]
        [InlineData("user@notcharite.de")]
        [InlineData("user@bih-charite.de.attacker.example")]
        public void IsEmailFromAllowedDomain_RejectsUnconfiguredDomains(string email)
        {
            var service = CreateService("charite.de,bih-charite.de,dhzc-charite.de");

            Assert.False(service.IsEmailFromAllowedDomain(email));
        }

        [Fact]
        public void IsEmailFromAllowedDomain_RejectsInvalidEmail()
        {
            var service = CreateService("charite.de");

            Assert.False(service.IsEmailFromAllowedDomain("not-an-email"));
            Assert.False(service.IsEmailFromAllowedDomain("user@@charite.de"));
            Assert.False(service.IsEmailFromAllowedDomain("user@"));
        }
    }
}
