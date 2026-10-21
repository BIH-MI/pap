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

namespace PAPWorker.Options
{
    /// <summary>
    /// Admin API (status, pause, resume) secured by mutual TLS. Without complete configuration the endpoints are not available.
    /// </summary>
    public class AdminApiOptions
    {
        public const string Section = "AdminApi";

        /// <summary>HTTPS port of the admin API (internal network only).</summary>
        public int Port { get; set; } = 8443;

        /// <summary>PFX with the server certificate of the worker (SAN = host name used by PAPWeb, e.g. papworker).</summary>
        public string? ServerCertificatePath { get; set; }
        public string? ServerCertificatePassword { get; set; }

        /// <summary>CA certificate (PEM/CRT) that issued the client certificate of PAPWeb.</summary>
        public string? ClientCaPath { get; set; }

        /// <summary>SHA-256 fingerprints of the allowed client certificates (colons and case are ignored).</summary>
        public string[] AllowedClientThumbprints { get; set; } = [];

        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(ServerCertificatePath)
            && !string.IsNullOrWhiteSpace(ClientCaPath)
            && AllowedClientThumbprints.Length > 0;
    }
}
