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
using PAP.Domain.Models.PAP.User;
using PAP.Web.Extensions;
using PAP.Web.Models.GitLab;
using PAP.Web.Models.RedCap;
using PAP.Web.Models.ViewModels.Material;
using PAP.Web.Shared.Projects;

namespace PAP.Web.Models.Profiles
{
    public class MaterialProfile : Profile
    {
        public MaterialProfile()
        {
            CreateMap<Disease, KeyValuePair<string, int>>()
                .ConstructUsing(x => new KeyValuePair<string, int>(x.Name + "-" + x.Description, x.ID));
            CreateMap<Material, KeyValuePair<string, int>>()
                .ConstructUsing(x => new KeyValuePair<string, int>(x.Description, x.ID));
            CreateMap<Quantity, KeyValuePair<string, int>>()
                .ConstructUsing(x => new KeyValuePair<string, int>(x.Name, x.Id));

            CreateMap<MaterialRequest, MaterialRequestViewModel>()
                .ForMember(dest => dest.RequestId, opt => opt.MapFrom(s => s.ID))
                .ForMember(dest => dest.AliquotUnitName, opt => opt.MapFrom(s => s.Quantity != null ? s.Quantity.Name : string.Empty))

                .ForMember(dest => dest.Status, opt => opt.MapFrom(s => s.Status.GetDisplayName())) // oder auch CreateMap<RequestStatus, string>()...
                ;

            CreateMap<MaterialListRequest, MaterialListRequestViewModel>()
                .ForMember(dest => dest.RequestId, opt => opt.MapFrom(s => s.ID))
                .ForMember(dest => dest.Comment, opt => opt.MapFrom(s => s.Comment))
                .ForMember(dest => dest.DateCreated, opt => opt.MapFrom(s => s.DateCreated))
                .ForMember(dest => dest.SampleFileName, opt => opt.MapFrom(s => s.File.FileName))
                .ForMember(dest => dest.FileId, opt => opt.MapFrom(s => s.FileId))
                .ForMember(dest => dest.SampleFile, opt => opt.Ignore())

                .ForMember(dest => dest.Status, opt => opt.MapFrom(s => s.Status.GetDisplayName())) // oder auch CreateMap<RequestStatus, string>()...
                ;

            CreateMap<MaterialRequest, CreateMateriaListViewModel>()

                .ForMember(dest => dest.Added, opt => opt.Ignore())
                .ForMember(dest => dest.SelectedDiseaseID, opt => opt.MapFrom(s => s.Disease != null ? s.Disease.ID : (int?)null))
                .ForMember(dest => dest.SelectedMaterialID, opt => opt.MapFrom(s => s.Material.ID))

                .ForMember(dest => dest.SelectedAliquotUnitID, opt => opt.MapFrom(s => s.Quantity != null ? s.Quantity.Id : (int?)null))
                .ForMember(dest => dest.AliquotUnitName, opt => opt.MapFrom(s => s.Quantity != null ? s.Quantity.Name : string.Empty))

                .ForMember(dest => dest.RequestId, opt => opt.MapFrom(s => s.ID))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(s => s.Status.GetDisplayName()))
                .ForMember(dest => dest.MaterialOther, opt => opt.MapFrom(s => s.MaterialOther))
                .ReverseMap()
                .ForMember(dest => dest.Disease, opt => opt.Ignore())
                .ForPath(s => s.Status, opt => opt.MapFrom(s => Enum.GetValues<RequestStatus>().FirstOrDefault(e => e.GetDisplayName().Equals(s.Status))))
                .ForAllMembers(opts =>
                {
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                })
            ;

            CreateMap<Category, DataCategory>().ConvertUsing<EnumDataRequestMetaConverter<Category, DataCategory>>();
            CreateMap<DataCategory, Category>().ConvertUsing<DataRequestMetaEnumConverter<DataCategory, Category>>();

            CreateMap<DataRequest, ProjectRecord>()
                .ConvertUsing<DataRequestToProjectRecordConverter>();

            CreateMap<DataRequest, DataRequestViewModel>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(s => s.Status.GetDisplayName()))
                .ForMember(dest => dest.ProjectId, opt => opt.MapFrom(p => p.Project.ID))
                .ForMember(dest => dest.RequestId, opt => opt.MapFrom(s => s.ID))
                ;

            CreateMap<DataRequestViewModel, DataRequest>()

                .ForPath(dest => dest.Project.ID, opt => opt.MapFrom(p => p.ProjectId))
                .ForMember(dest => dest.ID, opt => opt.MapFrom(s => s.RequestId))

                ;

            CreateMap<DataRequest, IndexDataRequestViewModel>()
                .IncludeBase<DataRequest, DataRequestViewModel>()

                .ForMember(dest => dest.RequestId, opt => opt.MapFrom(source => source.ID))
                ;

            CreateMap<DataRequest, ProjectTemplate>()
                .ForMember(dest => dest.RecordId, opt => opt.MapFrom<IntHashResolver>())
                .ForMember(dest => dest.Title, opt => opt.MapFrom(source => source.Project.Name))
                .ForMember(dest => dest.Akronym, opt => opt.MapFrom(source => source.Project.PetName))
                .ForMember(dest => dest.ShortDesc, opt => opt.MapFrom(source => source.Project.Description))
                .ForMember(dest => dest.BeginDate, opt => opt.Ignore())
                .ForMember(dest => dest.EndDate, opt => opt.Ignore())
                .ForMember(dest => dest.HdpInvolvement, opt => opt.MapFrom(source => string.Join(", ", source.Project.ProjectKind.Select(p => p.MetaDate.GetDisplayName()))))
                .ForMember(dest => dest.PseudoType, opt => opt.MapFrom(source => source.Pseudonymization))

                .ForMember(dest => dest.HpcNeeded, opt => opt.MapFrom(source => source.HpcRequired))

                .ForMember(dest => dest.Contact1, opt => opt.MapFrom(source => new ContactInfo()
                {
                    Name = source.Project.Superior ?? "",
                    Email = source.Project.SuperiorEmail ?? "",
                    AD = ""
                }))
                .ForMember(dest => dest.Contact2, opt => opt.MapFrom(source => new ContactInfo()
                {
                    Name = source.Project.Requester.FullName,
                    Email = source.Project.Requester.Email,
                    AD = ""
                }))

                .ForMember(dest => dest.LegalBasis, opt => opt.MapFrom(source => string.Join(", ", source.Project.LegalBasis.Select(l => l.MetaDate.GetDisplayName()))))
                .ForMember(dest => dest.EthicsClearance, opt => opt.MapFrom(source => source.Project.EthicsCommitteeLater))
                .ForMember(dest => dest.PrivacyClearance, opt => opt.MapFrom(source => source.DataProtection.HasValue ? source.DataProtection.Value.GetDisplayName() : ""))
                .ForMember(dest => dest.PrivacyClearanceCtoCode, opt => opt.MapFrom(source => source.CTONo))
                .ForMember(dest => dest.Tbc, opt => opt.MapFrom(source => source.DataDescription))

                .ForMember(dest => dest.DataCategories, opt => opt.MapFrom(source => string.Join(", ", source.DataCategory.Select(d => d.MetaDate.GetDisplayName()))))

                .ForMember(dest => dest.RcUrl, opt => opt.Ignore())

                .ForMember(dest => dest.Contact3, opt => opt.Ignore())
                .ForMember(dest => dest.Contact4, opt => opt.Ignore())
                .ForMember(dest => dest.Contact5, opt => opt.Ignore())
                .ForMember(dest => dest.WikiUrl, opt => opt.Ignore())
                ;

            CreateMap<MaterialRequest, IndexMaterialRequestViewModel>()
                .IncludeBase<MaterialRequest, MaterialRequestViewModel>();

            CreateMap<MaterialListRequest, IndexMaterialListRequestViewModel>()
                .IncludeBase<MaterialListRequest, MaterialListRequestViewModel>();

            CreateMap<CreateMaterialViewModel, CreateMateriaListViewModel>()
                .ForMember(dest => dest.RequestId, opt => opt.MapFrom(source => source.ID))
                .ForMember(dest => dest.Added, opt => opt.Ignore())
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.DiseaseName, opt => opt.Ignore())
                .ForMember(dest => dest.DiseaseDescription, opt => opt.Ignore())
                .ForMember(dest => dest.MaterialName, opt => opt.Ignore())
                .ForMember(dest => dest.MaterialDescription, opt => opt.Ignore())

                .ForMember(dest => dest.SelectedDiseaseID, opt => opt.Ignore())
                .ForMember(dest => dest.SelectedMaterialID, opt => opt.Ignore())
                .ForMember(dest => dest.SelectedAliquotUnitID, opt => opt.Ignore())
                .ForMember(dest => dest.NumCases, opt => opt.Ignore())
                .ForMember(dest => dest.NumSamples, opt => opt.Ignore())
                .ForMember(dest => dest.AliquotAmount, opt => opt.Ignore())
                .ForMember(dest => dest.AliquotUnitName, opt => opt.Ignore())
                .ForMember(dest => dest.Comment, opt => opt.Ignore())
                .ForMember(dest => dest.MaterialOther, opt => opt.Ignore())
                ;

            CreateMap<CreateMaterialFormViewModel, CreateMateriaListViewModel>()
                .ForMember(dest => dest.Added, opt => opt.Ignore())
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => RequestStatus.Created.GetDisplayName()))
                .ForMember(dest => dest.DiseaseName, opt => opt.Ignore())
                .ForMember(dest => dest.DiseaseDescription, opt => opt.Ignore())
                .ForMember(dest => dest.MaterialName, opt => opt.Ignore())
                .ForMember(dest => dest.MaterialDescription, opt => opt.Ignore())
                .ForMember(dest => dest.RequestId, opt => opt.Ignore())
                .ForMember(dest => dest.AliquotUnitName, opt => opt.Ignore())
                .ForMember(dest => dest.MaterialOther, opt => opt.MapFrom(src => src.SelectedMaterialID == int.MaxValue ? src.MaterialOther : null))
                ;
        }
    }

    public class DataRequestToProjectRecordConverter(IntHashResolver hashResolver) : ITypeConverter<DataRequest, ProjectRecord>
    {
        private readonly IntHashResolver _hashResolver = hashResolver;

        public ProjectRecord Convert(DataRequest src, ProjectRecord dest, ResolutionContext context)
        {
            var external = src.Project.Requester.PrincipalType == PrincipalType.ServicePrincipal;
            var desc = string.IsNullOrWhiteSpace(src.Project.Description)
                || (external && src.Project.Description.Trim() == "Siehe Anlage Projektantrag")
                ? string.Empty : src.Project.Description;
            var primaryCoordinator = src.Project.PrimaryCoordinator;
            var secondaryCoordinator = src.Project.SecondaryCoordinator;
            var hasExternalPi = !string.IsNullOrWhiteSpace(src.Project.Superior)
                && !string.IsNullOrWhiteSpace(src.Project.SuperiorEmail);

            return new ProjectRecord
            {
                record_id = _hashResolver.Resolve(src, dest, "record_id", context),

                title = src.Project.Name[..Math.Min(src.Project.Name.Length, 255)],
                akronym = src.Project.PetName!,
                short_desc = desc.Length > 255 ? "Siehe Beschreibung!"
                    : desc.Length > 0 ? desc
                    : src.Project.DescriptionFiles.Any() || src.Project.ProposalPdfFile is not null ? "Siehe beigefügte Projektbeschreibung." : string.Empty,
                desc = desc.Length <= 255 ? "" : desc,

                contact_pi_email = external ? (hasExternalPi ? src.Project.SuperiorEmail! : primaryCoordinator?.Email ?? "")
                    : src.Project.RequesterIsPI ? src.Project.Requester.Email : src.Project.SuperiorEmail ?? "",
                contact_pi = external ? (hasExternalPi ? src.Project.Superior! : primaryCoordinator?.FullName ?? "")
                    : src.Project.RequesterIsPI ? src.Project.Requester.FullName : src.Project.Superior ?? "",
                org_other = OrgOther(src.Project),
                contact_email = external ? primaryCoordinator?.Email ?? "" : src.Project.Requester.Email,
                contact = external ? primaryCoordinator?.FullName ?? "" : src.Project.Requester.FullName,
                contact2_email = external ? secondaryCoordinator?.Email ?? "" : "",
                contact2 = external ? secondaryCoordinator?.FullName ?? "" : "",

                // Datenschutz & Ethik
                legal_basis_other = string.IsNullOrEmpty(src.Project.LegalBasisOther)
                    ? string.Join(", ", src.Project.LegalBasis.Select(l => l.MetaDate.GetDisplayName()))
                    : src.Project.LegalBasisOther,

                ethics_clearance = src.Project.EthicsCommitteeLater || src.Project.EthicsFiles.Any() ? "yes" : "no",

                privacy_clearance = src.DataProtection switch
                {
                    DataProtection.NotApplicable => "no",
                    DataProtection.InVote => "unconfirmed",
                    DataProtection.PositiveVote => "yes",
                    _ => "unknown"
                },
                privacy_clearance_cto_code = src.CTONo ?? "",
                privacy_clearance_no_need = System.Convert.ToInt32(src.DataProtection) == 0
                    ? "Nicht benötigt"
                    : "",

                pseudo_type = src.Pseudonymization switch
                {
                    Pseudonymization.PseudonymsDefined => "1",
                    Pseudonymization.PSeudonymsCreate => "2",
                    _ => "0"
                },
                pseudo_no_need = src.Pseudonymization switch
                {
                    Pseudonymization.AnonymousData => "AnonymousData",
                    Pseudonymization.SyntheticData => "SyntheticData",
                    Pseudonymization.PSeudonymsCreate => string.Empty,
                    Pseudonymization.PseudonymsDefined => string.Empty,
                    _ => "no pseudonyms"
                },

                // Finanzierung, Scope, Typ
                financing_other = string.IsNullOrEmpty(src.Project.FinanciationOther)
                    ? string.Join(", ", src.Project.Financiation.Select(l => l.MetaDate.GetDisplayName()))
                    : src.Project.FinanciationOther,

                scope_other = string.IsNullOrEmpty(src.Project.ScopeOther)
                    ? string.Join(", ", src.Project.Scope.Select(l => l.MetaDate.GetDisplayName()))
                    : src.Project.ScopeOther,

                type_other = string.IsNullOrEmpty(src.Project.ProjectKindOther)
                    ? string.Join(", ", src.Project.ProjectKind.Select(l => l.MetaDate.GetDisplayName()))
                    : src.Project.ProjectKindOther,

                // Datenkategorien & HPC
                data_categories_other = string.Join(", ", src.DataCategory.Select(l => l.MetaDate.GetDisplayName()))
                + "\nDatenbeschreibung:\n" + src.DataDescription,
                hpc_needed = src.HpcRequired ? "1" : "0"
            };
        }

        public const string NoOrganisation = "Keine Einrichtung angegeben";

        /// <summary>
        /// Text for "other organisation" (org is always "other"): the centre, else the free text, else
        /// <see cref="NoOrganisation"/>, because REDCap requires a value.
        /// </summary>
        public static string OrgOther(Project project)
        {
            var name = project.Centrum?.Name ?? project.CentrumOther;
            return string.IsNullOrWhiteSpace(name) ? NoOrganisation : name;
        }
    }

    public class IntHashResolver(IntHasher hasher) : IValueResolver<DataRequest, ProjectTemplate, string>,
        IValueResolver<DataRequest, ProjectRecord, string>
    {
        private readonly IntHasher _hasher = hasher;

        public string Resolve(DataRequest source, ProjectTemplate destination, string destMember, ResolutionContext context)
            => _hasher.HashInt(source.Project.ID);

        public string Resolve(DataRequest source, ProjectRecord destination, string destMember, ResolutionContext context)
        => _hasher.HashInt(source.Project.ID);
    }
}
