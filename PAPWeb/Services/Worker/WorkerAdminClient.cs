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

using System.Net.Http.Json;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Options;

namespace PAP.Web.Services.Worker
{
    /// <summary>Connection to the admin API of the PAPWorker (mutual TLS, PAPWeb is the only caller).</summary>
    public class WorkerAdminOptions
    {
        public const string Section = "WorkerAdmin";

        /// <summary>e.g. https://papworker:8443; empty disables the worker administration</summary>
        public string? BaseUrl { get; set; }

        /// <summary>PFX with the client certificate of PAPWeb.</summary>
        public string? ClientCertificatePath { get; set; }
        public string? ClientCertificatePassword { get; set; }

        /// <summary>CA certificate (PEM/CRT) that issued the worker's server certificate.</summary>
        public string? CaCertificatePath { get; set; }

        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(BaseUrl)
            && !string.IsNullOrWhiteSpace(ClientCertificatePath)
            && !string.IsNullOrWhiteSpace(CaCertificatePath);
    }

    public record WorkerStatus(bool Reachable, bool? Paused, string? Error = null);

    public interface IWorkerAdminClient
    {
        bool IsConfigured { get; }
        Task<WorkerStatus> GetStatusAsync(CancellationToken cancellationToken = default);
        Task<bool> PauseAsync(CancellationToken cancellationToken = default);
        Task<bool> ResumeAsync(CancellationToken cancellationToken = default);
    }

    public class WorkerAdminClient(HttpClient httpClient, IOptions<WorkerAdminOptions> options, ILogger<WorkerAdminClient> logger) : IWorkerAdminClient
    {
        private sealed record StatusResponse(bool Paused);

        public bool IsConfigured => options.Value.IsConfigured;

        public async Task<WorkerStatus> GetStatusAsync(CancellationToken cancellationToken = default)
        {
            if (!IsConfigured)
                return new WorkerStatus(false, null, "not configured");

            try
            {
                var status = await httpClient.GetFromJsonAsync<StatusResponse>("status", cancellationToken);
                return new WorkerStatus(true, status?.Paused);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                logger.LogWarning(ex, "Worker admin API not reachable.");
                return new WorkerStatus(false, null, ex.Message);
            }
        }

        public Task<bool> PauseAsync(CancellationToken cancellationToken = default) => PostAsync("pause", cancellationToken);

        public Task<bool> ResumeAsync(CancellationToken cancellationToken = default) => PostAsync("resume", cancellationToken);

        private async Task<bool> PostAsync(string path, CancellationToken cancellationToken)
        {
            if (!IsConfigured)
                return false;

            try
            {
                var response = await httpClient.PostAsync(path, null, cancellationToken);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                logger.LogWarning(ex, "Worker admin API call {Path} failed.", path);
                return false;
            }
        }

        /// <summary>HTTP handler with the client certificate; the server certificate must be issued by the configured CA.</summary>
        public static HttpMessageHandler CreateHandler(WorkerAdminOptions options)
        {
            var handler = new HttpClientHandler();
            if (!options.IsConfigured)
                return handler;

            handler.ClientCertificateOptions = ClientCertificateOption.Manual;
            handler.ClientCertificates.Add(new X509Certificate2(options.ClientCertificatePath!, options.ClientCertificatePassword));

            var ca = new X509Certificate2(options.CaCertificatePath!);
            handler.ServerCertificateCustomValidationCallback = (_, certificate, _, errors) =>
            {
                if (certificate is null)
                    return false;

                // only name mismatches and an unknown root are tolerated by default; the root is checked below
                if ((errors & ~System.Net.Security.SslPolicyErrors.RemoteCertificateChainErrors) != System.Net.Security.SslPolicyErrors.None)
                    return false;

                using var chain = new X509Chain();
                chain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
                chain.ChainPolicy.CustomTrustStore.Add(ca);
                chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
                return chain.Build(certificate);
            };

            return handler;
        }
    }
}
