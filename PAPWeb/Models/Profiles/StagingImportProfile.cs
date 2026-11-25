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
using PAP.Web.Shared.Html;
using PAPIntegration.Contracts;

namespace PAP.Web.Models.Profiles
{
    public sealed class StagingImportProfile : Profile
    {
        // the sanitizer is stateless and thread-safe; profiles are not created through dependency injection
        private static readonly ImportedHtmlSanitizer HtmlSanitizer = new();

        /// <summary>
        /// Interface texts may contain HTML (FDPG). It is stored only after sanitizing with the allowlist; plain text
        /// stays unchanged.
        /// </summary>
        private static string? SanitizeHtml(string? text)
            => HtmlSanitizer.ContainsHtml(text) ? HtmlSanitizer.Sanitize(text) : text;

        /// <summary>Removes HTML tags from interface texts that are shown as single values.</summary>
        private static string? StripHtml(string? text)
            => HtmlSanitizer.ContainsHtml(text) ? HtmlSanitizer.ToPlainText(text) : text;

        public StagingImportProfile()
        {
            CreateMap<ProjectImportPayload, Project>()
                .ForMember(d => d.ID, o => o.Ignore())
                .ForMember(d => d.PetName, o => o.MapFrom(s => s.Petname))
                .ForMember(d => d.PublicID, o => o.Ignore())
                .ForMember(d => d.Position, o => o.Ignore())
                .ForMember(d => d.Description, o => o.MapFrom(s => SanitizeHtml(s.Description)))
                .ForMember(d => d.Name, o => o.MapFrom(s => s.Name))
                .ForMember(d => d.FinanciationOther, o => o.MapFrom(s => StripHtml(s.FinanciationOther)))
                .ForMember(d => d.ProjectKindOther, o => o.MapFrom(s => s.ProjectKindOther))
                .ForMember(d => d.CentrumOther, o => o.MapFrom(s => s.CentrumOther))
                .ForMember(d => d.Status, o => o.MapFrom(_ => ProjectStatus.Draft))
                .ForMember(d => d.DateCreated, o => o.MapFrom(s => s.DateCreatedUtc ?? DateTime.UtcNow))
                .ForMember(d => d.EthicsCommitteeLater, o => o.MapFrom(s => s.EthicsCommitteeLater))
                .ForMember(d => d.Financiation, o => o.Ignore())
                .ForMember(d => d.ProjectKind, o => o.Ignore())
                .ForMember(d => d.Requester, o => o.Ignore())
                .ForMember(d => d.Tenant, o => o.Ignore())
                .ForMember(d => d.Files, o => o.Ignore())
                .ForMember(d => d.DataRequests, o => o.Ignore())
                .ForMember(d => d.Timeline, o => o.Ignore())

                .ForMember(d => d.StudyCode, opt => opt.Ignore())
                .ForMember(d => d.CentrumId, opt => opt.Ignore())
                .ForMember(d => d.Centrum, opt => opt.Ignore())
                .ForMember(d => d.LegalBasisOther, opt => opt.Ignore())
                .ForMember(d => d.ScopeOther, opt => opt.Ignore())
                .ForMember(d => d.ContributingInstitution, opt => opt.Ignore())
                .ForMember(d => d.Superior, opt => opt.Ignore())
                .ForMember(d => d.SuperiorEmail, opt => opt.Ignore())
                .ForMember(d => d.RequesterIsPI, opt => opt.MapFrom(d => true))
                .ForMember(d => d.ResearchPartner, opt => opt.Ignore())
                .ForMember(d => d.ConsentDetails, opt => opt.Ignore())
                .ForMember(d => d.InternalComment, opt => opt.Ignore())
                .ForMember(d => d.VoteDeadline, opt => opt.Ignore())
                .ForMember(d => d.Coordinators, opt => opt.Ignore())
                .ForMember(d => d.OpenMaterialRequests, opt => opt.Ignore())
                .ForMember(d => d.OpenDataRequests, opt => opt.Ignore())
                .ForMember(d => d.LastVotes, opt => opt.Ignore())
                .ForMember(d => d.OpenVotes, opt => opt.Ignore())
                .ForMember(d => d.Messages, opt => opt.Ignore())
                .ForMember(d => d.DescriptionFiles, opt => opt.Ignore())
                .ForMember(d => d.ProposalPdfFile, opt => opt.Ignore())
                .ForMember(d => d.FeasibilityQueryFile, opt => opt.Ignore())
                .ForMember(d => d.DataRequestDescriptionFile, opt => opt.Ignore())
                .ForMember(d => d.ImportedFiles, opt => opt.Ignore())
                .ForMember(d => d.EthicsFiles, opt => opt.Ignore())
                .ForMember(d => d.CommitteeMembers, opt => opt.Ignore())
                .ForMember(d => d.MaterialRequests, opt => opt.Ignore())
                .ForMember(d => d.MaterialListRequests, opt => opt.Ignore())
                .ForMember(d => d.Votes, opt => opt.Ignore())
                .ForMember(d => d.PersonLabels, opt => opt.Ignore())
                .ForMember(d => d.LastReminder, opt => opt.Ignore())
                .ForMember(d => d.CommitteeComments, opt => opt.Ignore())
                .ForMember(d => d.LegalBasis, opt => opt.Ignore())
                .ForMember(d => d.Scope, opt => opt.Ignore())
                .ForMember(d => d.PrimaryCoordinator, opt => opt.Ignore())
                .ForMember(d => d.SecondaryCoordinator, opt => opt.Ignore())

                .AfterMap((src, dest) =>
                {
                    dest.Financiation.Clear();
                    foreach (var item in src.Financiation)
                    {
                        if (Enum.TryParse<Financiation>(item, true, out var parsed))
                        {
                            dest.Financiation.Add(new ProjectFinanciation { MetaDate = parsed });
                        }
                    }

                    dest.ProjectKind.Clear();
                    foreach (var item in src.ProjectKind)
                    {
                        if (Enum.TryParse<ProjectKind>(item, true, out var parsed))
                        {
                            dest.ProjectKind.Add(new PProjectKind { MetaDate = parsed });
                        }
                    }
                })
                ;

            CreateMap<DataRequestImportPayload, DataRequest>()
                .ForMember(d => d.ID, o => o.Ignore())
                .ForMember(d => d.DataProtection, o => o.MapFrom(_ => DataProtection.InVote))
                .ForMember(d => d.CTONo, o => o.MapFrom(s => s.CtoNo))
                .ForMember(d => d.Status, o => o.MapFrom(_ => RequestStatus.Requested))
                .ForMember(d => d.DataDescription, o => o.MapFrom(s => SanitizeHtml(s.DataDescription)))
                .ForMember(d => d.DateCreated, o => o.MapFrom(s => s.DateCreatedUtc ?? DateTime.UtcNow))
                .ForMember(d => d.Project, o => o.Ignore())

                .ForMember(d => d.Pseudonymization, opt => opt.Ignore())
                .ForMember(d => d.HpcRequired, opt => opt.Ignore())
                .ForMember(d => d.DataCategory, opt => opt.Ignore())
                .ForMember(d => d.Comment, opt => opt.Ignore())
                ;
        }
    }
}
