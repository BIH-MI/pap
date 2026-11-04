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

namespace PAPWorker.Security
{
    /// <summary>
    /// Accepts only a valid client certificate issued by the configured CA, with client authentication usage
    /// and a fingerprint from the allow list (fail-closed).
    /// </summary>
    public static class ClientCertificateValidator
    {
        private const string ClientAuthenticationOid = "1.3.6.1.5.5.7.3.2";

        public static bool IsValid(X509Certificate2? certificate, X509Certificate2 clientCa, IEnumerable<string> allowedThumbprints, DateTime? now = null)
        {
            if (certificate is null)
                return false;

            var allowed = allowedThumbprints.Select(Normalize).Where(t => t.Length > 0).ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (allowed.Count == 0 || !allowed.Contains(certificate.GetCertHashString(HashAlgorithmName.SHA256)))
                return false;

            var at = now ?? DateTime.Now;
            if (at < certificate.NotBefore || at > certificate.NotAfter)
                return false;

            var usage = certificate.Extensions.OfType<X509EnhancedKeyUsageExtension>().FirstOrDefault();
            if (usage is not null && !usage.EnhancedKeyUsages.Cast<Oid>().Any(o => o.Value == ClientAuthenticationOid))
                return false;

            using var chain = new X509Chain();
            chain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
            chain.ChainPolicy.CustomTrustStore.Add(clientCa);
            chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
            chain.ChainPolicy.VerificationTime = at;
            return chain.Build(certificate);
        }

        public static string Normalize(string thumbprint) =>
            new([.. thumbprint.Where(Uri.IsHexDigit)]);
    }
}
