using System.Net.Http.Headers;

namespace PAPWorker.Services
{
    public class KeycloakAuthHandler(ITokenService tokenService) : DelegatingHandler
    {
        private readonly ITokenService _tokenService = tokenService;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // Get token
            var token = await _tokenService.GetTokenAsync();

            // Set authorisation header
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
