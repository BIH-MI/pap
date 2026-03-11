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
                .ForMember(d => d.Description, o => o.Ignore())

                ;

            CreateMap<ProposalDetailsDto, ProjectImportPayload>()
                .ForMember(d => d.PublicId, o => o.MapFrom(s => s.ProjectAbbreviation))
                .ForMember(d => d.Position, o => o.MapFrom(_ => "UAC-Geschäftsstelle"))
                .ForMember(d => d.Description, o => o.MapFrom(s =>
                    (s.UserProject.ProjectDetails.SimpleProjectDescription ?? string.Empty)
                    + "\n\nSiehe Anlage Projektantrag"))
                .ForMember(d => d.Name, o => o.MapFrom(s => s.UserProject.GeneralProjectInformation.ProjectTitle))
                .ForMember(d => d.Financiation, o => o.MapFrom(_ => new List<string> { "Other" }))
                .ForMember(d => d.FinanciationOther, o => o.MapFrom(s => s.UserProject.GeneralProjectInformation.ProjectFunding))
                .ForMember(d => d.ProjectKind, o => o.MapFrom(_ => new List<string> { "Other" }))
                .ForMember(d => d.ProjectKindOther, o => o.MapFrom(_ => "FDPG Nutzungsprojekt"))
                .ForMember(d => d.CentrumOther, o => o.MapFrom(s => s.Applicant.Institute.Name))
                .ForMember(d => d.Status, o => o.MapFrom(_ => "Draft"))
                .ForMember(d => d.DateCreatedUtc, o => o.MapFrom(s => s.CreatedAt.DateTime))
                .ForMember(d => d.EthicsCommitteeLater, o => o.MapFrom(s =>
                    !(s.UserProject.EthicVote.IsDone ?? false) || !s.UserProject.EthicVote.IsExisting))
                
                ;

            CreateMap<ProposalDetailsDto, DataRequestImportPayload>()
                .ForMember(d => d.DataProtection, o => o.MapFrom(_ => "InVote"))
                .ForMember(d => d.CtoNo, o => o.MapFrom(_ => "noch in Abstimmung"))
                .ForMember(d => d.Status, o => o.MapFrom(_ => "Requested"))
                .ForMember(d => d.DataDescription, o => o.MapFrom(s =>
                    $"({s.RequestedData.DataInfo}\n{s.RequestedData.PatientInfo}\nAnzahl:{s.RequestedData.DesiredDataAmount}"))
                .ForMember(d => d.DateCreatedUtc, o => o.MapFrom(s => s.CreatedAt.DateTime))
                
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
