using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAPIntegration.Contracts
{
    public sealed class DataRequestImportPayload
    {
        public string? DataProtection { get; set; }
        public string? CtoNo { get; set; }
        public string? Status { get; set; }
        public string? DataDescription { get; set; }
        public DateTimeOffset? DateCreatedUtc { get; set; }
    }
}
