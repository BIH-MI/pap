using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAPIntegration.Contracts
{
    public sealed class ProjectImportPayload
    {
        public string? PublicId { get; set; }
        public string? Position { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

        public List<string> Financiation { get; set; }
        public string? FinanciationOther { get; set; }

        public List<string> ProjectKind { get; set; } 
        public string? ProjectKindOther { get; set; }

        public string? CentrumOther { get; set; }

        public string? Status { get; set; }
        public DateTime? DateCreatedUtc { get; set; }

        public bool EthicsCommitteeLater { get; set; }
    }
}
