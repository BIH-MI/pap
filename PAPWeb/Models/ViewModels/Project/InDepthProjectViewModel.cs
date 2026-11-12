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
using PAP.Resources;
using PAP.Web.Models.ViewModels.File;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.Project
{
    public class InDepthProjectViewModel : BaseProjectViewModel
    {
        [Display(Name = "Superior", ResourceType = typeof(Resource))]
        public string Superior { get; set; }

        [Display(Name = "SuperiorEmail", ResourceType = typeof(Resource))]
        public string? SuperiorEmail { get; set; }

        [Display(Name = "StudyCode", ResourceType = typeof(Resource))]
        public string StudyCode { get; set; }

        [Display(Name = "VoteDeadline", ResourceType = typeof(Resource))]
        public DateTimeOffset? VoteDeadline { get; set; }

        [Display(Name = "Centrum", ResourceType = typeof(Resource))]
        public string Centrum { get; set; }

        [Display(Name = "CentrumOther", ResourceType = typeof(Resource))]
        public string CentrumOther { get; set; }

        [Display(Name = "Position", ResourceType = typeof(Resource))]
        public string Position { get; set; }

        [Display(Name = "ContributingInstitution", ResourceType = typeof(Resource))]
        public bool ContributingInstitution { get; set; } = default;

        [Display(Name = "RequesterIsPI", ResourceType = typeof(Resource))]
        public bool RequesterIsPI { get; set; } = default;

        [Display(Name = "ResearchPartner", ResourceType = typeof(Resource))]
        public string? ResearchPartner { get; set; }

        [Display(Name = "ConsentDetails", ResourceType = typeof(Resource))]
        public string? ConsentDetails { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resource))]
        public string Description { get; set; }

        [Display(Name = "InternalComment", ResourceType = typeof(Resource))]
        public string InternalComment { get; set; }

        [Display(Name = "CreationDate", ResourceType = typeof(Resource))]
        public DateTimeOffset DateCreated { get; set; }

        [Display(Name = "LastStatusChangeDate", ResourceType = typeof(Resource))]
        public DateTimeOffset LastStatusChangeDate { get; set; }

        [Display(Name = "DescriptionFiles", ResourceType = typeof(Resource))]
        public List<FileViewModel> DescriptionFiles { get; set; } = [];
        [Display(Name = "EthicsCommitteeFiles", ResourceType = typeof(Resource))]
        public List<FileViewModel> EthicsCommitteeFiles { get; set; } = [];

        // files of the FDPG import, shown in their own rows
        [Display(Name = "ProposalPdfFiles", ResourceType = typeof(Resource))]
        public List<FileViewModel> ProposalPdfFiles { get; set; } = [];
        [Display(Name = "FeasibilityQueryFiles", ResourceType = typeof(Resource))]
        public List<FileViewModel> FeasibilityQueryFiles { get; set; } = [];
        [Display(Name = "DataRequestDescriptionFiles", ResourceType = typeof(Resource))]
        public List<FileViewModel> DataRequestDescriptionFiles { get; set; } = [];

        [Display(Name = "LegalBasis", ResourceType = typeof(Resource))]
        public IEnumerable<LegalBasis> LegalBasis { get; set; } = [];

        [Display(Name = "funding", ResourceType = typeof(Resource))]
        public IEnumerable<Financiation> Financiation { get; set; } = [];

        [Display(Name = "scope", ResourceType = typeof(Resource))]
        public IEnumerable<Scope> Scope { get; set; } = [];

        [Display(Name = "ProjectType", ResourceType = typeof(Resource))]
        public IEnumerable<ProjectKind> ProjectKind { get; set; } = [];

        [Display(Name = "FundingOther", ResourceType = typeof(Resource))]
        public string? FinanciationOther { get; set; }

        [Display(Name = "LegalBasisOther", ResourceType = typeof(Resource))]
        public string? LegalBasisOther { get; set; }

        [Display(Name = "ProjectKindOther", ResourceType = typeof(Resource))]
        public string? ProjectKindOther { get; set; }

        [Display(Name = "ScopeOther", ResourceType = typeof(Resource))]
        public string? ScopeOther { get; set; }

        [Display(Name = "EthicsCommitteeLater", ResourceType = typeof(Resource))]
        public bool EthicsCommitteeLater { get; set; }

        public ProjectStatus Status { get; set; }

        [Display(Name = "Attachments", ResourceType = typeof(Resource))]
        public int MessagesCount { get; set; }

        [Display(Name = "PrimaryCoordinator", ResourceType = typeof(Resource))]
        public string PrimaryCoordinatorFullname { get; set; }

        [Display(Name = "SecondaryCoordinator", ResourceType = typeof(Resource))]
        public string SecondaryCoordinatorFullName { get; set; }

        public bool IsAssigned { get; set; }

        public bool IsAccessable { get; set; }
    }
}
