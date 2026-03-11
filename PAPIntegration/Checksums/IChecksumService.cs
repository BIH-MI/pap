using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAPIntegration.Checksums
{
    public interface IChecksumService
    {
        string Algorithm { get; }
        string ComputeHex(byte[] content);
    }
}
