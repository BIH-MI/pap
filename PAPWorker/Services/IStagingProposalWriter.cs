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

using PAP.Domain.Models.Staging;
using PAPIntegration.Contracts;

namespace PAPWorker.Services
{
    public interface IStagingProposalWriter
    {
        Task<bool> ExistsAsync(
        Guid tenantId,
        string sourceSystem,
        string externalRequestId,
        CancellationToken cancellationToken);

        /// <summary>Stages the proposal; false if it is already staged (unique per tenant, source and external id).</summary>
        Task<bool> WriteAsync(
            Guid tenantId,
            string sourceSystem,
            string externalRequestId,
            string correlationId,
            ProposalImportPayload payload,
            IReadOnlyCollection<StagingProposalFile> files,
            CancellationToken cancellationToken);
    }
}
