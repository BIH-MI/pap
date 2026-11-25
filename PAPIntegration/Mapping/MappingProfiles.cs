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
using PAPIntegration.Dtos;

namespace PAPIntegration.Mapping
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles() 
        {
            CreateMap<ProposalDetailsDto, Project>()
                .ForMember(d => d.ID, opt => opt.Ignore())
                .ForMember(d => d.PublicID, opt => opt.MapFrom(s => $"{s.ProjectAbbreviation}"))
                .ForMember(d => d.Position, opt => opt.MapFrom(s => "UAC-Geschäftsstelle"))
                .ForMember(d => d.Description, opt => opt.MapFrom(s => s.UserProject.ProjectDetails.SimpleProjectDescription + "\n\nSiehe Anlage Projektantrag"))
                .ForMember(d => d.Name, opt => opt.MapFrom(s => $"{s.UserProject.GeneralProjectInformation.ProjectTitle}"))
                .ForMember(d => d.Financiation, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Financiation =
                    [
                        new ProjectFinanciation { MetaDate = Financiation.Other }
                    ];
                })
                .ForMember(d => d.FinanciationOther, opt => opt.MapFrom(s => s.UserProject.GeneralProjectInformation.ProjectFunding))
                .ForMember(d => d.ProjectKind, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.ProjectKind =
                    [
                        new PProjectKind {  MetaDate = ProjectKind.Other }
                    ];
                })
                .ForMember(d => d.ProjectKindOther, opt => opt.MapFrom(s => "FDPG Nutzungsprojekt"))
                .ForMember(d => d.CentrumOther, opt => opt.MapFrom(s => s.Applicant.Institute.Name))
                .ForMember(d => d.Status, opt => opt.MapFrom(s => ProjectStatus.Draft))
                .ForMember(d => d.DateCreated, opt => opt.MapFrom(s => s.CreatedAt.DateTime))
                .ForMember(d => d.EthicsCommitteeLater, opt => opt.MapFrom(s => !s.UserProject.EthicVote.IsDone ?? false 
                                                                            || !s.UserProject.EthicVote.IsExisting))
                .ForMember(d => d.StudyCode, opt => opt.Ignore())
                .ForMember(d => d.CentrumId, opt => opt.Ignore())
                .ForMember(d => d.Centrum, opt => opt.Ignore())
                .ForMember(d => d.LegalBasisOther, opt => opt.Ignore())
                .ForMember(d => d.ScopeOther, opt => opt.Ignore())
                .ForMember(d => d.ContributingInstitution, opt => opt.Ignore())
                .ForMember(d => d.Superior, opt => opt.Ignore())
                .ForMember(d => d.SuperiorEmail, opt => opt.Ignore())
                .ForMember(d => d.RequesterIsPI, opt => opt.Ignore())
                .ForMember(d => d.ResearchPartner, opt => opt.Ignore())
                .ForMember(d => d.ConsentDetails, opt => opt.Ignore())
                .ForMember(d => d.Tenant, opt => opt.Ignore())
                .ForMember(d => d.InternalComment, opt => opt.Ignore())
                .ForMember(d => d.VoteDeadline, opt => opt.Ignore())
                .ForMember(d => d.Coordinators, opt => opt.Ignore())
                .ForMember(d => d.OpenMaterialRequests, opt => opt.Ignore())
                .ForMember(d => d.OpenDataRequests, opt => opt.Ignore())
                .ForMember(d => d.LastVotes, opt => opt.Ignore())
                .ForMember(d => d.OpenVotes, opt => opt.Ignore())
                .ForMember(d => d.Messages, opt => opt.Ignore())
                .ForMember(d => d.DescriptionFiles, opt => opt.Ignore())
                .ForMember(d => d.EthicsFiles, opt => opt.Ignore())
                .ForMember(d => d.CommitteeMembers, opt => opt.Ignore())
                .ForMember(d => d.DataRequests, opt => opt.Ignore())
                .ForMember(d => d.MaterialRequests, opt => opt.Ignore())
                .ForMember(d => d.MaterialListRequests, opt => opt.Ignore())
                .ForMember(d => d.Votes, opt => opt.Ignore())
                .ForMember(d => d.PersonLabels, opt => opt.Ignore())
                .ForMember(d => d.LastReminder, opt => opt.Ignore())
                .ForMember(d => d.Files, opt => opt.Ignore())
                .ForMember(d => d.Timeline, opt => opt.Ignore())
                .ForMember(d => d.CommitteeComments, opt => opt.Ignore())
                .ForMember(d => d.LegalBasis, opt => opt.Ignore())
                .ForMember(d => d.Scope, opt => opt.Ignore())
                .ForMember(d => d.Requester, opt => opt.Ignore())
                .ForMember(d => d.PrimaryCoordinator, opt => opt.Ignore())
                .ForMember(d => d.SecondaryCoordinator, opt => opt.Ignore())
                ;
            // Tenant
            // DescriptionFiles
            // EthicsFiles

            CreateMap<ProposalDetailsDto, DataRequest>()
                .ForMember(d => d.DataProtection, opt => opt.MapFrom(s => DataProtection.InVote))
                .ForMember(d => d.CTONo, opt => opt.MapFrom(s => "noch in Abstimmung"))
                .ForMember(d => d.Status, opt => opt.MapFrom(s => RequestStatus.Requested))
                .ForMember(d => d.DataDescription, opt => opt.MapFrom(s => 
                    $"{s.RequestedData.DataInfo}\n{s.RequestedData.PatientInfo}\nAnzahl:{s.RequestedData.DesiredDataAmount}"))
                .ForMember(d => d.DateCreated, opt => opt.MapFrom(s => s.CreatedAt.DateTime))

                .ForMember(d => d.Pseudonymization, opt => opt.Ignore())
                .ForMember(d => d.HpcRequired, opt => opt.Ignore())
                .ForMember(d => d.DataCategory, opt => opt.Ignore())
                .ForMember(d => d.Comment, opt => opt.Ignore())
                .ForMember(d => d.Project, opt => opt.Ignore())
                .ForMember(d => d.ID, opt => opt.Ignore())

                ;
        }
    }
}
