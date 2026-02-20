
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
using System.Net;
using System.Security;
using System.Text.RegularExpressions;

namespace PAP.Web.Services.Ldap
{
    public class LdapService : ILdapService
    {
        private readonly LdapOptions _ldapOptions;
        private readonly ILogger<LdapService> _logger;

        private LdapConnection _connection;

        public LdapService(IOptions<LdapOptions> ldapOptions, ILogger<LdapService> logger)
        {
            _ldapOptions = ldapOptions.Value;
            _logger = logger;

            _logger.LogInformation("Initialising LdapService with server {Server} and port {Port}", _ldapOptions.Server, _ldapOptions.Port);

            //_connection = new LdapConnection(new LdapDirectoryIdentifier(_ldapOptions.Server, _ldapOptions.Port))
            //{
            //    AuthType = AuthType.Anonymous,
            //    SessionOptions = { ProtocolVersion = 3, SecureSocketLayer = true }
            //};

            //try
            //{
            //    _connection.Bind();
            //}
            //catch (LdapException ex)
            //{
            //    _logger.LogError("LDAP Error: {0} - {1}", ex.ErrorCode, ex.Message);
            //    if (ex.InnerException != null)
            //        _logger.LogError("Inner Exception: {0}", ex.InnerException.Message);
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError("Error while initialising LdapService: {Message}", ex.Message);
            //}
            //finally
            //{
            //    _connection.Dispose();
            //}

        }


        public Task<bool> Authenticate(string username, string password)
        {
            _logger.LogInformation("Authenticating user {Username}...", username);

            string userDN = $"uid={username},{_ldapOptions.SearchBase}";
            var secureString = new SecureString();
            foreach (var character in password)
                secureString.AppendChar(character);

            _connection = new LdapConnection(new LdapDirectoryIdentifier(_ldapOptions.Server, _ldapOptions.Port))
            {
                AuthType = AuthType.Basic,
                Credential = new NetworkCredential(userDN, secureString),
                SessionOptions = { ProtocolVersion = 3, SecureSocketLayer = true }
            };

            try
            {
                _connection.Bind();
            }
            catch (LdapException ex) when (ex.ErrorCode == 49) // invalid credentials
            {
                _logger.LogWarning("Invalid credentials for user {Username}", username);
                return Task.FromResult(false);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception while authenticating user {Username}: {Message}", username, ex.Message);
                return Task.FromResult(false);
            }
            finally
            {
                _connection.Dispose();
            }

            return Task.FromResult(true);
        }


        public Task<LdapUser?> SearchUserByEmailAsync(string email)
        {
            string filter = $"(mail={email})";

            return SearchUserRequest(filter);
        }


        public Task<LdapUser?> SearchUserByUsernameAsync(string username)
        {
            string filter = $"(uid={username})";

            return SearchUserRequest(filter);
        }


        private Task<LdapUser?> SearchUserRequest(string filter)
        {
            _connection = new LdapConnection(new LdapDirectoryIdentifier(_ldapOptions.Server, _ldapOptions.Port))
            {
                AuthType = AuthType.Anonymous,
                SessionOptions = { ProtocolVersion = 3, SecureSocketLayer = true }
            };

            string baseDN = _ldapOptions.SearchBase;
            SearchRequest searchRequest = new(baseDN, filter, SearchScope.Subtree);

            try
            {
                SearchResponse searchResponse = (SearchResponse)_connection.SendRequest(searchRequest);
                var entry = searchResponse.Entries.Cast<SearchResultEntry>().FirstOrDefault();

                if (entry == null) return Task.FromResult<LdapUser?>(null);

                return Task.FromResult<LdapUser?>(new LdapUser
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
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Error when executing the LDAP search request with filter {Filter}: {Message}", filter, ex.Message);
            }
            finally
            {
                _connection.Dispose();
            }

            return Task.FromResult<LdapUser?>(null);
        }

        private static string GetAttributeValue(SearchResultEntry entry, string attributeName) =>
            entry?.Attributes != null
            && entry.Attributes.Contains(attributeName)
            && entry.Attributes[attributeName] is { Count: > 0 } a
                ? a[0]?.ToString() ?? string.Empty
                : string.Empty;

        public bool IsEmailFromLdapDomainOrSubdomain(string email)
        {
            if (string.IsNullOrWhiteSpace(_ldapOptions.SearchBase) || string.IsNullOrWhiteSpace(email))
                return false;

            // 1. Extract domain from DN (z. B. ...dc=example.org → example.org)
            var domainParts = new List<string>();
            var matches = Regex.Matches(_ldapOptions.SearchBase, @"dc=([^,]+)", RegexOptions.IgnoreCase);

            foreach (Match match in matches)
            {
                if (match.Success && match.Groups.Count > 1)
                    domainParts.Add(match.Groups[1].Value);
            }

            if (domainParts.Count == 0)
                return false;

            var baseDomain = string.Join(".", domainParts).ToLowerInvariant();

            // 2. Extract domain from e-mail (after the @)
            var emailDomain = email.Split('@').LastOrDefault()?.ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(emailDomain))
                return false;

            // 3. Check whether e-mail domain is the same as or a subdomain of baseDomain
            return (emailDomain == baseDomain || emailDomain.Contains("bih-")) && emailDomain.EndsWith(baseDomain);
        }
    }
}