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

using System.Text.Json.Serialization;

namespace PAPIntegration.Dtos
{
    public class ProposalDto
    {
        [JsonPropertyName("projectAbbreviation")]
        public string ProjectAbbreviation { get; set; } = string.Empty;

        [JsonPropertyName("projectTitle")]
        public string ProjectTitle { get; set; } = string.Empty;

        [JsonPropertyName("ownerName")]
        public string OwnerName { get; set; } = string.Empty;

        [JsonPropertyName("ownerId")]
        public string OwnerId { get; set; } = string.Empty;

        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("updatedAt")]
        public DateTime UpdatedAt { get; set; }

        [JsonPropertyName("status")]
        public StatusEnum Status { get; set; }

        [JsonPropertyName("isLocked")]
        public bool IsLocked { get; set; }

        [JsonPropertyName("submittedAt")]
        public DateTime? SubmittedAt { get; set; }

        [JsonPropertyName("dueDateForStatus")]
        public DateTime? DueDateForStatus { get; set; }

        [JsonPropertyName("contractAcceptedByResearcher")]
        public bool ContractAcceptedByResearcher { get; set; }

        [JsonPropertyName("contractRejectedByResearcher")]
        public bool ContractRejectedByResearcher { get; set; }

        [JsonPropertyName("requestedLocationsCount")]
        public int RequestedLocationsCount { get; set; }

        [JsonPropertyName("approvedLocationsCount")]
        public int ApprovedLocationsCount { get; set; }

        [JsonPropertyName("locationState")]
        public LocationStateEnum LocationState { get; set; }

        [JsonPropertyName("_id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("selectedDataSources")]
        public List<SelectedDataSourcesEnum> SelectedDataSources { get; set; } = [];


        /// <summary>
        /// Defines SelectedDataSources
        /// </summary>
        public enum SelectedDataSourcesEnum
        {
            /// <summary>
            /// Enum MII for value: MII
            /// </summary>
            MII = 1,

            /// <summary>
            /// Enum DIFE for value: DIFE
            /// </summary>
            DIFE = 2
        }

        /// <summary>
        /// Returns a <see cref="SelectedDataSourcesEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static SelectedDataSourcesEnum SelectedDataSourcesEnumFromString(string value)
        {
            if (value.Equals("MII"))
                return SelectedDataSourcesEnum.MII;

            if (value.Equals("DIFE"))
                return SelectedDataSourcesEnum.DIFE;

            throw new NotImplementedException($"Could not convert value to type SelectedDataSourcesEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="SelectedDataSourcesEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static SelectedDataSourcesEnum? SelectedDataSourcesEnumFromStringOrDefault(string value)
        {
            if (value.Equals("MII"))
                return SelectedDataSourcesEnum.MII;

            if (value.Equals("DIFE"))
                return SelectedDataSourcesEnum.DIFE;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="SelectedDataSourcesEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string SelectedDataSourcesEnumToJsonValue(SelectedDataSourcesEnum? value)
        {
            if (value == SelectedDataSourcesEnum.MII)
                return "MII";

            if (value == SelectedDataSourcesEnum.DIFE)
                return "DIFE";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Defines LocationState
        /// </summary>
        public enum LocationStateEnum
        {
            /// <summary>
            /// Enum DIZCHECK for value: DIZ_CHECK
            /// </summary>
            DIZCHECK = 1,

            /// <summary>
            /// Enum DIZAPPROVED for value: DIZ_APPROVED
            /// </summary>
            DIZAPPROVED = 2,

            /// <summary>
            /// Enum DIZCONDITIONCHECK for value: DIZ_CONDITION_CHECK
            /// </summary>
            DIZCONDITIONCHECK = 3,

            /// <summary>
            /// Enum UACAPPROVED for value: UAC_APPROVED
            /// </summary>
            UACAPPROVED = 4,

            /// <summary>
            /// Enum DIZCONDITIONAPPROVED for value: DIZ_CONDITION_APPROVED
            /// </summary>
            DIZCONDITIONAPPROVED = 5,

            /// <summary>
            /// Enum SIGNEDCONTRACT for value: SIGNED_CONTRACT
            /// </summary>
            SIGNEDCONTRACT = 6,

            /// <summary>
            /// Enum SIGNEDCONTRACTANDCONTRACTINGDONE for value: SIGNED_CONTRACT_AND_CONTRACTING_DONE
            /// </summary>
            SIGNEDCONTRACTANDCONTRACTINGDONE = 7,

            /// <summary>
            /// Enum REQUESTEDBUTEXCLUDED for value: REQUESTED_BUT_EXCLUDED
            /// </summary>
            REQUESTEDBUTEXCLUDED = 8,

            /// <summary>
            /// Enum NOTREQUESTED for value: NOT_REQUESTED
            /// </summary>
            NOTREQUESTED = 9,

            /// <summary>
            /// Enum CONDITIONALAPPROVALDECLINED for value: CONDITIONAL_APPROVAL_DECLINED
            /// </summary>
            CONDITIONALAPPROVALDECLINED = 10,

            /// <summary>
            /// Enum RESEARCHERREJECTEDCONTRACT for value: RESEARCHER_REJECTED_CONTRACT
            /// </summary>
            RESEARCHERREJECTEDCONTRACT = 11,

            /// <summary>
            /// Enum RESEARCHERACCEPTEDCONTRACT for value: RESEARCHER_ACCEPTED_CONTRACT
            /// </summary>
            RESEARCHERACCEPTEDCONTRACT = 12,

            /// <summary>
            /// Enum CONDITIONALAPPROVALACCEPTED for value: CONDITIONAL_APPROVAL_ACCEPTED
            /// </summary>
            CONDITIONALAPPROVALACCEPTED = 13,

            /// <summary>
            /// Enum CONDITIONALAPPROVALPENDING for value: CONDITIONAL_APPROVAL_PENDING
            /// </summary>
            CONDITIONALAPPROVALPENDING = 14
        }

        /// <summary>
        /// Returns a <see cref="LocationStateEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static LocationStateEnum LocationStateEnumFromString(string value)
        {
            if (value.Equals("DIZ_CHECK"))
                return LocationStateEnum.DIZCHECK;

            if (value.Equals("DIZ_APPROVED"))
                return LocationStateEnum.DIZAPPROVED;

            if (value.Equals("DIZ_CONDITION_CHECK"))
                return LocationStateEnum.DIZCONDITIONCHECK;

            if (value.Equals("UAC_APPROVED"))
                return LocationStateEnum.UACAPPROVED;

            if (value.Equals("DIZ_CONDITION_APPROVED"))
                return LocationStateEnum.DIZCONDITIONAPPROVED;

            if (value.Equals("SIGNED_CONTRACT"))
                return LocationStateEnum.SIGNEDCONTRACT;

            if (value.Equals("SIGNED_CONTRACT_AND_CONTRACTING_DONE"))
                return LocationStateEnum.SIGNEDCONTRACTANDCONTRACTINGDONE;

            if (value.Equals("REQUESTED_BUT_EXCLUDED"))
                return LocationStateEnum.REQUESTEDBUTEXCLUDED;

            if (value.Equals("NOT_REQUESTED"))
                return LocationStateEnum.NOTREQUESTED;

            if (value.Equals("CONDITIONAL_APPROVAL_DECLINED"))
                return LocationStateEnum.CONDITIONALAPPROVALDECLINED;

            if (value.Equals("RESEARCHER_REJECTED_CONTRACT"))
                return LocationStateEnum.RESEARCHERREJECTEDCONTRACT;

            if (value.Equals("RESEARCHER_ACCEPTED_CONTRACT"))
                return LocationStateEnum.RESEARCHERACCEPTEDCONTRACT;

            if (value.Equals("CONDITIONAL_APPROVAL_ACCEPTED"))
                return LocationStateEnum.CONDITIONALAPPROVALACCEPTED;

            if (value.Equals("CONDITIONAL_APPROVAL_PENDING"))
                return LocationStateEnum.CONDITIONALAPPROVALPENDING;

            throw new NotImplementedException($"Could not convert value to type LocationStateEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="LocationStateEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static LocationStateEnum? LocationStateEnumFromStringOrDefault(string value)
        {
            if (value.Equals("DIZ_CHECK"))
                return LocationStateEnum.DIZCHECK;

            if (value.Equals("DIZ_APPROVED"))
                return LocationStateEnum.DIZAPPROVED;

            if (value.Equals("DIZ_CONDITION_CHECK"))
                return LocationStateEnum.DIZCONDITIONCHECK;

            if (value.Equals("UAC_APPROVED"))
                return LocationStateEnum.UACAPPROVED;

            if (value.Equals("DIZ_CONDITION_APPROVED"))
                return LocationStateEnum.DIZCONDITIONAPPROVED;

            if (value.Equals("SIGNED_CONTRACT"))
                return LocationStateEnum.SIGNEDCONTRACT;

            if (value.Equals("SIGNED_CONTRACT_AND_CONTRACTING_DONE"))
                return LocationStateEnum.SIGNEDCONTRACTANDCONTRACTINGDONE;

            if (value.Equals("REQUESTED_BUT_EXCLUDED"))
                return LocationStateEnum.REQUESTEDBUTEXCLUDED;

            if (value.Equals("NOT_REQUESTED"))
                return LocationStateEnum.NOTREQUESTED;

            if (value.Equals("CONDITIONAL_APPROVAL_DECLINED"))
                return LocationStateEnum.CONDITIONALAPPROVALDECLINED;

            if (value.Equals("RESEARCHER_REJECTED_CONTRACT"))
                return LocationStateEnum.RESEARCHERREJECTEDCONTRACT;

            if (value.Equals("RESEARCHER_ACCEPTED_CONTRACT"))
                return LocationStateEnum.RESEARCHERACCEPTEDCONTRACT;

            if (value.Equals("CONDITIONAL_APPROVAL_ACCEPTED"))
                return LocationStateEnum.CONDITIONALAPPROVALACCEPTED;

            if (value.Equals("CONDITIONAL_APPROVAL_PENDING"))
                return LocationStateEnum.CONDITIONALAPPROVALPENDING;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="LocationStateEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string LocationStateEnumToJsonValue(LocationStateEnum? value)
        {
            if (value == LocationStateEnum.DIZCHECK)
                return "DIZ_CHECK";

            if (value == LocationStateEnum.DIZAPPROVED)
                return "DIZ_APPROVED";

            if (value == LocationStateEnum.DIZCONDITIONCHECK)
                return "DIZ_CONDITION_CHECK";

            if (value == LocationStateEnum.UACAPPROVED)
                return "UAC_APPROVED";

            if (value == LocationStateEnum.DIZCONDITIONAPPROVED)
                return "DIZ_CONDITION_APPROVED";

            if (value == LocationStateEnum.SIGNEDCONTRACT)
                return "SIGNED_CONTRACT";

            if (value == LocationStateEnum.SIGNEDCONTRACTANDCONTRACTINGDONE)
                return "SIGNED_CONTRACT_AND_CONTRACTING_DONE";

            if (value == LocationStateEnum.REQUESTEDBUTEXCLUDED)
                return "REQUESTED_BUT_EXCLUDED";

            if (value == LocationStateEnum.NOTREQUESTED)
                return "NOT_REQUESTED";

            if (value == LocationStateEnum.CONDITIONALAPPROVALDECLINED)
                return "CONDITIONAL_APPROVAL_DECLINED";

            if (value == LocationStateEnum.RESEARCHERREJECTEDCONTRACT)
                return "RESEARCHER_REJECTED_CONTRACT";

            if (value == LocationStateEnum.RESEARCHERACCEPTEDCONTRACT)
                return "RESEARCHER_ACCEPTED_CONTRACT";

            if (value == LocationStateEnum.CONDITIONALAPPROVALACCEPTED)
                return "CONDITIONAL_APPROVAL_ACCEPTED";

            if (value == LocationStateEnum.CONDITIONALAPPROVALPENDING)
                return "CONDITIONAL_APPROVAL_PENDING";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }


        /// <summary>
        /// Defines Status
        /// </summary>
        public enum StatusEnum
        {
            /// <summary>
            /// Enum DRAFT for value: DRAFT
            /// </summary>
            DRAFT = 1,

            /// <summary>
            /// Enum REJECTED for value: REJECTED
            /// </summary>
            REJECTED = 2,

            /// <summary>
            /// Enum ARCHIVED for value: ARCHIVED
            /// </summary>
            ARCHIVED = 3,

            /// <summary>
            /// Enum REWORK for value: REWORK
            /// </summary>
            REWORK = 4,

            /// <summary>
            /// Enum FDPGCHECK for value: FDPG_CHECK
            /// </summary>
            FDPGCHECK = 5,

            /// <summary>
            /// Enum LOCATIONCHECK for value: LOCATION_CHECK
            /// </summary>
            LOCATIONCHECK = 6,

            /// <summary>
            /// Enum CONTRACTING for value: CONTRACTING
            /// </summary>
            CONTRACTING = 7,

            /// <summary>
            /// Enum EXPECTDATADELIVERY for value: EXPECT_DATA_DELIVERY
            /// </summary>
            EXPECTDATADELIVERY = 8,

            /// <summary>
            /// Enum DATARESEARCH for value: DATA_RESEARCH
            /// </summary>
            DATARESEARCH = 9,

            /// <summary>
            /// Enum DATACORRUPT for value: DATA_CORRUPT
            /// </summary>
            DATACORRUPT = 10,

            /// <summary>
            /// Enum FINISHEDPROJECT for value: FINISHED_PROJECT
            /// </summary>
            FINISHEDPROJECT = 11,

            /// <summary>
            /// Enum READYTOARCHIVE for value: READY_TO_ARCHIVE
            /// </summary>
            READYTOARCHIVE = 12,

            /// <summary>
            /// Enum READYTOPUBLISH for value: READY_TO_PUBLISH
            /// </summary>
            READYTOPUBLISH = 13,

            /// <summary>
            /// Enum PUBLISHED for value: PUBLISHED
            /// </summary>
            PUBLISHED = 14
        }

        /// <summary>
        /// Returns a <see cref="StatusEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static StatusEnum StatusEnumFromString(string value)
        {
            if (value.Equals("DRAFT"))
                return StatusEnum.DRAFT;

            if (value.Equals("REJECTED"))
                return StatusEnum.REJECTED;

            if (value.Equals("ARCHIVED"))
                return StatusEnum.ARCHIVED;

            if (value.Equals("REWORK"))
                return StatusEnum.REWORK;

            if (value.Equals("FDPG_CHECK"))
                return StatusEnum.FDPGCHECK;

            if (value.Equals("LOCATION_CHECK"))
                return StatusEnum.LOCATIONCHECK;

            if (value.Equals("CONTRACTING"))
                return StatusEnum.CONTRACTING;

            if (value.Equals("EXPECT_DATA_DELIVERY"))
                return StatusEnum.EXPECTDATADELIVERY;

            if (value.Equals("DATA_RESEARCH"))
                return StatusEnum.DATARESEARCH;

            if (value.Equals("DATA_CORRUPT"))
                return StatusEnum.DATACORRUPT;

            if (value.Equals("FINISHED_PROJECT"))
                return StatusEnum.FINISHEDPROJECT;

            if (value.Equals("READY_TO_ARCHIVE"))
                return StatusEnum.READYTOARCHIVE;

            if (value.Equals("READY_TO_PUBLISH"))
                return StatusEnum.READYTOPUBLISH;

            if (value.Equals("PUBLISHED"))
                return StatusEnum.PUBLISHED;

            throw new NotImplementedException($"Could not convert value to type StatusEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="StatusEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static StatusEnum? StatusEnumFromStringOrDefault(string value)
        {
            if (value.Equals("DRAFT"))
                return StatusEnum.DRAFT;

            if (value.Equals("REJECTED"))
                return StatusEnum.REJECTED;

            if (value.Equals("ARCHIVED"))
                return StatusEnum.ARCHIVED;

            if (value.Equals("REWORK"))
                return StatusEnum.REWORK;

            if (value.Equals("FDPG_CHECK"))
                return StatusEnum.FDPGCHECK;

            if (value.Equals("LOCATION_CHECK"))
                return StatusEnum.LOCATIONCHECK;

            if (value.Equals("CONTRACTING"))
                return StatusEnum.CONTRACTING;

            if (value.Equals("EXPECT_DATA_DELIVERY"))
                return StatusEnum.EXPECTDATADELIVERY;

            if (value.Equals("DATA_RESEARCH"))
                return StatusEnum.DATARESEARCH;

            if (value.Equals("DATA_CORRUPT"))
                return StatusEnum.DATACORRUPT;

            if (value.Equals("FINISHED_PROJECT"))
                return StatusEnum.FINISHEDPROJECT;

            if (value.Equals("READY_TO_ARCHIVE"))
                return StatusEnum.READYTOARCHIVE;

            if (value.Equals("READY_TO_PUBLISH"))
                return StatusEnum.READYTOPUBLISH;

            if (value.Equals("PUBLISHED"))
                return StatusEnum.PUBLISHED;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="StatusEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string StatusEnumToJsonValue(StatusEnum value)
        {
            if (value == StatusEnum.DRAFT)
                return "DRAFT";

            if (value == StatusEnum.REJECTED)
                return "REJECTED";

            if (value == StatusEnum.ARCHIVED)
                return "ARCHIVED";

            if (value == StatusEnum.REWORK)
                return "REWORK";

            if (value == StatusEnum.FDPGCHECK)
                return "FDPG_CHECK";

            if (value == StatusEnum.LOCATIONCHECK)
                return "LOCATION_CHECK";

            if (value == StatusEnum.CONTRACTING)
                return "CONTRACTING";

            if (value == StatusEnum.EXPECTDATADELIVERY)
                return "EXPECT_DATA_DELIVERY";

            if (value == StatusEnum.DATARESEARCH)
                return "DATA_RESEARCH";

            if (value == StatusEnum.DATACORRUPT)
                return "DATA_CORRUPT";

            if (value == StatusEnum.FINISHEDPROJECT)
                return "FINISHED_PROJECT";

            if (value == StatusEnum.READYTOARCHIVE)
                return "READY_TO_ARCHIVE";

            if (value == StatusEnum.READYTOPUBLISH)
                return "READY_TO_PUBLISH";

            if (value == StatusEnum.PUBLISHED)
                return "PUBLISHED";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }
    }
}
