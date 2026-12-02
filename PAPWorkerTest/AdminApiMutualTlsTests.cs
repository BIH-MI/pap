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

using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using PAP.Web.Services.Worker;
using PAPWorker.Options;
using PAPWorker.Security;

namespace PAPWorker.Test
{
    /// <summary>
    /// Real TLS handshake between the PAPWeb worker client and the worker's admin listener (same code as in production).
    /// </summary>
    public sealed class AdminApiMutualTlsTests : IAsyncLifetime
    {
        private readonly string _dir = Directory.CreateTempSubdirectory("pap-mtls-").FullName;
        private readonly X509Certificate2 _ca = TestCertificates.CreateCa("PAP test CA");
        private readonly int _port = FreePort();
        private WebApplication? _worker;
        private bool _paused;

        private string File(string name, byte[] content)
        {
            var path = Path.Combine(_dir, name);
            System.IO.File.WriteAllBytes(path, content);
            return path;
        }

        private static int FreePort()
        {
            using var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            return ((IPEndPoint)listener.LocalEndpoint).Port;
        }

        public async ValueTask InitializeAsync()
        {
            var server = TestCertificates.CreateServer(_ca, "localhost");
            var allowedClient = TestCertificates.CreateClient(_ca);
            File("papweb.pfx", allowedClient.Export(X509ContentType.Pfx, "pwd"));

            var options = new AdminApiOptions
            {
                Port = _port,
                ServerCertificatePath = File("worker.pfx", server.Export(X509ContentType.Pfx, "pwd")),
                ServerCertificatePassword = "pwd",
                ClientCaPath = File("ca.crt", _ca.Export(X509ContentType.Cert)),
                AllowedClientThumbprints = [allowedClient.GetCertHashString(HashAlgorithmName.SHA256)]
            };

            var builder = WebApplication.CreateBuilder();
            builder.WebHost.ConfigureKestrel(kestrel => kestrel.ListenAdminApi(options));
            _worker = builder.Build();
            _worker.MapAdminApi(options, () => _paused, () => _paused = true, () => _paused = false);
            await _worker.StartAsync();
        }

        private WorkerAdminClient Client(string clientPfx)
        {
            var options = new WorkerAdminOptions
            {
                BaseUrl = $"https://localhost:{_port}/",
                ClientCertificatePath = clientPfx,
                ClientCertificatePassword = "pwd",
                CaCertificatePath = Path.Combine(_dir, "ca.crt")
            };
            var http = new HttpClient(WorkerAdminClient.CreateHandler(options)) { BaseAddress = new Uri(options.BaseUrl), Timeout = TimeSpan.FromSeconds(5) };
            return new WorkerAdminClient(http, Microsoft.Extensions.Options.Options.Create(options), NullLogger<WorkerAdminClient>.Instance);
        }

        [Fact]
        public async Task AllowedClient_ReadsStatusAndControlsWorker()
        {
            var client = Client(Path.Combine(_dir, "papweb.pfx"));

            Assert.Equal(new WorkerStatus(true, false), await client.GetStatusAsync());
            Assert.True(await client.PauseAsync());
            Assert.True(_paused);
            Assert.True(await client.ResumeAsync());
            Assert.False(_paused);
        }

        [Fact]
        public async Task ClientOfAnotherCa_IsRejectedInTheHandshake()
        {
            var foreign = TestCertificates.CreateClient(TestCertificates.CreateCa("Other CA"));
            var client = Client(File("foreign.pfx", foreign.Export(X509ContentType.Pfx, "pwd")));

            Assert.False((await client.GetStatusAsync()).Reachable);
            Assert.False(await client.PauseAsync());
            Assert.False(_paused);
        }

        [Fact]
        public async Task ClientWithoutCertificate_IsRejected()
        {
            using var http = new HttpClient(new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (_, _, _, _) => true
            });

            await Assert.ThrowsAnyAsync<HttpRequestException>(() => http.GetAsync($"https://localhost:{_port}/status"));
        }

        public async ValueTask DisposeAsync()
        {
            if (_worker is not null)
                await _worker.DisposeAsync();

            // here instead of Dispose: xunit v3 calls only DisposeAsync when a class has both
            Directory.Delete(_dir, true);
        }
    }
}
