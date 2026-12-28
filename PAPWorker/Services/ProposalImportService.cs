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

using Microsoft.Extensions.Options;
using PAP.Domain.Models.Staging;
using PAPIntegration.Contracts;
using PAPIntegration.Dtos;
using PAPIntegration.Mapping;
using PAPIntegration.Tracing;
using PAPWorker.Options;

namespace PAPWorker.Services
{
    public sealed class ProposalImportService : IProposalImportService
    {
        private const string SourceSystem = "FDPG";

        private readonly IProposalService _proposalService;
        private readonly IProposalImportPayloadMapper _payloadMapper;
        private readonly ICorrelationIdFactory _correlationIdFactory;
        private readonly IStagingProposalWriter _stagingProposalWriter;
        private readonly IStagingProposalFileFactory _stagingProposalFileFactory;
        private readonly ILogger<ProposalImportService> _logger;
        private readonly Guid _tenantId;
        private readonly PanelQuery _panelQuery;
        private readonly ProposalDto.LocationStateEnum? _locationState;

        // MII location names, loaded once per service instance when the first institute needs one
        private IReadOnlyDictionary<string, string>? _locationLabels;

        public ProposalImportService(
            IProposalService proposalService,
            IProposalImportPayloadMapper payloadMapper,
            ICorrelationIdFactory correlationIdFactory,
            IStagingProposalWriter stagingProposalWriter,
            IStagingProposalFileFactory stagingProposalFileFactory,
            IOptions<FdpgImportOptions> fdpgImportOptions,
            ILogger<ProposalImportService> logger)
        {
            _proposalService = proposalService ?? throw new ArgumentNullException(nameof(proposalService));
            _payloadMapper = payloadMapper ?? throw new ArgumentNullException(nameof(payloadMapper));
            _correlationIdFactory = correlationIdFactory ?? throw new ArgumentNullException(nameof(correlationIdFactory));
            _stagingProposalWriter = stagingProposalWriter ?? throw new ArgumentNullException(nameof(stagingProposalWriter));
            _stagingProposalFileFactory = stagingProposalFileFactory ?? throw new ArgumentNullException(nameof(stagingProposalFileFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            ArgumentNullException.ThrowIfNull(fdpgImportOptions);
            _tenantId = fdpgImportOptions.Value.TenantId;
            _panelQuery = fdpgImportOptions.Value.PanelQuery;
            _locationState = fdpgImportOptions.Value.LocationState;

            if (_tenantId == Guid.Empty)
            {
                throw new InvalidOperationException("FdpgImportOptions.TenantId must be configured.");
            }
        }

        public async Task ImportPendingProposalsAsync(CancellationToken cancellationToken)
        {
            var proposals = await _proposalService.GetAllAsync(
                    panelQuery: _panelQuery,
                    locationState: _locationState,
                    cancellationToken: cancellationToken);

            _logger.LogInformation(
                "Es wurden {ProposalCount} Proposals aus der Schnittstelle geladen.",
                proposals.Count());

            foreach (var proposal in proposals)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var externalRequestId = proposal.Id;
                var correlationId = _correlationIdFactory.Create();

                using (SerilogCorrelationScope.Begin(correlationId, externalRequestId, _tenantId))
                {
                    try
                    {
                        _logger.LogInformation(
                            "Beginne Import fuer Proposal {ExternalRequestId}.",
                            externalRequestId);

                        var exists = await _stagingProposalWriter.ExistsAsync(
                            _tenantId,
                            SourceSystem,
                            externalRequestId,
                            cancellationToken);

                        if (exists)
                        {
                            _logger.LogInformation(
                                "Proposal {ExternalRequestId} ist bereits im Staging vorhanden und wird uebersprungen.",
                                externalRequestId);

                            continue;
                        }

                        var details = await _proposalService.GetByIdAsync(externalRequestId, cancellationToken);
                        if (details is null)
                        {
                            _logger.LogWarning(
                                "Proposal-Details fuer {ExternalRequestId} konnten nicht geladen werden.",
                                externalRequestId);

                            continue;
                        }

                        if (details.Applicant?.Institute is { } institute)
                            institute.Name = await InstituteNameAsync(institute, cancellationToken);

                        var stagedFiles = new List<StagingProposalFile>();
                        var payloadFiles = new List<ImportedFilePayload>();

                        //await AddProposalPdfIfAvailableAsync(
                        //    details,
                        //    stagedFiles,
                        //    payloadFiles,
                        //    cancellationToken);

                        await AddUploadFilesAsync(
                            details,
                            stagedFiles,
                            payloadFiles,
                            cancellationToken);

                        var payload = _payloadMapper.Map(details, _tenantId, payloadFiles);

                        var written = await _stagingProposalWriter.WriteAsync(
                            _tenantId,
                            SourceSystem,
                            details.Id,
                            correlationId,
                            payload,
                            stagedFiles,
                            cancellationToken);

                        if (!written)
                        {
                            _logger.LogInformation(
                                "Proposal {ExternalRequestId} wurde inzwischen von einem anderen Lauf ins Staging geschrieben und wird uebersprungen.",
                                details.Id);

                            continue;
                        }

                        _logger.LogInformation(
                            "Proposal {ExternalRequestId} wurde erfolgreich ins Staging geschrieben. Dateien: {FileCount}",
                            details.Id,
                            stagedFiles.Count);
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        _logger.LogInformation(
                            "Import fuer Proposal {ExternalRequestId} wurde abgebrochen.",
                            externalRequestId);

                        throw;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "Fehler beim Import des Proposals {ExternalRequestId} in das Staging.",
                            externalRequestId);
                    }
                }
            }

            _logger.LogInformation("Synchronisation der Proposals abgeschlossen.");
        }

        /// <summary>
        /// Name of the institute. An institute that is an MII location has no name in the API, only the key of the
        /// location (e.g. <c>UKF</c>); its display name comes from the API's location list.
        /// </summary>
        private async Task<string?> InstituteNameAsync(InstituteDto institute, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(institute.Name) || string.IsNullOrWhiteSpace(institute.MiiLocation))
                return institute.Name;

            if (_locationLabels is null)
            {
                try
                {
                    _locationLabels = await _proposalService.GetLocationLabelsAsync(cancellationToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // the key is still better than no institute; try again with the next proposal
                    _logger.LogWarning(ex, "Die MII-Standorte konnten nicht geladen werden, es wird der Standort-Schluessel verwendet.");
                    return institute.MiiLocation;
                }
            }

            return InstituteName(institute, _locationLabels);
        }

        /// <summary>Name of the institute, else the display name of its MII location, else the key of the location.</summary>
        public static string? InstituteName(InstituteDto? institute, IReadOnlyDictionary<string, string> locationLabels)
        {
            if (!string.IsNullOrWhiteSpace(institute?.Name))
                return institute.Name;
            if (string.IsNullOrWhiteSpace(institute?.MiiLocation))
                return institute?.Name;
            return locationLabels.TryGetValue(institute.MiiLocation, out var label) ? label : institute.MiiLocation;
        }

        private async Task AddProposalPdfIfAvailableAsync(
            ProposalDetailsDto details,
            List<StagingProposalFile> stagedFiles,
            List<ImportedFilePayload> payloadFiles,
            CancellationToken cancellationToken)
        {
            var proposalPdfBytes = await TryDownloadProposalPdfAsync(details.Id, cancellationToken);

            if (proposalPdfBytes is not { Length: > 0 })
            {
                return;
            }

            var proposalPdfFile = _stagingProposalFileFactory.Create(
                externalFileId: $"proposal-pdf:{details.Id}",
                fileName: $"proposal-{details.Id}.pdf",
                contentType: "application/pdf",
                content: proposalPdfBytes,
                fileCategory: StagingFileCategory.ProposalPdf);

            stagedFiles.Add(proposalPdfFile);
            payloadFiles.Add(ToImportedFilePayload(proposalPdfFile));

            _logger.LogInformation(
                "Proposal-PDF fuer Proposal {ExternalRequestId} wurde geladen.",
                details.Id);
        }

        private async Task AddUploadFilesAsync(
            ProposalDetailsDto details,
            List<StagingProposalFile> stagedFiles,
            List<ImportedFilePayload> payloadFiles,
            CancellationToken cancellationToken)
        {
            if (details.Uploads is null || details.Uploads.Count == 0)
            {
                _logger.LogInformation(
                    "Proposal {ExternalRequestId} enthaelt keine Uploads.",
                    details.Id);

                return;
            }

            foreach (var upload in details.Uploads)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var fileBytes = await _proposalService.DownloadUploadAsync(details.Id, upload.Id, cancellationToken);

                if (fileBytes is not { Length: > 0 })
                {
                    _logger.LogWarning(
                        "Upload {ExternalFileId} fuer Proposal {ExternalRequestId} ist leer und wird uebersprungen.",
                        upload.Id,
                        details.Id);

                    continue;
                }

                var contentType = ResolveContentType(upload);
                var fileCategory = MapFileCategory(upload.Type);

                var stagingFile = _stagingProposalFileFactory.Create(
                    externalFileId: upload.Id,
                    fileName: upload.FileName,
                    contentType: contentType,
                    content: fileBytes,
                    fileCategory: fileCategory);

                stagedFiles.Add(stagingFile);

                var payloadFile = FdpgImportMapper.ToFilePayload(upload);
                payloadFile.FileSize = stagingFile.FileSize;
                payloadFile.ChecksumAlgorithm = stagingFile.ChecksumAlgorithm;
                payloadFile.ChecksumHex = stagingFile.ChecksumHex;
                payloadFile.FileRole = fileCategory.ToString();

                payloadFiles.Add(payloadFile);

                _logger.LogInformation(
                    "Upload geladen. Proposal={ExternalRequestId} FileId={ExternalFileId} FileName={FileName} Category={FileCategory} Size={FileSize}",
                    details.Id,
                    upload.Id,
                    upload.FileName,
                    fileCategory,
                    stagingFile.FileSize);
            }
        }

        private async Task<byte[]?> TryDownloadProposalPdfAsync(
            string proposalId,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _proposalService.DownloadProposalPdfAsync(proposalId, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Proposal-PDF fuer Proposal {ExternalRequestId} konnte nicht geladen werden.",
                    proposalId);

                return null;
            }
        }

        private static ImportedFilePayload ToImportedFilePayload(StagingProposalFile file)
        {
            return new ImportedFilePayload
            {
                ExternalFileId = file.ExternalFileId,
                FileName = file.FileName,
                ContentType = file.ContentType,
                FileSize = file.FileSize,
                ChecksumAlgorithm = file.ChecksumAlgorithm,
                ChecksumHex = file.ChecksumHex,
                FileRole = file.FileCategory.ToString()
            };
        }

        private static string ResolveContentType(UploadGetDto upload)
        {
            var contentType = UploadGetDto.MimetypeEnumToJsonValue(upload.Mimetype);

            return string.IsNullOrWhiteSpace(contentType)
                ? "application/octet-stream"
                : contentType;
        }

        private static StagingFileCategory MapFileCategory(string? uploadType)
        {
            if (string.IsNullOrWhiteSpace(uploadType))
            {
                return StagingFileCategory.Unknown;
            }

            return uploadType switch
            {
                "ETHIC_VOTE" => StagingFileCategory.EthicsVote,
                "FEASIBILITY_QUERY" => StagingFileCategory.FeasibilityQuery,
                "CONTRACT_CONDITION" => StagingFileCategory.ContractCondition,
                "CONTRACT_DRAFT" => StagingFileCategory.ContractDraft,
                "GENERAL_APPENDIX" => StagingFileCategory.GeneralAppendix,
                "PROPOSAL_PDF" => StagingFileCategory.ProposalPdf,
                _ => StagingFileCategory.Unknown
            };
        }
    }
}
