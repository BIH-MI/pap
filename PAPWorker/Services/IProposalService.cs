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

using PAPIntegration.Dtos;

namespace PAPWorker.Services
{
    public interface IProposalService
    {
        public Task<IEnumerable<ProposalDto>> GetAllAsync(PanelQuery panelQuery, ProposalDto.LocationStateEnum? locationState = null, CancellationToken cancellationToken = default);
        public Task<ProposalDetailsDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
        public Task<byte[]> DownloadProposalPdfAsync(string proposalId, CancellationToken cancellationToken = default);
        public Task<byte[]> DownloadUploadAsync(string proposalId, string uploadId, CancellationToken cancellationToken = default);

        /// <summary>Display names of the MII locations by their key (<see cref="InstituteDto.MiiLocation"/>).</summary>
        public Task<IReadOnlyDictionary<string, string>> GetLocationLabelsAsync(CancellationToken cancellationToken = default);
    }
}
