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

using Microsoft.Extensions.Options;
using System.DirectoryServices.Protocols;
using System.Globalization;
using System.Net;
using System.Text;

namespace PAP.Web.Services.Ldap
{
    public class LdapService : ILdapService
    {
        private readonly LdapOptions _ldapOptions;
        private readonly ILogger<LdapService> _logger;
        private readonly HashSet<string> _allowedEmailDomains;

        public LdapService(IOptions<LdapOptions> ldapOptions, ILogger<LdapService> logger)
        {
            _ldapOptions = ldapOptions.Value;
            _logger = logger;
            _allowedEmailDomains = ParseAllowedEmailDomains(_ldapOptions.AllowedEmailDomains);
            _logger.LogInformation("Initialising LdapService with server {Server} and port {Port}", _ldapOptions.Server, _ldapOptions.Port);
        }

        public async Task<bool> Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return false;

            var user = await SearchUserByUsernameAsync(username);
            if (user is null || string.IsNullOrWhiteSpace(user.DistinguishedName))
                return false;

            using var connection = CreateConnection();
            connection.AuthType = AuthType.Basic;
            connection.Credential = new NetworkCredential(user.DistinguishedName, password);

            try
            {
                connection.Bind();
                return true;
            }
            catch (LdapException ex) when (ex.ErrorCode == 49)
            {
                _logger.LogWarning("Invalid LDAP credentials for user {Username}", username);
                return false;
            }
            catch (LdapException ex)
            {
                _logger.LogError(ex, "LDAP authentication failed for user {Username}", username);
                return false;
            }
        }

        public Task<LdapUser?> SearchUserByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return Task.FromResult<LdapUser?>(null);

            var filter = $"(mail={EscapeFilterValue(email.Trim())})";
            return SearchUserRequest(filter);
        }

        public Task<LdapUser?> SearchUserByUsernameAsync(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return Task.FromResult<LdapUser?>(null);

            var filter = $"(uid={EscapeFilterValue(username.Trim())})";
            return SearchUserRequest(filter);
        }

        private Task<LdapUser?> SearchUserRequest(string filter)
        {
            using var connection = CreateConnection();

            try
            {
                var searchRequest = new SearchRequest(
                    _ldapOptions.SearchBase,
                    filter,
                    SearchScope.Subtree);

                var searchResponse = (SearchResponse)connection.SendRequest(searchRequest);
                if (searchResponse.Entries.Count == 0)
                    return Task.FromResult<LdapUser?>(null);

                if (searchResponse.Entries.Count > 1)
                {
                    _logger.LogWarning("LDAP search returned multiple users for filter {Filter}", filter);
                    return Task.FromResult<LdapUser?>(null);
                }

                return Task.FromResult<LdapUser?>(MapUser(searchResponse.Entries[0]));
            }
            catch (LdapException ex)
            {
                _logger.LogError(ex, "Error executing LDAP search request with filter {Filter}", filter);
                return Task.FromResult<LdapUser?>(null);
            }
        }

        private LdapConnection CreateConnection()
        {
            return new LdapConnection(new LdapDirectoryIdentifier(_ldapOptions.Server, _ldapOptions.Port))
            {
                AuthType = AuthType.Anonymous,
                SessionOptions = { ProtocolVersion = 3, SecureSocketLayer = true }
            };
        }

        private static LdapUser MapUser(SearchResultEntry entry) => new()
        {
            DistinguishedName = entry.DistinguishedName,
            Street = GetAttributeValue(entry, "street"),
            Company = GetAttributeValue(entry, "company"),
            PostalCode = GetAttributeValue(entry, "postalcode"),
            CommonName = GetAttributeValue(entry, "cn"),
            Land = GetAttributeValue(entry, "l"),
            Username = GetAttributeValue(entry, "uid"),
            FirstName = GetAttributeValue(entry, "givenname"),
            LastName = GetAttributeValue(entry, "sn"),
            Email = GetAttributeValue(entry, "mail"),
            PhoneNumber = GetAttributeValue(entry, "telephonenumber"),
            Department = GetAttributeValue(entry, "ou"),
            PersonalTitle = GetAttributeValue(entry, "personaltitle")
        };

        private static string GetAttributeValue(SearchResultEntry entry, string attributeName) =>
            entry.Attributes.Contains(attributeName) && entry.Attributes[attributeName] is { Count: > 0 } values
                ? values[0]?.ToString() ?? string.Empty
                : string.Empty;

        public bool IsEmailFromAllowedDomain(string email)
        {
            var emailDomain = GetNormalizedEmailDomain(email);
            if (emailDomain is null)
                return false;

            return _allowedEmailDomains.Contains(emailDomain);
        }

        private HashSet<string> ParseAllowedEmailDomains(string configuredDomains)
        {
            var domains = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var configuredDomain in configuredDomains.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                var domain = NormalizeDomain(configuredDomain);
                if (domain is null)
                {
                    _logger.LogWarning("Ignoring invalid LDAP allowed email domain configuration value");
                    continue;
                }

                domains.Add(domain);
            }

            return domains;
        }

        private static string? GetNormalizedEmailDomain(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            var value = email.Trim();
            var atIndex = value.LastIndexOf('@');
            if (atIndex <= 0 || atIndex == value.Length - 1 || value.IndexOf('@') != atIndex)
                return null;

            return NormalizeDomain(value[(atIndex + 1)..]);
        }

        private static string? NormalizeDomain(string? domain)
        {
            if (string.IsNullOrWhiteSpace(domain))
                return null;

            var value = domain.Trim().TrimEnd('.');
            if (value.Length == 0 || value.Any(char.IsWhiteSpace))
                return null;

            try
            {
                return new IdnMapping().GetAscii(value).ToLowerInvariant();
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        private static string EscapeFilterValue(string value)
        {
            var builder = new StringBuilder();

            foreach (var character in Encoding.UTF8.GetBytes(value))
            {
                switch (character)
                {
                    case 0x00:
                        builder.Append(@"\00");
                        break;
                    case (byte)'(':
                        builder.Append(@"\28");
                        break;
                    case (byte)')':
                        builder.Append(@"\29");
                        break;
                    case (byte)'*':
                        builder.Append(@"\2a");
                        break;
                    case (byte)'\\':
                        builder.Append(@"\5c");
                        break;
                    default:
                        builder.Append(character is >= 0x80 ? $"\\{character:X2}" : ((char)character));
                        break;
                }
            }

            return builder.ToString();
        }
    }
}
