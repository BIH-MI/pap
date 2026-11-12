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

using Microsoft.AspNetCore.Mvc;
using PAP.Domain.Models.PAP.Request;
using PAP.Resources;
using PAP.Web.Validators;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.Project
{
    public class EditProjectViewModel
    {
        [Display(Name = "ProjectName", ResourceType = typeof(Resource))]
        [Required(AllowEmptyStrings = false)]
        public string Name { get; set; } = string.Empty;

        public int Id { get; set; }

        [Display(Name = "PetName", ResourceType = typeof(Resource))]
        [Remote(action: "IsPetnameAvailable", controller: "Project", AdditionalFields = nameof(Id))]
        [StringLength(20)]
        public string? PetName { get; set; } = default!;

        [Display(Name = "Superior", ResourceType = typeof(Resource))]
        [RequiredIfValue(nameof(RequesterIsPI), false, ErrorMessageResourceName = "FieldRequiredIfOtherFieldValue", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        public string? Superior { get; set; }

        [Display(Name = "StudyCode", ResourceType = typeof(Resource))]
        [StringLength(10, ErrorMessageResourceName = "MaxLengthAttribute", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        public string StudyCode { get; set; } = string.Empty;

        [Display(Name = "SuperiorEmail", ResourceType = typeof(Resource))]
        [RequiredIfValue(nameof(RequesterIsPI), false, ErrorMessageResourceName = "FieldRequiredIfOtherFieldValue", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        [EmailAddress]
        public string? SuperiorEmail { get; set; }

        [Display(Name = "EmailPIConfirm", ResourceType = typeof(Resource))]
        [Compare(nameof(SuperiorEmail))]
        public string? SuperiorEmailComfirm { get; set; }

        [Display(Name = "RequesterIsPI", ResourceType = typeof(Resource))]
        public bool RequesterIsPI { get; set; }

        [Display(Name = "ConsentDetails", ResourceType = typeof(Resource))]
        [RequiredIfValue(nameof(LegalBasis), (int)Domain.Models.PAP.Request.LegalBasis.ResearchBroadConsent, ErrorMessageResourceName = "FieldRequiredIfOtherFieldValue", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        [RequiredIfValue(nameof(LegalBasis), (int)Domain.Models.PAP.Request.LegalBasis.ResearchSpecificConsent, ErrorMessageResourceName = "FieldRequiredIfOtherFieldValue", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        public string? ConsentDetails { get; set; }

        [Display(Name = "ResearchPartner", ResourceType = typeof(Resource))]
        public string? ResearchPartner { get; set; }

        [Display(Name = "Centrum", ResourceType = typeof(Resource))]
        [Required]
        public int? CentrumsId { get; set; }
        public List<Centrum> CentrumsList { get; set; } = [];

        [Display(Name = "CentrumOther", ResourceType = typeof(Resource))]
        [RequiredIfValue(nameof(CentrumsId), byte.MaxValue, ErrorMessageResourceName = "FieldRequiredIfOtherFieldValue", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        public string? CentrumOther { get; set; }

        [Display(Name = "Position", ResourceType = typeof(Resource))]
        public string? Position { get; set; }

        [Display(Name = "ContributingInstitution", ResourceType = typeof(Resource))]
        public bool ContributingInstitution { get; set; }

        [Display(Name = "LegalBasis", ResourceType = typeof(Resource))]
        public IEnumerable<LegalBasis> LegalBasis { get; set; } = new List<LegalBasis>();

        [Display(Name = "funding", ResourceType = typeof(Resource))]
        public IEnumerable<Financiation> Financiation { get; set; } = new List<Financiation>();

        [Display(Name = "scope", ResourceType = typeof(Resource))]
        public IEnumerable<Scope> Scope { get; set; } = new List<Scope>();

        [Display(Name = "ProjectType", ResourceType = typeof(Resources.Resource))]
        public IEnumerable<ProjectKind> ProjectKind { get; set; } = new List<ProjectKind>();

        [Display(Name = "FundingOther", ResourceType = typeof(Resource))]
        [RequiredIfValue(nameof(Financiation), (int)Domain.Models.PAP.Request.Financiation.Other, ErrorMessageResourceName = "FieldRequiredIfOtherFieldValue", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        public string? FinanciationOther { get; set; }

        [Display(Name = "LegalBasisOther", ResourceType = typeof(Resource))]
        [RequiredIfValue(nameof(LegalBasis), (int)Domain.Models.PAP.Request.LegalBasis.Other, ErrorMessageResourceName = "FieldRequiredIfOtherFieldValue", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        public string? LegalBasisOther { get; set; }

        [Display(Name = "ProjectKindOther", ResourceType = typeof(Resource))]
        [RequiredIfValue(nameof(ProjectKind), (int)Domain.Models.PAP.Request.ProjectKind.Other, ErrorMessageResourceName = "FieldRequiredIfOtherFieldValue", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        public string? ProjectKindOther { get; set; }

        [Display(Name = "ScopeOther", ResourceType = typeof(Resource))]
        [RequiredIfValue(nameof(Scope), (int)Domain.Models.PAP.Request.Scope.Other, ErrorMessageResourceName = "FieldRequiredIfOtherFieldValue", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        public string? ScopeOther { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resource))]
        public string? Description { get; set; }

        [Display(Name = "DescriptionFileOptional", ResourceType = typeof(Resource))]
        [AnyRequiredIf(nameof(Description), "__empty__",
               nameof(DescriptionFileNamesCount),
               ErrorMessageResourceName = "FieldRequiredIfOtherField",
               ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        public List<IFormFile> DescriptionFiles { get; set; } = new List<IFormFile>();

        [Display(Name = "DescriptionFileOptional", ResourceType = typeof(Resource))]
        [HiddenInput]
        public List<string> DescriptionFileNames { get; set; } = [];

        /// <summary>Proposal PDF of the FDPG import: shown with the description files, never deleted by the form.</summary>
        public string? ProposalPdfFileName { get; set; }

        // the proposal PDF counts as description file for the "text or file" rule
        [Display(Name = "DescriptionFileOptional", ResourceType = typeof(Resource))]
        [HiddenInput]
        public int DescriptionFileNamesCount => DescriptionFileNames.Count + (string.IsNullOrEmpty(ProposalPdfFileName) ? 0 : 1);

        [Display(Name = "EthicsCommitteeLater", ResourceType = typeof(Resource))]
        public bool EthicsCommitteeLater { get; set; }

        [Display(Name = "EthicsCommitteeFile", ResourceType = typeof(Resource))]
        [AnyRequiredIf(nameof(EthicsCommitteeLater), false,
               nameof(EthicsCommitteeFileNamesCount),
               ErrorMessageResourceName = "FieldRequiredIfOtherField",
               ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        public List<IFormFile> EthicsCommitteeFiles { get; set; } = new List<IFormFile>();

        [HiddenInput]
        public List<string> EthicsCommitteeFileNames { get; set; } = [];

        [HiddenInput]
        public int EthicsCommitteeFileNamesCount => EthicsCommitteeFileNames.Count;

        [Display(Name = "Tenant", ResourceType = typeof(Resource))]
        public string Tenant { get; set; } = string.Empty;

        public bool RequesterIsServicePrincipal { get; set; }
    }
}