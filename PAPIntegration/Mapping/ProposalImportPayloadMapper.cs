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

using AutoMapper;
using PAPIntegration.Contracts;
using PAPIntegration.Dtos;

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
