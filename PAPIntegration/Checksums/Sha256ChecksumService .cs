using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PAPIntegration.Checksums
{
    public sealed class Sha256ChecksumService : IChecksumService
    {
        public string Algorithm => "SHA256";

        public string ComputeHex(byte[] content)
        {
            ArgumentNullException.ThrowIfNull(content);
            return Convert.ToHexString(SHA256.HashData(content));
        }
    }
}
