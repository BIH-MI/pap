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
using PAPWorker.Security;

namespace PAPWorker.Test
{
    public class ClientCertificateValidatorTests
    {
        private static readonly System.Security.Cryptography.X509Certificates.X509Certificate2 Ca = TestCertificates.CreateCa("PAP test CA");

        private static string Fingerprint(System.Security.Cryptography.X509Certificates.X509Certificate2 certificate) =>
            certificate.GetCertHashString(HashAlgorithmName.SHA256);

        [Fact]
        public void ClientCertificateOfTheCaInTheAllowList_IsAccepted()
        {
            var client = TestCertificates.CreateClient(Ca);

            Assert.True(ClientCertificateValidator.IsValid(client, Ca, [Fingerprint(client)]));
        }

        [Fact]
        public void FingerprintInOpensslFormat_IsAccepted()
        {
            var client = TestCertificates.CreateClient(Ca);
            var openssl = string.Join(':', Enumerable.Range(0, 32).Select(i => Fingerprint(client).Substring(i * 2, 2))).ToLowerInvariant();

            Assert.True(ClientCertificateValidator.IsValid(client, Ca, [openssl]));
        }

        [Fact]
        public void CertificateOfAnotherCa_IsRejected_EvenIfAllowListed()
        {
            var other = TestCertificates.CreateClient(TestCertificates.CreateCa("Other CA"));

            Assert.False(ClientCertificateValidator.IsValid(other, Ca, [Fingerprint(other)]));
        }

        [Fact]
        public void CertificateNotInAllowList_IsRejected()
        {
            var client = TestCertificates.CreateClient(Ca);
            var allowed = TestCertificates.CreateClient(Ca, "other");

            Assert.False(ClientCertificateValidator.IsValid(client, Ca, [Fingerprint(allowed)]));
        }

        [Fact]
        public void EmptyAllowList_RejectsEverything()
        {
            Assert.False(ClientCertificateValidator.IsValid(TestCertificates.CreateClient(Ca), Ca, []));
        }

        [Fact]
        public void ExpiredCertificate_IsRejected()
        {
            var expired = TestCertificates.CreateClient(Ca, notBefore: DateTimeOffset.UtcNow.AddDays(-10), notAfter: DateTimeOffset.UtcNow.AddDays(-1));

            Assert.False(ClientCertificateValidator.IsValid(expired, Ca, [Fingerprint(expired)]));
        }

        [Fact]
        public void ServerCertificateWithoutClientUsage_IsRejected()
        {
            var server = TestCertificates.CreateServer(Ca, "papworker");

            Assert.False(ClientCertificateValidator.IsValid(server, Ca, [Fingerprint(server)]));
        }

        [Fact]
        public void MissingCertificate_IsRejected()
        {
            Assert.False(ClientCertificateValidator.IsValid(null, Ca, ["00"]));
        }
    }
}
