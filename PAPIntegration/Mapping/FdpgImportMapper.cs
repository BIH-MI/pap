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

using PAP.Domain.Models.PAP.Request;
using PAPIntegration.Contracts;
using PAPIntegration.Dtos;

namespace PAPIntegration.Mapping
{
    /// <summary>
    /// Converts an FDPG proposal into the staging import payload. Almost every value is derived, so the mapping is
    /// written out instead of generated. Parts of the proposal may be missing; the derived values are then null (or
    /// false), as before.
    /// </summary>
    public static class FdpgImportMapper
    {
        public const string SourceSystem = "FDPG";

        /// <summary>The payload without tenant, import time and files, which the caller sets.</summary>
        public static ProposalImportPayload ToPayload(ProposalDetailsDto details) => new()
        {
            SourceSystem = SourceSystem,
            ExternalRequestId = details.Id,
            RawProposalId = details.Id,
            Project = ToProjectPayload(details),
            DataRequest = ToDataRequestPayload(details),
        };

        public static ProjectImportPayload ToProjectPayload(ProposalDetailsDto details)
        {
            var project = details.UserProject;
            return new()
            {
                Petname = details.ProjectAbbreviation,
                Description = project?.ProjectDetails == null ? null
                    : (project.ProjectDetails.SimpleProjectDescription ?? string.Empty) + "\n\nSiehe Anlage Projektantrag",
                Name = project?.GeneralProjectInformation?.ProjectTitle,
                Financiation = [Financiation.Other.ToString()],
                FinanciationOther = project?.GeneralProjectInformation?.ProjectFunding,
                ProjectKind = [ProjectKind.Other.ToString()],
                ProjectKindOther = "FDPG Nutzungsprojekt",
                CentrumOther = details.Applicant?.Institute?.Name,
                Status = ProjectStatus.Draft.ToString(),
                DateCreatedUtc = details.CreatedAt.UtcDateTime,
                EthicsCommitteeLater = project?.EthicVote != null
                    && (!(project.EthicVote.IsDone ?? false) || !project.EthicVote.IsExisting),
            };
        }

        public static DataRequestImportPayload ToDataRequestPayload(ProposalDetailsDto details)
        {
            var data = details.RequestedData;
            return new()
            {
                DataProtection = DataProtection.InVote.ToString(),
                CtoNo = "noch in Abstimmung",
                Status = RequestStatus.Requested.ToString(),
                DataDescription = data == null ? null : $"{data.DataInfo}\n{data.PatientInfo}\nAnzahl:{data.DesiredDataAmount}",
                DateCreatedUtc = details.CreatedAt.UtcDateTime,
            };
        }

        /// <summary>A file of the proposal; size, checksum and role are set when the content is downloaded.</summary>
        public static ImportedFilePayload ToFilePayload(UploadGetDto upload) => new()
        {
            ExternalFileId = upload.Id,
            FileName = upload.FileName,
            ContentType = UploadGetDto.MimetypeEnumToJsonValue(upload.Mimetype),
            ChecksumHex = null!,
            FileRole = null!,
        };
    }
}
