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

using Microsoft.EntityFrameworkCore;
using Npgsql;
using PAP.Domain.DAL;
using PAP.Domain.Models.Staging;
using PAPIntegration.Contracts;
using PAPIntegration.Serialization;

namespace PAPWorker.Services
{
    public sealed class StagingProposalWriter : IStagingProposalWriter
    {
        private readonly StagingContext _stagingContext;

        public StagingProposalWriter(StagingContext stagingContext)
        {
            _stagingContext = stagingContext;
        }

        public Task<bool> ExistsAsync(
            Guid tenantId,
            string sourceSystem,
            string externalRequestId,
            CancellationToken cancellationToken)
        {
            return _stagingContext.Set<StagingProposal>().AnyAsync(
                x => x.TenantId == tenantId
                     && x.SourceSystem == sourceSystem
                     && x.ExternalRequestId == externalRequestId,
                cancellationToken);
        }

        public async Task<bool> WriteAsync(
            Guid tenantId,
            string sourceSystem,
            string externalRequestId,
            string correlationId,
            ProposalImportPayload payload,
            IReadOnlyCollection<StagingProposalFile> files,
            CancellationToken cancellationToken)
        {
            var proposal = new StagingProposal
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                SourceSystem = sourceSystem,
                ExternalRequestId = externalRequestId,
                PayloadType = nameof(ProposalImportPayload),
                SchemaVersion = 1,
                PayloadJson = IntegrationJsonSerializer.Serialize(payload),
                CorrelationId = correlationId,
                Status = 0,
                Attempts = 0,
                ReceivedAtUtc = DateTimeOffset.UtcNow,
                Files = [.. files]
            };

            _stagingContext.Set<StagingProposal>().Add(proposal);
            try
            {
                await _stagingContext.SaveChangesAsync(cancellationToken);
                return true;
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                // another run staged the same proposal in the meantime (unique index); nothing to do
                _stagingContext.ChangeTracker.Clear();
                return false;
            }
        }
    }
}
