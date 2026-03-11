using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAP.Domain.Models.Staging
{
    public enum StagingFileCategory
    {
        Unknown = 0,
        ProposalPdf,
        FeasibilityQuery,
        EthicsVote,
        GeneralAppendix,
        ContractCondition,
        ContractDraft
    }
}
