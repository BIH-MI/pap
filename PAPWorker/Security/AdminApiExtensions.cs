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

using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.AspNetCore.Server.Kestrel.Https;
using PAPWorker.Options;

namespace PAPWorker.Security
{
    /// <summary>Admin API of the worker: HTTPS listener with required client certificate and the control endpoints.</summary>
    public static class AdminApiExtensions
    {
        public static void ListenAdminApi(this KestrelServerOptions kestrel, AdminApiOptions options)
        {
            var serverCertificate = new X509Certificate2(options.ServerCertificatePath!, options.ServerCertificatePassword);
            var clientCa = new X509Certificate2(options.ClientCaPath!);

            kestrel.ListenAnyIP(options.Port, listen => listen.UseHttps(https =>
            {
                https.ServerCertificate = serverCertificate;
                https.ClientCertificateMode = ClientCertificateMode.RequireCertificate;
                https.ClientCertificateValidation = (certificate, _, _) =>
                    ClientCertificateValidator.IsValid(certificate, clientCa, options.AllowedClientThumbprints);
            }));
        }

        public static void MapAdminApi(this IEndpointRouteBuilder endpoints, AdminApiOptions options,
            Func<bool> isPaused, Action pause, Action resume)
        {
            // defence in depth: only connections of the mutual TLS listener with a client certificate
            var admin = endpoints.MapGroup(string.Empty).AddEndpointFilter(async (context, next) =>
                context.HttpContext.Connection.LocalPort == options.Port && context.HttpContext.Connection.ClientCertificate is not null
                    ? await next(context)
                    : Results.StatusCode(StatusCodes.Status403Forbidden));

            admin.MapPost("/pause", (ILoggerFactory loggers) =>
            {
                pause();
                loggers.CreateLogger(nameof(AdminApiExtensions)).LogInformation("FdpgWorker paused via admin API.");
                return Results.Ok("FdpgWorker paused");
            });

            admin.MapPost("/resume", (ILoggerFactory loggers) =>
            {
                resume();
                loggers.CreateLogger(nameof(AdminApiExtensions)).LogInformation("FdpgWorker resumed via admin API.");
                return Results.Ok("FdpgWorker resumed");
            });

            admin.MapGet("/status", () => Results.Ok(new { Paused = isPaused() }));
        }
    }
}
