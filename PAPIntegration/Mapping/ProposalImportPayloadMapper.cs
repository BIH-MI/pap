using AutoMapper;
using PAPIntegration.Contracts;
using PAPIntegration.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAPIntegration.Mapping
{
    public sealed class ProposalImportPayloadMapper : IProposalImportPayloadMapper
    {
        private readonly IMapper _mapper;

        public ProposalImportPayloadMapper(IMapper mapper)
        {
            _mapper = mapper;
        }

        public ProposalImportPayload Map(
            ProposalDetailsDto proposalDetailsDto,
            Guid tenantId,
            IReadOnlyCollection<ImportedFilePayload> files)
        {
            ArgumentNullException.ThrowIfNull(proposalDetailsDto);

            var payload = _mapper.Map<ProposalImportPayload>(proposalDetailsDto);
            payload.TenantId = tenantId;
            payload.ImportedAtUtc = DateTime.UtcNow;
            payload.Files = [.. files];

            return payload;
        }
    }
}
