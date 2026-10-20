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

using Microsoft.Extensions.Caching.Memory;
using Org.BouncyCastle.Asn1.Pkcs;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace PAP.Web.Shared.Middleware
{
    public class HostHeaderValidationMiddleware(RequestDelegate next, IMemoryCache cache, IConfiguration configuration, ILogger<HostHeaderValidationMiddleware> logger)
    {
        private const string CacheKey = "AllowedHosts";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10); // cache for 10 minutes

        // additional hosts, e.g. for test servers without TLS certificate
        private readonly string[] additionalAllowedHosts =
            configuration.GetSection("HostValidation:AdditionalAllowedHosts").Get<string[]>() ?? [];

        public async Task Invoke(HttpContext context)
        {
            string host = context.Request.Host.Host;

            if (additionalAllowedHosts.Contains(host, StringComparer.OrdinalIgnoreCase))
            {
                await next(context);
                return;
            }

            if (!cache.TryGetValue(CacheKey, out List<string>? allowedHosts))
            {
                var localCertificate = context.Features.Get<SslStream>()?.LocalCertificate as X509Certificate2;
                allowedHosts = GetAllowedHostsFromLocalCertificate(localCertificate);

                // do not cache an empty result, otherwise a request without certificate blocks all hosts for the cache duration
                if (allowedHosts.Count > 0)
                    cache.Set(CacheKey, allowedHosts, CacheDuration);
            }

            if (allowedHosts == null || !allowedHosts.Contains(host, StringComparer.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsync("Invalid Host Header");
                return;
            }

            await next(context);
        }

        private List<string> GetAllowedHostsFromLocalCertificate(X509Certificate2? certificate)
        {
            var allowedHosts = new List<string>();

            if (certificate != null)
            {
                allowedHosts.AddRange(GetHostsFromSAN(certificate));
            }
            else
            {
                logger.LogWarning("No client certificate in request.");
            }

            return allowedHosts;
        }

        private List<string> GetHostsFromSAN(X509Certificate2 cert)
        {
            var allowedHosts = new List<string>();

            try
            {
                // extract SAN (Subject Alternative Name, OID 2.5.29.17)
                var sanExtension = cert.Extensions
                    .Cast<X509Extension>()
                    .FirstOrDefault(e => e.Oid?.Value == "2.5.29.17");

                if (sanExtension != null)
                {
                    var sanData = sanExtension.Format(true);  // format SAN as string

                    sanData = sanData.Replace("DNS-Name=", "", StringComparison.OrdinalIgnoreCase);
                    sanData = sanData.Replace("DNS:", "", StringComparison.OrdinalIgnoreCase);

                    // Optional: parse of strings by DNS names pattern
                    var separators = new[] { ",", "\r\n", "\n" };
                    var sanArray = sanData.Split(
                        separators,
                        StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                    foreach (var san in sanArray)
                    {
                        var host = san.Trim();
                        if (!string.IsNullOrWhiteSpace(host))
                        {
                            allowedHosts.Add(host);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning("Error while extracting SAN: {Message}", ex.Message);
            }

            return allowedHosts;
        }
    }
}