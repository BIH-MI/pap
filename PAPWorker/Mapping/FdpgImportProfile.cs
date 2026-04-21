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
using PAP.Domain.Models.PAP.Request;
using PAPIntegration.Contracts;
using PAPIntegration.Dtos;

namespace PAPWorker.Mapping
{
    public class FdpgImportProfile : Profile
    {
        public FdpgImportProfile()
        {
            CreateMap<ProposalDetailsDto, ProposalImportPayload>()
                .ForMember(d => d.TenantId, o => o.Ignore())
                .ForMember(d => d.SourceSystem, o => o.MapFrom(_ => "FDPG"))
                .ForMember(d => d.ExternalRequestId, o => o.MapFrom(s => s.Id))
                .ForMember(d => d.RawProposalId, o => o.MapFrom(s => s.Id))
                .ForMember(d => d.ImportedAtUtc, o => o.Ignore())
                .ForMember(d => d.Project, o => o.MapFrom(s => s))
                .ForMember(d => d.DataRequest, o => o.MapFrom(s => s))
                .ForMember(d => d.Files, o => o.Ignore())
                .ForMember(d => d.Title, o => o.Ignore())
                ;

            CreateMap<ProposalDetailsDto, ProjectImportPayload>()
                .ForMember(d => d.Petname, o => o.MapFrom(s => s.ProjectAbbreviation))
                .ForMember(d => d.Description, o => o.MapFrom(s =>
                    (s.UserProject.ProjectDetails.SimpleProjectDescription ?? string.Empty)
                    + "\n\nSiehe Anlage Projektantrag"))
                .ForMember(d => d.Name, o => o.MapFrom(s => s.UserProject.GeneralProjectInformation.ProjectTitle))
                .ForMember(d => d.Financiation, o => o.MapFrom(_ => new List<string> { Financiation.Other.ToString() }))
                .ForMember(d => d.FinanciationOther, o => o.MapFrom(s => s.UserProject.GeneralProjectInformation.ProjectFunding))
                .ForMember(d => d.ProjectKind, o => o.MapFrom(_ => new List<string> { ProjectKind.Other.ToString() }))
                .ForMember(d => d.ProjectKindOther, o => o.MapFrom(_ => "FDPG Nutzungsprojekt"))
                .ForMember(d => d.CentrumOther, o => o.MapFrom(s => s.Applicant.Institute.Name))
                .ForMember(d => d.Status, o => o.MapFrom(_ => ProjectStatus.Draft.ToString()))
                .ForMember(d => d.DateCreatedUtc, o => o.MapFrom(s => s.CreatedAt.UtcDateTime))
                .ForMember(d => d.EthicsCommitteeLater, o => o.MapFrom(s =>
                    !(s.UserProject.EthicVote.IsDone ?? false) || !s.UserProject.EthicVote.IsExisting))
                
                ;

            CreateMap<ProposalDetailsDto, DataRequestImportPayload>()
                .ForMember(d => d.DataProtection, o => o.MapFrom(_ => DataProtection.InVote.ToString()))
                .ForMember(d => d.CtoNo, o => o.MapFrom(_ => "noch in Abstimmung"))
                .ForMember(d => d.Status, o => o.MapFrom(_ => RequestStatus.Requested.ToString()))
                .ForMember(d => d.DataDescription, o => o.MapFrom(s =>
                    $"({s.RequestedData.DataInfo}\n{s.RequestedData.PatientInfo}\nAnzahl:{s.RequestedData.DesiredDataAmount}"))
                .ForMember(d => d.DateCreatedUtc, o => o.MapFrom(s => s.CreatedAt.UtcDateTime))
                
                ;

            CreateMap<UploadGetDto, ImportedFilePayload>()
                .ForMember(d => d.ExternalFileId, o => o.MapFrom(s => s.Id))
                .ForMember(d => d.FileName, o => o.MapFrom(s => s.FileName))
                .ForMember(d => d.ContentType, o => o.MapFrom(s => UploadGetDto.MimetypeEnumToJsonValue(s.Mimetype)))
                .ForMember(d => d.FileSize, o => o.Ignore())
                .ForMember(d => d.ChecksumAlgorithm, o => o.Ignore())
                .ForMember(d => d.ChecksumHex, o => o.Ignore())
                .ForMember(d => d.FileRole, o => o.Ignore())
                
                ;
        }
    }
}
