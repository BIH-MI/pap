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
        private DateTime _expiresAt;
        private readonly SemaphoreSlim _tokenLock = new(1, 1);

        public async Task<string> GetTokenAsync(CancellationToken cancellationToken = default)
        {
            // Fast-path without Lock
            if (!string.IsNullOrEmpty(_cachedToken) && _expiresAt > DateTime.UtcNow.AddSeconds(30))
                return _cachedToken;

            await _tokenLock.WaitAsync(cancellationToken);
            try
            {
                // Double-check after lock
                if (!string.IsNullOrEmpty(_cachedToken) && _expiresAt > DateTime.UtcNow.AddSeconds(30))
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
                _expiresAt = DateTime.UtcNow.AddSeconds(json.ExpiresIn - 30);

                return _cachedToken;
            }
            finally
            {
                _tokenLock.Release();
            }
        }
    }
}
