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

using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace PAPWorker.Test
{
    /// <summary>CA, server and client certificates as created by the openssl steps in INSTALLATION.md.</summary>
    public static class TestCertificates
    {
        private const string ClientAuth = "1.3.6.1.5.5.7.3.2";
        private const string ServerAuth = "1.3.6.1.5.5.7.3.1";

        public static X509Certificate2 CreateCa(string name)
        {
            using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
            var request = new CertificateRequest($"CN={name}", key, HashAlgorithmName.SHA256);
            request.CertificateExtensions.Add(new X509BasicConstraintsExtension(true, false, 0, true));
            request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.KeyCertSign | X509KeyUsageFlags.CrlSign, true));
            request.CertificateExtensions.Add(new X509SubjectKeyIdentifierExtension(request.PublicKey, false));
            return request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-30), DateTimeOffset.UtcNow.AddYears(5));
        }

        public static X509Certificate2 CreateClient(X509Certificate2 ca, string name = "pap2", DateTimeOffset? notBefore = null, DateTimeOffset? notAfter = null) =>
            Issue(ca, name, ClientAuth, null, notBefore, notAfter);

        public static X509Certificate2 CreateServer(X509Certificate2 ca, string dnsName) =>
            Issue(ca, dnsName, ServerAuth, dnsName, null, null);

        private static X509Certificate2 Issue(X509Certificate2 ca, string name, string usage, string? dnsName, DateTimeOffset? notBefore, DateTimeOffset? notAfter)
        {
            using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
            var request = new CertificateRequest($"CN={name}", key, HashAlgorithmName.SHA256);
            request.CertificateExtensions.Add(new X509BasicConstraintsExtension(false, false, 0, true));
            request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature, true));
            request.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension([new Oid(usage)], false));
            if (dnsName is not null)
            {
                var san = new SubjectAlternativeNameBuilder();
                san.AddDnsName(dnsName);
                request.CertificateExtensions.Add(san.Build());
            }

            var serial = RandomNumberGenerator.GetBytes(16);
            var from = notBefore ?? DateTimeOffset.UtcNow.AddDays(-1);
            var to = notAfter ?? DateTimeOffset.UtcNow.AddYears(2);
            using var issued = request.Create(ca, from, to, serial);

            // with private key and exportable (Kestrel and HttpClientHandler need it)
            // Exportable is required on Windows, otherwise the tests cannot write the certificate to a .pfx file again
            return new X509Certificate2(issued.CopyWithPrivateKey(key).Export(X509ContentType.Pfx), (string?)null, X509KeyStorageFlags.Exportable);
        }
    }
}
