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
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Extensions;
using PAP.Web.Models.ViewModels.File;
using PAP.Web.Models.ViewModels.Material;
using PAP.Web.Models.ViewModels.Project;
using PAP.Web.Shared.Tenant;

namespace PAP.Web.Models.Profiles
{
    public class ProjectProfile : Profile
    {
        public static readonly string CURRENTUSEREMAIL = "currentUserEmail";
        public ProjectProfile()
        {
            CreateMap<PAPFile, AttachmentViewModel>()
                .ForMember(dest => dest.UploadedFile, opt => opt.Ignore())
                ;

            CreateMap<ProjectStatus, KeyValuePair<string, string>>()
                .ConstructUsing((opt, c) => new KeyValuePair<string, string>(opt.ToString(), c.Mapper.Map<string>(opt)));

            CreateMap<LegalBasis, ProjectLegalBasis>().ConvertUsing<EnumProjectMetaConverter<LegalBasis, ProjectLegalBasis>>();
            CreateMap<ProjectLegalBasis, LegalBasis>().ConvertUsing<ProjectMetaEnumConverter<ProjectLegalBasis, LegalBasis>>();

            CreateMap<Financiation, ProjectFinanciation>().ConvertUsing<EnumProjectMetaConverter<Financiation, ProjectFinanciation>>();
            CreateMap<ProjectFinanciation, Financiation>().ConvertUsing<ProjectMetaEnumConverter<ProjectFinanciation, Financiation>>();

            CreateMap<Scope, ProjectScope>().ConvertUsing<EnumProjectMetaConverter<Scope, ProjectScope>>();
            CreateMap<ProjectScope, Scope>().ConvertUsing<ProjectMetaEnumConverter<ProjectScope, Scope>>();

            CreateMap<ProjectKind, PProjectKind>().ConvertUsing<EnumProjectMetaConverter<ProjectKind, PProjectKind>>();
            CreateMap<PProjectKind, ProjectKind>().ConvertUsing<ProjectMetaEnumConverter<PProjectKind, ProjectKind>>();

            CreateMap<Project, EditProjectViewModel>()
                .ForMember(dest => dest.Id, exp => exp.MapFrom(src => src.ID))
                .ForMember(dest => dest.Tenant, exp => exp.Ignore())
                .ForMember(dest => dest.EthicsCommitteeFiles, opt => opt.Ignore())
                .ForMember(dest => dest.EthicsCommitteeFileNames, opt => opt.MapFrom(
                        src => src.Files.Where(x => x.FileType == FileType.EthicsCommittee)
                            .Select(x => x.FileName).ToList()))
                .ForMember(dest => dest.EthicsCommitteeLater, opt => opt.MapFrom(src => src.EthicsCommitteeLater))
                .ForMember(dest => dest.DescriptionFiles, opt => opt.Ignore())
                .ForMember(dest => dest.DescriptionFileNames, opt => opt.MapFrom(
                        src => src.Files.Where(x => x.FileType == FileType.ProjectDescription).AsEnumerable().Select(x => x.FileName)))
                .ForMember(dest => dest.ProposalPdfFileName, opt => opt.MapFrom(
                        src => src.Files.Where(x => x.FileType == FileType.ProposalPdf).Select(x => x.FileName).FirstOrDefault()))
                .ForMember(dest => dest.DescriptionFileNamesCount, opt => opt.MapFrom(
                        src => src.Files.Count(x => x.FileType == FileType.ProjectDescription || x.FileType == FileType.ProposalPdf)))
                .ForMember(dest => dest.EthicsCommitteeFileNamesCount, opt => opt.MapFrom(
                        src => src.Files.Count(x => x.FileType == FileType.EthicsCommittee)))
                .ForMember(dest => dest.PetName, opt => opt.MapFrom(src => src.PetName))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.Position))
                .ForMember(dest => dest.CentrumOther, opt => opt.MapFrom(src => src.CentrumOther))
                .ForMember(dest => dest.CentrumsId, opt => opt.MapFrom(src => src.Centrum!.ID))
                .ForMember(dest => dest.Superior, opt => opt.MapFrom(src => src.Superior))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.SuperiorEmailComfirm, opt => opt.MapFrom(src => src.SuperiorEmail))
                .ForMember(dest => dest.CentrumsList, opt => opt.Ignore())
                .ForMember(dest => dest.RequesterIsServicePrincipal, opt => opt.MapFrom(src => src.Requester.PrincipalType == Domain.Models.PAP.User.PrincipalType.ServicePrincipal))

                .AfterMap<TenantValueAction>()
                .AfterMap<LoadOtherCentrumAfterMapEditModel>()
            ;

            CreateMap<EditProjectViewModel, Project>()
                .ForMember(dest => dest.Tenant, exp => exp.Ignore())
                .ForMember(dest => dest.EthicsCommitteeLater, opt => opt.MapFrom(src => src.EthicsCommitteeLater))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.Position))
                .ForMember(dest => dest.CentrumOther, opt => opt.MapFrom(src => src.CentrumOther))
                .ForMember(dest => dest.CentrumId, opt => opt.MapFrom(src => src.CentrumsId == byte.MaxValue ? null : src.CentrumsId))
                .ForMember(dest => dest.Centrum, opt => opt.Ignore())

                .ForMember(dest => dest.ContributingInstitution, opt => opt.MapFrom(src => src.ContributingInstitution))
                .ForMember(dest => dest.SuperiorEmail, opt => opt.MapFrom(src => src.SuperiorEmail))
                .ForMember(dest => dest.RequesterIsPI, opt => opt.MapFrom(src => src.RequesterIsPI))
                .ForMember(dest => dest.ResearchPartner, opt => opt.MapFrom(src => src.ResearchPartner))
                .ForMember(dest => dest.ConsentDetails, opt => opt.MapFrom(src => src.ConsentDetails))
                .ForMember(dest => dest.LegalBasis, opt => opt.MapFrom(src => src.LegalBasis))
                .ForMember(dest => dest.Financiation, opt => opt.MapFrom(src => src.Financiation))
                .ForMember(dest => dest.Scope, opt => opt.MapFrom(src => src.Scope))
                .ForMember(dest => dest.ProjectKind, opt => opt.MapFrom(src => src.ProjectKind))

                .ForMember(dest => dest.Superior, opt => opt.MapFrom(src => src.Superior))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.PetName, opt => opt.MapFrom(src => src.PetName == null ? null : src.PetName.ToLower()))

                .ForMember(dest => dest.ID, opt => opt.Ignore())
                .ForMember(dest => dest.PublicID, opt => opt.Ignore())
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.InternalComment, opt => opt.Ignore())
                .ForMember(dest => dest.Coordinators, opt => opt.Ignore())
                .ForMember(dest => dest.OpenMaterialRequests, opt => opt.Ignore())
                .ForMember(dest => dest.OpenDataRequests, opt => opt.Ignore())
                .ForMember(dest => dest.LastVotes, opt => opt.Ignore())
                .ForMember(dest => dest.OpenVotes, opt => opt.Ignore())
                .ForMember(dest => dest.Messages, opt => opt.Ignore())
                .ForMember(dest => dest.EthicsFiles, opt => opt.Ignore())
                .ForMember(dest => dest.CommitteeMembers, opt => opt.Ignore())
                .ForMember(dest => dest.DataRequests, opt => opt.Ignore())
                .ForMember(dest => dest.MaterialRequests, opt => opt.Ignore())
                .ForMember(dest => dest.Votes, opt => opt.Ignore())
                .ForMember(dest => dest.LastReminder, opt => opt.Ignore())
                .ForMember(dest => dest.Files, opt => opt.Ignore())
                .ForMember(dest => dest.Timeline, opt => opt.Ignore())
                .ForMember(dest => dest.CommitteeComments, opt => opt.Ignore())
                .ForMember(dest => dest.Requester, opt => opt.Ignore())
                .ForMember(dest => dest.PrimaryCoordinator, opt => opt.Ignore())
                .ForMember(dest => dest.SecondaryCoordinator, opt => opt.Ignore())
                .ForMember(dest => dest.DescriptionFiles, opt => opt.Ignore())
                .ForMember(dest => dest.ProposalPdfFile, opt => opt.Ignore())
                .ForMember(dest => dest.FeasibilityQueryFile, opt => opt.Ignore())
                .ForMember(dest => dest.DataRequestDescriptionFile, opt => opt.Ignore())
                .ForMember(dest => dest.ImportedFiles, opt => opt.Ignore())
                .ForMember(dest => dest.VoteDeadline, opt => opt.Ignore())
                .ForMember(dest => dest.MaterialListRequests, opt => opt.Ignore())
                .ForMember(dest => dest.PersonLabels, opt => opt.Ignore())

                .AfterMap<LoadOtherCentrumAfterMapEdit>()
            ;

            CreateMap<Project, CreateProjectViewModel>()
                .ForMember(dest => dest.SuperiorEmailComfirm, opt => opt.Ignore())
                .ForMember(dest => dest.CentrumsId, opt => opt.Ignore())
                .ForMember(dest => dest.CentrumsList, opt => opt.Ignore())
                .ForMember(dest => dest.EthicsCommitteeFiles, opt => opt.Ignore())
                .ForMember(dest => dest.DescriptionFiles, opt => opt.Ignore())
                .ForMember(dest => dest.RequesterIsPI, opt => opt.Ignore())

                .AfterMap<LoadOtherCentrumAfterMapCreateModel>()
                ;

            CreateMap<CreateProjectViewModel, Project>()
                .ForMember(dest => dest.Tenant, opt => opt.MapFrom(src => src.Tenant))
                .ForMember(dest => dest.OpenDataRequests, opt => opt.Ignore())
                .ForMember(dest => dest.OpenVotes, opt => opt.Ignore())
                .ForMember(dest => dest.ID, opt => opt.Ignore())
                .ForMember(dest => dest.PublicID, opt => opt.Ignore())
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.InternalComment, opt => opt.Ignore())
                .ForMember(dest => dest.OpenMaterialRequests, opt => opt.Ignore())
                .ForMember(dest => dest.LastVotes, opt => opt.Ignore())
                .ForMember(dest => dest.Messages, opt => opt.Ignore())
                .ForMember(dest => dest.CommitteeMembers, opt => opt.Ignore())
                .ForMember(dest => dest.MaterialRequests, opt => opt.Ignore())
                .ForMember(dest => dest.Votes, opt => opt.Ignore())
                .ForMember(dest => dest.LastReminder, opt => opt.Ignore())
                .ForMember(dest => dest.Files, opt => opt.Ignore())
                .ForMember(dest => dest.Timeline, opt => opt.Ignore())
                .ForMember(dest => dest.CommitteeComments, opt => opt.Ignore())
                .ForMember(dest => dest.Requester, opt => opt.Ignore())
                .ForMember(dest => dest.PrimaryCoordinator, opt => opt.Ignore())
                .ForMember(dest => dest.SecondaryCoordinator, opt => opt.Ignore())
                .ForMember(dest => dest.DataRequests, opt => opt.Ignore())
                .ForMember(dest => dest.Coordinators, opt => opt.Ignore())
                .ForMember(dest => dest.DescriptionFiles, opt => opt.Ignore())
                .ForMember(dest => dest.ProposalPdfFile, opt => opt.Ignore())
                .ForMember(dest => dest.FeasibilityQueryFile, opt => opt.Ignore())
                .ForMember(dest => dest.DataRequestDescriptionFile, opt => opt.Ignore())
                .ForMember(dest => dest.ImportedFiles, opt => opt.Ignore())
                .ForMember(dest => dest.EthicsFiles, opt => opt.Ignore())
                .ForMember(dest => dest.CentrumId, opt => opt.MapFrom(src => src.CentrumsId == byte.MaxValue ? null : src.CentrumsId))
                .ForMember(dest => dest.Centrum, opt => opt.Ignore())
                .ForMember(dest => dest.VoteDeadline, opt => opt.Ignore())
                .ForMember(dest => dest.MaterialListRequests, opt => opt.Ignore())
                .ForMember(dest => dest.PersonLabels, opt => opt.Ignore())
                .ForMember(dest => dest.PetName, opt => opt.MapFrom(src => src.PetName == null ? null : src.PetName.ToLower()))

                .AfterMap<LoadOtherCentrumAfterMapCreate>()
            ;

            CreateMap<ProjectTimeline, ProjectTimelineViewModel>()
                ;

            CreateMap<PAPFile, FileViewModel>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FileName))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID.ToString()))
                .ForMember(dest => dest.LabelColor, opt => opt.Ignore())
                .ForMember(dest => dest.SizeBytes, opt => opt.Ignore())
                .ForMember(dest => dest.ReadOnly, opt => opt.Ignore())
                .ForMember(dest => dest.Hint, opt => opt.Ignore());

            CreateMap<Project, BaseProjectViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore());

            CreateMap<Project, DetailsProjectAttachmentViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore())
                .ForMember(dest => dest.Attachments, opt => opt.MapFrom(src => src.Files.Where(x => x.FileType == FileType.ProjectAttachment)))
                .ForMember(dest => dest.ImportedAttachments, opt => opt.MapFrom(src => src.Files
                        .Where(x => x.FileType == FileType.FeasibilityQuery || x.FileType == FileType.DataRequestDescription)
                        .OrderBy(x => x.FileType)))
                ;

            CreateMap<Project, InDepthProjectViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore())
                .ForMember(dest => dest.LastStatusChangeDate, opt => opt.MapFrom(src => src.LatestTimelineEntry != null ? src.LatestTimelineEntry.CreationDate : src.DateCreated))
                .ForMember(dest => dest.DescriptionFiles, opt => opt.MapFrom(
                        src => src.Files.Where(x => x.FileType == FileType.ProjectDescription))) // => IEnumerable<FileViewModel>
                .ForMember(dest => dest.EthicsCommitteeFiles, opt => opt.MapFrom(
                        src => src.Files.Where(x => x.FileType == FileType.EthicsCommittee))) // => IEnumerable<FileViewModel>
                .ForMember(dest => dest.ProposalPdfFiles, opt => opt.MapFrom(src => src.Files.Where(x => x.FileType == FileType.ProposalPdf)))
                .ForMember(dest => dest.FeasibilityQueryFiles, opt => opt.MapFrom(src => src.Files.Where(x => x.FileType == FileType.FeasibilityQuery)))
                .ForMember(dest => dest.DataRequestDescriptionFiles, opt => opt.MapFrom(src => src.Files.Where(x => x.FileType == FileType.DataRequestDescription)))
                .ForMember(dest => dest.Centrum, opt => opt.MapFrom(src => src.Centrum!.Name))
                .ForMember(dest => dest.IsAssigned, opt => opt.MapFrom(src => src.Assigned))
                .ForMember(dest => dest.IsAccessable, opt => opt.Ignore())
                ;

            CreateMap<Project, IndexProjectViewModel>() // includeBase IndepthProject if access attributes need to be filled
                .IncludeBase<Project, InDepthProjectViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore())

                .ForMember(dest => dest.DescriptionFiles, opt => opt.Ignore())
                .ForMember(dest => dest.EthicsCommitteeFiles, opt => opt.Ignore())
                .ForMember(dest => dest.ProposalPdfFiles, opt => opt.Ignore())
                .ForMember(dest => dest.FeasibilityQueryFiles, opt => opt.Ignore())
                .ForMember(dest => dest.DataRequestDescriptionFiles, opt => opt.Ignore())
                .ForMember(dest => dest.RequesterPersonFullName, opt => opt.MapFrom(src => src.Requester.FullName))
                .ForMember(dest => dest.MessagesCount, opt => opt.MapFrom(src => src.Messages.Count()))
                .ForMember(dest => dest.IsAccessable, opt => opt.MapFrom((src, dst, _, context)
                    => !src.Assigned
                     || src.Coordinators.Append(src.Requester)
                                        .Any(u => u != null && u.Email.Equals(context.Items[CURRENTUSEREMAIL])))) // always let requester view their projects

                .ForMember(dest => dest.Isdeletable, opt => opt.MapFrom((src, dst, _, context) =>
                src.Status.Equals(ProjectStatus.Draft)
                && src.Timeline.Count < 2
                && src.Requester.Email.Equals(context.Items[CURRENTUSEREMAIL])
                ))
                ;

            CreateMap<Project, AssignCoordinatorsProjectViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore())
                .ForMember(dest => dest.SelectedPrimaryCoordinatorID, opt => opt.Ignore())
                .ForMember(dest => dest.SelectedSecondaryCoordinatorID, opt => opt.Ignore())
                .ForMember(dest => dest.Coordinator, opt => opt.Ignore())
            ;

            CreateMap<Project, DetailsProjectRequesterViewModel>()
                .ForMember(dest => dest.PersonFullName, opt => opt.MapFrom(src => src.Requester.FullName))
                .ForMember(dest => dest.PersonEmail, opt => opt.MapFrom(src => src.Requester.Email))
                .ForMember(dest => dest.PersonTelephoneNumber, opt => opt.MapFrom(src => src.Requester.TelephoneNumber))
                .ForMember(dest => dest.Superior, opt => opt.MapFrom(src => src.Superior))
                .ForMember(dest => dest.SuperiorEmail, opt => opt.MapFrom(src => src.SuperiorEmail))
                .ForMember(dest => dest.RequesterIsPI, opt => opt.MapFrom(src => src.RequesterIsPI))
                .ForMember(dest => dest.PositionName, opt => opt.MapFrom(src => src.Position))
                .ForMember(dest => dest.Centrum, opt => opt.MapFrom(src => src.Centrum!.Name))
                .ForMember(dest => dest.IsServicePrincipal, opt => opt.MapFrom(src => src.Requester.PrincipalType == Domain.Models.PAP.User.PrincipalType.ServicePrincipal))
                ;

            CreateMap<Project, DetailsProjectViewModel>()
                .IncludeBase<Project, InDepthProjectViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore())

                .ForMember(dest => dest.Centrum, opt => opt.MapFrom(src => src.Centrum!.Name))
                .ForMember(dest => dest.Superior, opt => opt.MapFrom(src => src.Superior))
                .ForMember(dest => dest.Position, opt => opt.MapFrom(src => src.Position))
                .ForMember(dest => dest.LegalBasis, opt => opt.MapFrom(s => s.LegalBasis))
                .ForMember(dest => dest.Data, opt => opt.MapFrom(src => src.DataRequests))
                .ForMember(dest => dest.ProjectAttachments, opt => opt.MapFrom(src => src.Files.Where(x => x.FileType == FileType.ProjectAttachment)))

                .ForMember(dest => dest.VotesCluster, opt => opt.MapFrom((src, dest, _, ctx) => src.ToVotesCluster(ctx.Mapper)))

                .ForMember((dest) => dest.Requester, opt => opt.MapFrom(
                        (src, dst, _, context) => context.Mapper.Map<DetailsProjectRequesterViewModel>(src)))
                .ForMember((dest) => dest.Materials, opt => opt.MapFrom(
                        (src, dst, _, context) => context.Mapper.Map<IEnumerable<IndexMaterialRequestViewModel>>(src.MaterialRequests)))
                .ForMember((dest) => dest.SampleLists, opt => opt.MapFrom(
                        (src, dst, _, context) => context.Mapper.Map<IEnumerable<IndexMaterialListRequestViewModel>>(src.MaterialListRequests)))

                .ForMember(dest => dest.Timeline, opt => opt.MapFrom(src => src.Timeline.OrderBy(t => t.CreationDate)))
                ;
        }
    }

    public class TenantValueAction(TenantManager tenantManager) : IMappingAction<Project, EditProjectViewModel>
    {
        private readonly TenantManager _tenantManager = tenantManager;

        public void Process(Project source, EditProjectViewModel destination, ResolutionContext context)
        {
            var ten = _tenantManager.GetByIdAsync(source.Tenant).Result;
            destination.Tenant = ten != null ? ten.Name : string.Empty;
        }
    }
}
