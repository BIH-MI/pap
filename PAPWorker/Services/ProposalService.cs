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

using Microsoft.AspNetCore.WebUtilities;
using PAPIntegration.Dtos;
using PAPIntegration.Serialization;
using System.Text.Json;

namespace PAPWorker.Services
{
    /// <summary>
    /// Service for retrieving and downloading proposals and related files from the remote proposals API.
    /// </summary>
    /// <remarks>
    /// Uses an injected <see cref="HttpClient"/> (typically configured with a BaseAddress, auth, etc.).
    /// Most endpoints require the header <c>x-selected-role</c> to be set (here: <c>DizMember</c>).
    /// </remarks>
    public class ProposalService(
        HttpClient httpClient,
        ILogger<ProposalService> logger,
        JsonSerializerOptionsProvider jsonSerializerOptionsProvider) : IProposalService
    {
        /// <summary>
        /// The injected HTTP client used to communicate with the remote proposals API.
        /// </summary>
        private readonly HttpClient _httpClient = httpClient;

        /// <summary>
        /// Logger instance for diagnostics and error tracing.
        /// </summary>
        private readonly ILogger<ProposalService> _logger = logger;

        /// <summary>
        /// JSON serializer options used for consistent (de)serialization (e.g. naming policy, converters).
        /// </summary>
        private readonly JsonSerializerOptions _jsonSerializerOptions = jsonSerializerOptionsProvider.Options;

        /// <summary>
        /// Retrieves all proposals for a given panel query (workflow/status bucket).
        /// </summary>
        /// <param name="panelQuery">
        /// The panel query/status filter to apply. Defaults to <see cref="PanelQuery.DIZ_FINISHED"/>.
        /// </param>
        /// <param name="cancellationToken">Token for cancelling the asynchronous operation.</param>
        /// <returns>A sequence of <see cref="ProposalDto"/> items (empty if none).</returns>
        /// <exception cref="HttpRequestException">If the HTTP response returns an error status.</exception>
        /// <exception cref="OperationCanceledException">If the operation is cancelled via <paramref name="cancellationToken"/>.</exception>
        public async Task<IEnumerable<ProposalDto>> GetAllAsync(
            PanelQuery panelQuery = PanelQuery.DIZ_FINISHED,
            ProposalDto.LocationStateEnum? locationState = null,
            CancellationToken cancellationToken = default)
        {
            // Build the "proposals?order=...&sortBy=...&panelQuery=..." URI.
            var uri = BuildProposalsUri(panelQuery);

            // Create HTTP request for the proposals endpoint.
            var request = new HttpRequestMessage(HttpMethod.Get, uri);

            // The backend requires selecting a role; here it's always DizMember.
            request.Headers.Add("x-selected-role", "DizMember");

            // Send the request and throw if non-success HTTP status code.
            var response = await _httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            // Read response body as JSON string and deserialize into a list of DTOs.
            var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var proposals =
                JsonSerializer.Deserialize<List<ProposalDto>>(contentStream, _jsonSerializerOptions)
                ?? Enumerable.Empty<ProposalDto>();

            if (locationState.HasValue)
            {
                proposals = [.. proposals.Where(p => p.LocationState == locationState.Value)];
            }

            // Return list or empty enumerable if deserialization returned null.
            return proposals;
        }

        /// <summary>
        /// Retrieves proposal details by its identifier.
        /// </summary>
        /// <param name="id">The proposal identifier.</param>
        /// <param name="cancellationToken">Token for cancelling the asynchronous operation.</param>
        /// <returns>
        /// A <see cref="ProposalDetailsDto"/> if found/returned by the API; otherwise <c>null</c>.
        /// </returns>
        /// <exception cref="HttpRequestException">If the HTTP response returns an error status.</exception>
        /// <exception cref="OperationCanceledException">If the operation is cancelled via <paramref name="cancellationToken"/>.</exception>
        public async Task<ProposalDetailsDto?> GetByIdAsync(string id, CancellationToken cancellationToken)
        {
            // Endpoint for a single proposal by ID.
            var uri = $"proposals/{id}";

            // Create request and set required role header.
            var request = new HttpRequestMessage(HttpMethod.Get, uri);
            request.Headers.Add("x-selected-role", "DizMember");

            // Execute request; throw on non-success.
            var response = await _httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            // Deserialize response JSON into details DTO.
            var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var dto = JsonSerializer.Deserialize<ProposalDetailsDto>(contentStream, _jsonSerializerOptions);

            if (dto is not null)
            {
                var unknown = RemoveUnknownHistoryEvents(dto);
                if (unknown.Count > 0)
                    _logger.LogWarning("Proposal {ProposalId}: skipped {Count} history event(s) of unknown type: {Types}",
                        id, unknown.Count, string.Join(", ", unknown.Distinct()));
            }

            return dto;
        }

        /// <summary>
        /// Removes history events whose type is newer than <see cref="HistoryEventGetDto.TypeEnum"/>. The history is
        /// not imported, so a new event type of the API must not stop the import of the proposal.
        /// </summary>
        /// <returns>The types of the removed events as sent by the API.</returns>
        public static IReadOnlyList<string> RemoveUnknownHistoryEvents(ProposalDetailsDto dto)
        {
            var unknown = dto.History.Where(h => h.Type is null).Select(h => h.TypeValue ?? "(null)").ToList();
            dto.History.RemoveAll(h => h.Type is null);
            return unknown;
        }

        /// <summary>
        /// Builds the query-string URI for retrieving proposals with consistent sorting and a panel filter.
        /// </summary>
        /// <param name="query">Panel/status query to be sent as <c>panelQuery</c> parameter.</param>
        /// <returns>The relative URI (e.g. <c>proposals?order=desc&amp;sortBy=_id&amp;panelQuery=DIZ_FINISHED</c>).</returns>
        public string BuildProposalsUri(PanelQuery query)
        {
            // Define query-string parameters expected by the proposals endpoint.
            var queryParams = new Dictionary<string, string?>
            {
                ["order"] = "desc",
                ["sortBy"] = "_id",
                ["panelQuery"] = query.ToString()
            };

            // Append query-string parameters to the base "proposals" path.
            var uri = QueryHelpers.AddQueryString("proposals", queryParams);

            return uri;
        }

        /// <summary>
        /// Downloads an uploaded file (referenced by uploadId) belonging to a proposal.
        /// </summary>
        /// <remarks>
        /// This is a two-step process:
        /// 1) Ask the API for a signed download URL.
        /// 2) Download the file bytes from that signed URL.
        /// </remarks>
        /// <param name="proposalId">The proposal identifier.</param>
        /// <param name="uploadId">The upload identifier.</param>
        /// <param name="cancellationToken">Token for cancelling the asynchronous operation.</param>
        /// <returns>File content as a byte array.</returns>
        public async Task<byte[]> DownloadUploadAsync(
            string proposalId,
            string uploadId,
            CancellationToken cancellationToken = default)
        {
            // Step 1: retrieve signed URL from API.
            var signedUrl = await GetUploadDownloadUrlAsync(proposalId, uploadId, cancellationToken);

            // Step 2: download the file using the signed URL.
            return await DownloadFileFromSignedUrlAsync(signedUrl, cancellationToken);
        }

        /// <summary>
        /// Loads the MII locations (key and display name), used to name an institute that only has
        /// <see cref="InstituteDto.MiiLocation"/>.
        /// </summary>
        public async Task<IReadOnlyDictionary<string, string>> GetLocationLabelsAsync(CancellationToken cancellationToken = default)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "locations/key-label");
            request.Headers.Add("x-selected-role", "DizMember");

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var locations = JsonSerializer.Deserialize<List<LocationKeyLabelDto>>(contentStream, _jsonSerializerOptions) ?? [];

            return locations
                .Where(l => !string.IsNullOrWhiteSpace(l.Id) && !string.IsNullOrWhiteSpace(l.Display))
                .GroupBy(l => l.Id)
                .ToDictionary(g => g.Key, g => g.First().Display);
        }

        /// <summary>
        /// Downloads the PDF file for a proposal entry from the remote service.
        /// Only for members of: Researcher, FdpgMember, DataSourceMember
        /// </summary>
        /// <param name="proposalId">The ID of the proposal whose PDF is to be downloaded.</param>
        /// <param name="cancellationToken">Token for cancelling the asynchronous operation.</param>
        /// <returns>A <see cref="byte[]"/> array with the contents of the downloaded PDF file.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="proposalId"/> is null or empty.</exception>
        /// <exception cref="HttpRequestException">If the HTTP response returns an error status.</exception>
        /// <exception cref="OperationCanceledException">If the operation is cancelled via the <paramref name="cancellationToken"/>.</exception>
        public async Task<byte[]> DownloadProposalPdfAsync(string proposalId, CancellationToken cancellationToken = default)
        {
            // Validate input early to avoid accidental "proposals//..." calls.
            if (string.IsNullOrWhiteSpace(proposalId))
                throw new ArgumentNullException(nameof(proposalId));

            // Endpoint for proposal PDF download.
            var uri = $"proposals/{proposalId}/proposalPdfFile";

            // Create request and set required role header.
            var request = new HttpRequestMessage(HttpMethod.Get, uri);
            request.Headers.Add("x-selected-role", "DizMember");

            // Send request; dispose response afterwards.
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            // Read the PDF content.
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var ms = new MemoryStream();

            await stream.CopyToAsync(ms, cancellationToken);

            var pdfBytes = ms.ToArray();

            return pdfBytes;
        }

        /// <summary>
        /// Downloads file bytes from a signed URL (usually issued by the backend for direct object storage access).
        /// </summary>
        /// <param name="signedUrl">The signed URL that grants temporary download access.</param>
        /// <param name="cancellationToken">Token for cancelling the asynchronous operation.</param>
        /// <returns>The downloaded file bytes.</returns>
        /// <remarks>
        /// Uses a separate <see cref="HttpClient"/> instance to call the signed URL directly.
        /// The response is streamed with <see cref="HttpCompletionOption.ResponseHeadersRead"/> to start processing early.
        /// </remarks>
        /// <exception cref="HttpRequestException">If the HTTP response returns an error status.</exception>
        /// <exception cref="OperationCanceledException">If the operation is cancelled via <paramref name="cancellationToken"/>.</exception>
        private static async Task<byte[]> DownloadFileFromSignedUrlAsync(string signedUrl, CancellationToken cancellationToken)
        {
            // Dedicated client for external signed URL download.
            using var client = new HttpClient
            {
                Timeout = TimeSpan.FromMinutes(5)
            };

            // Create request to signed URL.
            using var request = new HttpRequestMessage(HttpMethod.Get, signedUrl);

            // Request headers first; then read content. Throws on non-success.
            using var response = await client.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var ms = new MemoryStream();

            await stream.CopyToAsync(ms, cancellationToken);

            return ms.ToArray();
        }

        /// <summary>
        /// Requests a signed download URL for a specific upload belonging to a proposal.
        /// </summary>
        /// <param name="proposalId">The proposal identifier.</param>
        /// <param name="uploadId">The upload identifier.</param>
        /// <param name="cancellationToken">Token for cancelling the asynchronous operation.</param>
        /// <returns>
        /// The signed URL as a plain string (without surrounding quotes).
        /// </returns>
        /// <exception cref="HttpRequestException">If the HTTP response returns an error status.</exception>
        /// <exception cref="InvalidOperationException">If the API returns an empty URL.</exception>
        /// <exception cref="OperationCanceledException">If the operation is cancelled via <paramref name="cancellationToken"/>.</exception>
        private async Task<string> GetUploadDownloadUrlAsync(string proposalId, string uploadId, CancellationToken cancellationToken)
        {
            // Endpoint that returns a signed URL for downloading the upload.
            var uri = $"proposals/{proposalId}/upload/{uploadId}";

            // Create request and set required role header.
            var request = new HttpRequestMessage(HttpMethod.Get, uri);
            request.Headers.Add("x-selected-role", "DizMember");

            // Send request; dispose response afterwards.
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            // API returns the signed URL as a JSON string (often quoted).
            var url = await response.Content.ReadAsStringAsync(cancellationToken);

            // Ensure we got a usable URL.
            if (string.IsNullOrWhiteSpace(url))
                throw new InvalidOperationException("Download-URL was empty.");

            // Trim quotes in case the response is like: "https://..."
            return url.Trim('"');
        }
    }

    /// <summary>
    /// Represents the available "panel query" filters for proposals (typically workflow states / inboxes).
    /// </summary>
    /// <remarks>
    /// The enum values are serialized via <see cref="Enum.ToString"/> and sent as query parameter <c>panelQuery</c>.
    /// Therefore the names must match what the backend expects.
    /// </remarks>
    public enum PanelQuery
    {
        /// <summary>Archived proposals.</summary>
        ARCHIVED,

        /// <summary>Draft proposals (not submitted).</summary>
        DRAFT,

        /// <summary>Researcher panel: pending.</summary>
        RESEARCHER_PENDING,

        /// <summary>Researcher panel: ongoing.</summary>
        RESEARCHER_ONGOING,

        /// <summary>Researcher panel: finished.</summary>
        RESEARCHER_FINISHED,

        /// <summary>DIZ panel: pending.</summary>
        DIZ_PENDING,

        /// <summary>DIZ panel: ongoing.</summary>
        DIZ_ONGOING,

        /// <summary>DIZ panel: finished.</summary>
        DIZ_FINISHED,

        /// <summary>DIZ panel: requested.</summary>
        DIZ_REQUESTED,

        /// <summary>UAC panel: pending.</summary>
        UAC_PENDING,

        /// <summary>UAC panel: ongoing.</summary>
        UAC_ONGOING,

        /// <summary>UAC panel: finished.</summary>
        UAC_FINISHED,

        /// <summary>UAC panel: requested.</summary>
        UAC_REQUESTED,

        /// <summary>FDPG: requested to check.</summary>
        FDPG_REQUESTED_TO_CHECK,

        /// <summary>FDPG: requested in work.</summary>
        FDPG_REQUESTED_IN_WORK,

        /// <summary>FDPG: pending to check.</summary>
        FDPG_PENDING_TO_CHECK,

        /// <summary>FDPG: pending in work.</summary>
        FDPG_PENDING_IN_WORK,

        /// <summary>FDPG: ongoing to check.</summary>
        FDPG_ONGOING_TO_CHECK,

        /// <summary>FDPG: ongoing in work.</summary>
        FDPG_ONGOING_IN_WORK,

        /// <summary>FDPG: finished.</summary>
        FDPG_FINISHED,

        /// <summary>DIZ: coming up.</summary>
        DIZ_COMING_UP,

        /// <summary>FDPG: overview.</summary>
        FDPG_OVERVIEW,

        /// <summary>Published: draft.</summary>
        PUBLISHED_DRAFT,

        /// <summary>Published: pending.</summary>
        PUBLISHED_PENDING,

        /// <summary>Published: completed.</summary>
        PUBLISHED_COMPLETED,

        /// <summary>FDPG published: requested.</summary>
        FDPG_PUBLISHED_REQUESTED,

        /// <summary>FDPG published: ready.</summary>
        FDPG_PUBLISHED_READY,

        /// <summary>FDPG published: published.</summary>
        FDPG_PUBLISHED_PUBLISHED,

        /// <summary>FDPG published: draft.</summary>
        FDPG_PUBLISHED_DRAFT,

        /// <summary>DMS: pending.</summary>
        DMS_PENDING,

        /// <summary>DMS: approved.</summary>
        DMS_APPROVED
    }

}
