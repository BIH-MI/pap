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

using PAPIntegration.Dtos;
using System.Text.Json.Serialization;
using static PAPIntegration.Dtos.ProposalDto;

namespace PAPIntegration.Dtos
{
    public class ProposalDetailsDto
    {
        /// <summary>
        /// Gets or Sets LocationStatus
        /// </summary>
        [JsonPropertyName("locationStatus")]
        public LocationStateEnum? LocationStatus { get; set; }

        /// <summary>
        /// Gets or Sets IsLocked
        /// </summary>
        [JsonPropertyName("isLocked")]
        public bool IsLocked { get; set; }

        /// <summary>
        /// Gets or Sets FormVersion
        /// </summary>
        [JsonPropertyName("formVersion")]
        public decimal FormVersion { get; set; }

        /// <summary>
        /// Gets or Sets Uploads
        /// </summary>
        [JsonPropertyName("uploads")]
        public List<UploadGetDto> Uploads { get; set; } = new();

        /// <summary>
        /// Gets or Sets Publications
        /// </summary>
        [JsonPropertyName("publications")]
        public List<PublicationGetDto> Publications { get; set; } = new();

        /// <summary>
        /// Gets or Sets History
        /// </summary>
        [JsonPropertyName("history")]
        public List<HistoryEventGetDto> History { get; set; } = new();

        /// <summary>
        /// Gets or Sets FdpgChecklist
        /// </summary>
        [JsonPropertyName("fdpgChecklist")]
        public FdpgChecklistGetDto FdpgChecklist { get; set; } = new();

        /// <summary>
        /// Gets or Sets Owner
        /// </summary>
        [JsonPropertyName("owner")]
        public OwnerDto Owner { get; set; } = new();

        /// <summary>
        /// Gets or Sets OwnerId
        /// </summary>
        [JsonPropertyName("ownerId")]
        public string OwnerId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets OwnerName
        /// </summary>
        [JsonPropertyName("ownerName")]
        public string OwnerName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets CreatedAt
        /// </summary>
        [JsonPropertyName("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }

        /// <summary>
        /// Gets or Sets UpdatedAt
        /// </summary>
        [JsonPropertyName("updatedAt")]
        public DateTimeOffset UpdatedAt { get; set; }

        /// <summary>
        /// Gets or Sets SubmittedAt
        /// </summary>
        [JsonPropertyName("submittedAt")]
        public DateTimeOffset SubmittedAt { get; set; }

        /// <summary>
        /// Gets or Sets StatusChangeToLocationCheckAt
        /// </summary>
        [JsonPropertyName("statusChangeToLocationCheckAt")]
        public DateTimeOffset StatusChangeToLocationCheckAt { get; set; }

        /// <summary>
        /// Gets or Sets StatusChangeToLocationContractingAt
        /// </summary>
        [JsonPropertyName("statusChangeToLocationContractingAt")]
        public DateTimeOffset StatusChangeToLocationContractingAt { get; set; }

        /// <summary>
        /// Gets or Sets VarVersion
        /// </summary>
        [JsonPropertyName("version")]
        public ModelVersion VarVersion { get; set; } = new();

        /// <summary>
        /// Gets or Sets OpenFdpgTasks
        /// </summary>
        [JsonPropertyName("openFdpgTasks")]
        public List<FdpgTaskGetDto> OpenFdpgTasks { get; set; } = new();

        /// <summary>
        /// Gets or Sets NumberOfSignedLocations
        /// </summary>
        [JsonPropertyName("numberOfSignedLocations")]
        public decimal NumberOfSignedLocations { get; set; }

        /// <summary>
        /// Gets or Sets ContractAcceptedByResearcher
        /// </summary>
        [JsonPropertyName("contractAcceptedByResearcher")]
        public bool ContractAcceptedByResearcher { get; set; }

        /// <summary>
        /// Gets or Sets ContractRejectedByResearcher
        /// </summary>
        [JsonPropertyName("contractRejectedByResearcher")]
        public bool ContractRejectedByResearcher { get; set; }

        /// <summary>
        /// Gets or Sets ContractRejectedByResearcherReason
        /// </summary>
        [JsonPropertyName("contractRejectedByResearcherReason")]
        public string ContractRejectedByResearcherReason { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets IsContractingComplete
        /// </summary>
        [JsonPropertyName("isContractingComplete")]
        public bool IsContractingComplete { get; set; }

        /// <summary>
        /// Gets or Sets ResearcherSignedAt
        /// </summary>
        [JsonPropertyName("researcherSignedAt")]
        public DateTimeOffset ResearcherSignedAt { get; set; }

        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        [JsonPropertyName("_id")]
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets OpenDizChecks
        /// </summary>
        [JsonPropertyName("openDizChecks")]
        public List<string> OpenDizChecks { get; set; } = new();

        /// <summary>
        /// Gets or Sets DizApprovedLocations
        /// </summary>
        [JsonPropertyName("dizApprovedLocations")]
        public List<string> DizApprovedLocations { get; set; } = new();

        /// <summary>
        /// Gets or Sets OpenDizConditionChecks
        /// </summary>
        [JsonPropertyName("openDizConditionChecks")]
        public List<string> OpenDizConditionChecks { get; set; } = new();

        /// <summary>
        /// Gets or Sets UacApprovedLocations
        /// </summary>
        [JsonPropertyName("uacApprovedLocations")]
        public List<string> UacApprovedLocations { get; set; } = new();

        /// <summary>
        /// Gets or Sets UacApprovedLocationsCount
        /// </summary>
        [JsonPropertyName("uacApprovedLocationsCount")]
        public decimal UacApprovedLocationsCount { get; set; }

        /// <summary>
        /// Gets or Sets RequestedButExcludedLocations
        /// </summary>
        [JsonPropertyName("requestedButExcludedLocations")]
        public List<string> RequestedButExcludedLocations { get; set; } = new();

        /// <summary>
        /// Gets or Sets RequestedButExcludedLocationsCount
        /// </summary>
        [JsonPropertyName("requestedButExcludedLocationsCount")]
        public decimal RequestedButExcludedLocationsCount { get; set; }

        /// <summary>
        /// Gets or Sets SignedContracts
        /// </summary>
        [JsonPropertyName("signedContracts")]
        public List<string> SignedContracts { get; set; } = new();

        /// <summary>
        /// Gets or Sets SignedContractsCount
        /// </summary>
        [JsonPropertyName("signedContractsCount")]
        public decimal SignedContractsCount { get; set; }

        /// <summary>
        /// Gets or Sets SignedContractsPendingCount
        /// </summary>
        [JsonPropertyName("signedContractsPendingCount")]
        public decimal SignedContractsPendingCount { get; set; }

        /// <summary>
        /// Gets or Sets AdditionalLocationInformation
        /// </summary>
        [JsonPropertyName("additionalLocationInformation")]
        public List<AdditionalLocationInformationGetDto> AdditionalLocationInformation { get; set; } = new();

        /// <summary>
        /// Gets or Sets DizDetails
        /// </summary>
        [JsonPropertyName("dizDetails")]
        public List<DizDetailsGetDto> DizDetails { get; set; } = new();

        /// <summary>
        /// Gets or Sets LocationConditionDraft
        /// </summary>
        [JsonPropertyName("locationConditionDraft")]
        public List<ConditionalApprovalGetDto> LocationConditionDraft { get; set; } = new();

        /// <summary>
        /// Gets or Sets ConditionalApprovals
        /// </summary>
        [JsonPropertyName("conditionalApprovals")]
        public List<ConditionalApprovalGetDto> ConditionalApprovals { get; set; } = new();

        /// <summary>
        /// Gets or Sets ConditionalApprovalsCount
        /// </summary>
        [JsonPropertyName("conditionalApprovalsCount")]
        public int ConditionalApprovalsCount { get; set; }

        /// <summary>
        /// Gets or Sets UacApprovals
        /// </summary>
        [JsonPropertyName("uacApprovals")]
        public List<UacApprovalGetDto> UacApprovals { get; set; } = new();

        /// <summary>
        /// Gets or Sets UacApprovalsCount
        /// </summary>
        [JsonPropertyName("uacApprovalsCount")]
        public decimal UacApprovalsCount { get; set; }

        /// <summary>
        /// Gets or Sets DeclineReasons
        /// </summary>
        [JsonPropertyName("declineReasons")]
        public List<DeclineReasonDto> DeclineReasons { get; set; } = new();

        /// <summary>
        /// Gets or Sets IsParticipatingScientist
        /// </summary>
        [JsonPropertyName("isParticipatingScientist")]
        public bool IsParticipatingScientist { get; set; }

        /// <summary>
        /// Gets or Sets Deadlines
        /// </summary>
        [JsonPropertyName("deadlines")]
        public SetDeadlinesDto Deadlines { get; set; } = new();

        /// <summary>
        /// Gets or Sets ProjectAbbreviation
        /// </summary>
        [JsonPropertyName("projectAbbreviation")]
        public string ProjectAbbreviation { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets Participants
        /// </summary>
        [JsonPropertyName("participants")]
        public List<ParticipantDto> Participants { get; set; } = new();

        /// <summary>
        /// Gets or Sets Applicant
        /// </summary>
        [JsonPropertyName("applicant")]
        public ApplicantDto Applicant { get; set; } = new();

        /// <summary>
        /// Gets or Sets ProjectResponsible
        /// </summary>
        [JsonPropertyName("projectResponsible")]
        public ProjectResponsibleDto ProjectResponsible { get; set; } = new();

        /// <summary>
        /// Gets or Sets ProjectUser
        /// </summary>
        [JsonPropertyName("projectUser")]
        public ProjectUserDto ProjectUser { get; set; } = new();

        /// <summary>
        /// Gets or Sets UserProject
        /// </summary>
        [JsonPropertyName("userProject")]
        public UserProjectDto UserProject { get; set; } = new();

        /// <summary>
        /// Gets or Sets RequestedData
        /// </summary>
        [JsonPropertyName("requestedData")]
        public RequestedDataDto RequestedData { get; set; } = new();

        /// <summary>
        /// Gets or Sets SelectedDataSources
        /// </summary>
        [JsonPropertyName("selectedDataSources")]
        public List<SelectedDataSourcesEnum> SelectedDataSources { get; set; } = new();

        /// <summary>
        /// Gets or Sets DataSourceLocaleId
        /// </summary>
        [JsonPropertyName("dataSourceLocaleId")]
        public string DataSourceLocaleId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or Sets IsDoneOverview
        /// </summary>
        [JsonPropertyName("isDoneOverview")]
        public Object? IsDoneOverview { get; set; }

        /// <summary>
        /// Gets or Sets DueDateForStatus
        /// </summary>
        [JsonPropertyName("dueDateForStatus")]
        public DateTimeOffset? DueDateForStatus { get; set; }

        /// <summary>
        /// Gets or Sets NumberOfRequestedLocations
        /// </summary>
        [JsonPropertyName("numberOfRequestedLocations")]
        public decimal? NumberOfRequestedLocations { get; set; }

        /// <summary>
        /// Gets or Sets NumberOfApprovedLocations
        /// </summary>
        [JsonPropertyName("numberOfApprovedLocations")]
        public decimal? NumberOfApprovedLocations { get; set; }

        /// <summary>
        /// Gets or Sets TotalPromisedDataAmount
        /// </summary>
        [JsonPropertyName("totalPromisedDataAmount")]
        public decimal? TotalPromisedDataAmount { get; set; }

        /// <summary>
        /// Gets or Sets TotalContractedDataAmount
        /// </summary>
        [JsonPropertyName("totalContractedDataAmount")]
        public decimal? TotalContractedDataAmount { get; set; }

        /// <summary>
        /// Gets or Sets FdpgCheckNotes
        /// </summary>
        [JsonPropertyName("fdpgCheckNotes")]
        public string? FdpgCheckNotes { get; set; }
    }
}
