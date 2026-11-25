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

using Moq;
using PAP.Web.Services.Ldap;

namespace PAP.Web.Test.Services.Ldap
{
    public class LdapAccountResolverTests
    {
        private static LdapUser LdapUser(string email = "user@example.test") => new()
        {
            Email = email,
            Username = "user"
        };

        [Fact]
        public async Task AllowedEmailWithLdapAccount_IsOrganisational()
        {
            var ldap = new Mock<ILdapService>();
            ldap.Setup(x => x.IsEmailFromAllowedDomain("user@example.test")).Returns(true);
            ldap.Setup(x => x.SearchUserByEmailAsync("user@example.test")).ReturnsAsync(LdapUser());

            var result = await LdapAccountResolver.FindAsync(ldap.Object, "user@example.test");

            Assert.NotNull(result);
            ldap.Verify(x => x.SearchUserByEmailAsync("user@example.test"), Times.Once);
        }

        [Fact]
        public async Task AllowedEmailWithoutLdapAccount_IsNotOrganisational()
        {
            var ldap = new Mock<ILdapService>();
            ldap.Setup(x => x.IsEmailFromAllowedDomain("user@example.test")).Returns(true);
            ldap.Setup(x => x.SearchUserByEmailAsync("user@example.test")).ReturnsAsync((LdapUser?)null);

            var result = await LdapAccountResolver.FindAsync(ldap.Object, "user@example.test");

            Assert.Null(result);
            ldap.Verify(x => x.SearchUserByEmailAsync("user@example.test"), Times.Once);
        }

        [Fact]
        public async Task EmailOutsideAllowedDomains_IsNotOrganisationalAndIsNotSearched()
        {
            var ldap = new Mock<ILdapService>();
            ldap.Setup(x => x.IsEmailFromAllowedDomain("user@example.org")).Returns(false);

            var result = await LdapAccountResolver.FindAsync(ldap.Object, "user@example.org");

            Assert.Null(result);
            ldap.Verify(x => x.SearchUserByEmailAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task UsernameWithLdapAccount_IsOrganisational()
        {
            var ldap = new Mock<ILdapService>();
            ldap.Setup(x => x.SearchUserByUsernameAsync("user")).ReturnsAsync(LdapUser());

            var result = await LdapAccountResolver.FindAsync(ldap.Object, "user");

            Assert.NotNull(result);
            ldap.Verify(x => x.SearchUserByUsernameAsync("user"), Times.Once);
        }

        [Fact]
        public async Task UsernameWithoutLdapAccount_IsNotOrganisational()
        {
            var ldap = new Mock<ILdapService>();
            ldap.Setup(x => x.SearchUserByUsernameAsync("unknown")).ReturnsAsync((LdapUser?)null);

            var result = await LdapAccountResolver.FindAsync(ldap.Object, "unknown");

            Assert.Null(result);
        }
    }
}
