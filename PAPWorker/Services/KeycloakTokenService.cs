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
using System.Text.Json;

namespace PAPWorker.Services
{
    public class KeycloakTokenService(HttpClient client, IOptions<KeycloakOptions> options) : ITokenService
    {
        private readonly HttpClient _httpClient = client;
        private readonly KeycloakOptions _options = options.Value;
        private readonly JsonSerializerOptions _jsonSerializerOptions = new () { PropertyNameCaseInsensitive = true };
        
        private string? _cachedToken;
        private DateTimeOffset _expiresAt;
        private readonly SemaphoreSlim _tokenLock = new(1, 1);

        public async Task<string> GetTokenAsync(CancellationToken cancellationToken = default)
        {
            // Fast-path without Lock
            if (!string.IsNullOrEmpty(_cachedToken) && _expiresAt > DateTimeOffset.UtcNow.AddSeconds(30))
                return _cachedToken;

            await _tokenLock.WaitAsync(cancellationToken);
            try
            {
                // Double-check after lock
                if (!string.IsNullOrEmpty(_cachedToken) && _expiresAt > DateTimeOffset.UtcNow.AddSeconds(30))
                    return _cachedToken;

                var form = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["grant_type"] = "client_credentials",
                    ["client_id"] = _options.ClientId,
                    ["client_secret"] = _options.ClientSecret
                });

                using var response = await _httpClient.PostAsync(_options.TokenUrl, form, cancellationToken);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadFromJsonAsync<KeycloakTokenResponse>(_jsonSerializerOptions, cancellationToken);
                if (json?.AccessToken is null)
                    throw new InvalidOperationException("Keycloak response did not contain access_token.");

                _cachedToken = json.AccessToken;

                // Safety buffer that we never run right at the edge
                _expiresAt = DateTimeOffset.UtcNow.AddSeconds(json.ExpiresIn - 30);

                return _cachedToken;
            }
            finally
            {
                _tokenLock.Release();
            }
        }
    }
}
