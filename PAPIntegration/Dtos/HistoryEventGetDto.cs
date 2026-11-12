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
    /// <summary>
    /// HistoryEventGetDto
    /// </summary>
    public class HistoryEventGetDto
    {
        /// <summary>
        /// Defines Type
        /// </summary>
        public enum TypeEnum
        {
            /// <summary>
            /// Enum PROPOSALLOCKTRUE for value: PROPOSAL_LOCK_TRUE
            /// </summary>
            PROPOSALLOCKTRUE = 1,

            /// <summary>
            /// Enum PROPOSALLOCKFALSE for value: PROPOSAL_LOCK_FALSE
            /// </summary>
            PROPOSALLOCKFALSE = 2,

            /// <summary>
            /// Enum PROPOSALCREATING for value: PROPOSAL_CREATING
            /// </summary>
            PROPOSALCREATING = 3,

            /// <summary>
            /// Enum PROPOSALFDPGCHECK for value: PROPOSAL_FDPG_CHECK
            /// </summary>
            PROPOSALFDPGCHECK = 4,

            /// <summary>
            /// Enum PROPOSALREWORK for value: PROPOSAL_REWORK
            /// </summary>
            PROPOSALREWORK = 5,

            /// <summary>
            /// Enum PROPOSALREJECT for value: PROPOSAL_REJECT
            /// </summary>
            PROPOSALREJECT = 6,

            /// <summary>
            /// Enum PROPOSALLOCATIONCHECK for value: PROPOSAL_LOCATION_CHECK
            /// </summary>
            PROPOSALLOCATIONCHECK = 7,

            /// <summary>
            /// Enum PROPOSALCONTRACTING for value: PROPOSAL_CONTRACTING
            /// </summary>
            PROPOSALCONTRACTING = 8,

            /// <summary>
            /// Enum PROPOSALDATADELIVERY for value: PROPOSAL_DATA_DELIVERY
            /// </summary>
            PROPOSALDATADELIVERY = 9,

            /// <summary>
            /// Enum PROPOSALDATACORRUPT for value: PROPOSAL_DATA_CORRUPT
            /// </summary>
            PROPOSALDATACORRUPT = 10,

            /// <summary>
            /// Enum PROPOSALDATARESEARCH for value: PROPOSAL_DATA_RESEARCH
            /// </summary>
            PROPOSALDATARESEARCH = 11,

            /// <summary>
            /// Enum PROPOSALFINISHED for value: PROPOSAL_FINISHED
            /// </summary>
            PROPOSALFINISHED = 12,

            /// <summary>
            /// Enum PROPOSALREADYTOARCHIVE for value: PROPOSAL_READY_TO_ARCHIVE
            /// </summary>
            PROPOSALREADYTOARCHIVE = 13,

            /// <summary>
            /// Enum PROPOSALARCHIVED for value: PROPOSAL_ARCHIVED
            /// </summary>
            PROPOSALARCHIVED = 14,

            /// <summary>
            /// Enum DIZVOTEACCEPT for value: DIZ_VOTE_ACCEPT
            /// </summary>
            DIZVOTEACCEPT = 15,

            /// <summary>
            /// Enum DIZVOTEDECLINE for value: DIZ_VOTE_DECLINE
            /// </summary>
            DIZVOTEDECLINE = 16,

            /// <summary>
            /// Enum DIZACCEPTWITHCONDITIONS for value: DIZ_ACCEPT_WITH_CONDITIONS
            /// </summary>
            DIZACCEPTWITHCONDITIONS = 17,

            /// <summary>
            /// Enum DIZACCEPTWITHOUTCONDITIONS for value: DIZ_ACCEPT_WITHOUT_CONDITIONS
            /// </summary>
            DIZACCEPTWITHOUTCONDITIONS = 18,

            /// <summary>
            /// Enum DIZDECLINEONCONDITIONS for value: DIZ_DECLINE_ON_CONDITIONS
            /// </summary>
            DIZDECLINEONCONDITIONS = 19,

            /// <summary>
            /// Enum UACVOTEACCEPT for value: UAC_VOTE_ACCEPT
            /// </summary>
            UACVOTEACCEPT = 20,

            /// <summary>
            /// Enum UACVOTECONDITIONALACCEPT for value: UAC_VOTE_CONDITIONAL_ACCEPT
            /// </summary>
            UACVOTECONDITIONALACCEPT = 21,

            /// <summary>
            /// Enum UACVOTEDECLINE for value: UAC_VOTE_DECLINE
            /// </summary>
            UACVOTEDECLINE = 22,

            /// <summary>
            /// Enum UACCONDITIONACCEPT for value: UAC_CONDITION_ACCEPT
            /// </summary>
            UACCONDITIONACCEPT = 23,

            /// <summary>
            /// Enum UACCONDITIONDECLINE for value: UAC_CONDITION_DECLINE
            /// </summary>
            UACCONDITIONDECLINE = 24,

            /// <summary>
            /// Enum FDPGAPPROVEDLOCATIONREMOVED for value: FDPG_APPROVED_LOCATION_REMOVED
            /// </summary>
            FDPGAPPROVEDLOCATIONREMOVED = 25,

            /// <summary>
            /// Enum FDPGLOCATIONVOTEREVERTED for value: FDPG_LOCATION_VOTE_REVERTED
            /// </summary>
            FDPGLOCATIONVOTEREVERTED = 26,

            /// <summary>
            /// Enum CONTRACTRESEARCHERAPPROVED for value: CONTRACT_RESEARCHER_APPROVED
            /// </summary>
            CONTRACTRESEARCHERAPPROVED = 27,

            /// <summary>
            /// Enum CONTRACTRESEARCHERREJECTED for value: CONTRACT_RESEARCHER_REJECTED
            /// </summary>
            CONTRACTRESEARCHERREJECTED = 28,

            /// <summary>
            /// Enum CONTRACTLOCATIONAPPROVED for value: CONTRACT_LOCATION_APPROVED
            /// </summary>
            CONTRACTLOCATIONAPPROVED = 29,

            /// <summary>
            /// Enum CONTRACTLOCATIONREJECTED for value: CONTRACT_LOCATION_REJECTED
            /// </summary>
            CONTRACTLOCATIONREJECTED = 30,

            /// <summary>
            /// Enum CONTRACTSYSTEMREJECTED for value: CONTRACT_SYSTEM_REJECTED
            /// </summary>
            CONTRACTSYSTEMREJECTED = 31,

            /// <summary>
            /// Enum CONTRACTUPDATED for value: CONTRACT_UPDATED
            /// </summary>
            CONTRACTUPDATED = 32,

            /// <summary>
            /// Enum PARTICIPANTADDED for value: PARTICIPANT_ADDED
            /// </summary>
            PARTICIPANTADDED = 33,

            /// <summary>
            /// Enum PARTICIPANTREMOVED for value: PARTICIPANT_REMOVED
            /// </summary>
            PARTICIPANTREMOVED = 34,

            /// <summary>
            /// Enum PARTICIPANTUPDATED for value: PARTICIPANT_UPDATED
            /// </summary>
            PARTICIPANTUPDATED = 35,

            /// <summary>
            /// Enum FDPGDEADLINECHANGE for value: FDPG_DEADLINE_CHANGE
            /// </summary>
            FDPGDEADLINECHANGE = 36,

            /// <summary>
            /// Enum LOCATIONCHECKDEADLINECHANGE for value: LOCATION_CHECK_DEADLINE_CHANGE
            /// </summary>
            LOCATIONCHECKDEADLINECHANGE = 37,

            /// <summary>
            /// Enum LOCATIONCONTRACTINGDEADLINECHANGE for value: LOCATION_CONTRACTING_DEADLINE_CHANGE
            /// </summary>
            LOCATIONCONTRACTINGDEADLINECHANGE = 38,

            /// <summary>
            /// Enum EXPECTDATADELIVERYDEADLINECHANGE for value: EXPECT_DATA_DELIVERY_DEADLINE_CHANGE
            /// </summary>
            EXPECTDATADELIVERYDEADLINECHANGE = 39,

            /// <summary>
            /// Enum DATACORRUPTEDDEADLINECHANGE for value: DATA_CORRUPTED_DEADLINE_CHANGE
            /// </summary>
            DATACORRUPTEDDEADLINECHANGE = 40,

            /// <summary>
            /// Enum FINISHEDPROJECTDEADLINECHANGE for value: FINISHED_PROJECT_DEADLINE_CHANGE
            /// </summary>
            FINISHEDPROJECTDEADLINECHANGE = 41,

            /// <summary>
            /// Enum PROPOSALPUBLISHED for value: PROPOSAL_PUBLISHED
            /// </summary>
            PROPOSALPUBLISHED = 42,

            /// <summary>
            /// Enum PROPOSALCOPYASINTERNALREGISTRATION for value: PROPOSAL_COPY_AS_INTERNAL_REGISTRATION
            /// </summary>
            PROPOSALCOPYASINTERNALREGISTRATION = 43,

            /// <summary>
            /// Enum CONTRACTINGSKIPPED for value: CONTRACTING_SKIPPED
            /// </summary>
            CONTRACTINGSKIPPED = 44,

            /// <summary>
            /// Enum DMOREQUEST for value: DMO_REQUEST
            /// </summary>
            DMOREQUEST = 45,

            /// <summary>
            /// Enum DMODENY for value: DMO_DENY
            /// </summary>
            DMODENY = 46,

            /// <summary>
            /// Enum DMOACCEPT for value: DMO_ACCEPT
            /// </summary>
            DMOACCEPT = 47,

            /// <summary>
            /// Enum DATADELIVERYSTARTED for value: DATA_DELIVERY_STARTED
            /// </summary>
            DATADELIVERYSTARTED = 48,

            /// <summary>
            /// Enum DATADELIVERYMANUALENTRY for value: DATA_DELIVERY_MANUAL_ENTRY
            /// </summary>
            DATADELIVERYMANUALENTRY = 49,

            /// <summary>
            /// Enum DATADELIVERYFORWARDED for value: DATA_DELIVERY_FORWARDED
            /// </summary>
            DATADELIVERYFORWARDED = 50,

            /// <summary>
            /// Enum DATADELIVERYCANCELED for value: DATA_DELIVERY_CANCELED
            /// </summary>
            DATADELIVERYCANCELED = 51,

            /// <summary>
            /// Enum DATADELIVERYCONCLUDED for value: DATA_DELIVERY_CONCLUDED
            /// </summary>
            DATADELIVERYCONCLUDED = 52,

            /// <summary>
            /// Enum FDPGPROJECTASSIGNEECHANGE for value: FDPG_PROJECT_ASSIGNEE_CHANGE
            /// </summary>
            FDPGPROJECTASSIGNEECHANGE = 53
        }

        /// <summary>
        /// Returns a <see cref="TypeEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static TypeEnum TypeEnumFromString(string value)
        {
            if (value.Equals("PROPOSAL_LOCK_TRUE"))
                return TypeEnum.PROPOSALLOCKTRUE;

            if (value.Equals("PROPOSAL_LOCK_FALSE"))
                return TypeEnum.PROPOSALLOCKFALSE;

            if (value.Equals("PROPOSAL_CREATING"))
                return TypeEnum.PROPOSALCREATING;

            if (value.Equals("PROPOSAL_FDPG_CHECK"))
                return TypeEnum.PROPOSALFDPGCHECK;

            if (value.Equals("PROPOSAL_REWORK"))
                return TypeEnum.PROPOSALREWORK;

            if (value.Equals("PROPOSAL_REJECT"))
                return TypeEnum.PROPOSALREJECT;

            if (value.Equals("PROPOSAL_LOCATION_CHECK"))
                return TypeEnum.PROPOSALLOCATIONCHECK;

            if (value.Equals("PROPOSAL_CONTRACTING"))
                return TypeEnum.PROPOSALCONTRACTING;

            if (value.Equals("PROPOSAL_DATA_DELIVERY"))
                return TypeEnum.PROPOSALDATADELIVERY;

            if (value.Equals("PROPOSAL_DATA_CORRUPT"))
                return TypeEnum.PROPOSALDATACORRUPT;

            if (value.Equals("PROPOSAL_DATA_RESEARCH"))
                return TypeEnum.PROPOSALDATARESEARCH;

            if (value.Equals("PROPOSAL_FINISHED"))
                return TypeEnum.PROPOSALFINISHED;

            if (value.Equals("PROPOSAL_READY_TO_ARCHIVE"))
                return TypeEnum.PROPOSALREADYTOARCHIVE;

            if (value.Equals("PROPOSAL_ARCHIVED"))
                return TypeEnum.PROPOSALARCHIVED;

            if (value.Equals("DIZ_VOTE_ACCEPT"))
                return TypeEnum.DIZVOTEACCEPT;

            if (value.Equals("DIZ_VOTE_DECLINE"))
                return TypeEnum.DIZVOTEDECLINE;

            if (value.Equals("DIZ_ACCEPT_WITH_CONDITIONS"))
                return TypeEnum.DIZACCEPTWITHCONDITIONS;

            if (value.Equals("DIZ_ACCEPT_WITHOUT_CONDITIONS"))
                return TypeEnum.DIZACCEPTWITHOUTCONDITIONS;

            if (value.Equals("DIZ_DECLINE_ON_CONDITIONS"))
                return TypeEnum.DIZDECLINEONCONDITIONS;

            if (value.Equals("UAC_VOTE_ACCEPT"))
                return TypeEnum.UACVOTEACCEPT;

            if (value.Equals("UAC_VOTE_CONDITIONAL_ACCEPT"))
                return TypeEnum.UACVOTECONDITIONALACCEPT;

            if (value.Equals("UAC_VOTE_DECLINE"))
                return TypeEnum.UACVOTEDECLINE;

            if (value.Equals("UAC_CONDITION_ACCEPT"))
                return TypeEnum.UACCONDITIONACCEPT;

            if (value.Equals("UAC_CONDITION_DECLINE"))
                return TypeEnum.UACCONDITIONDECLINE;

            if (value.Equals("FDPG_APPROVED_LOCATION_REMOVED"))
                return TypeEnum.FDPGAPPROVEDLOCATIONREMOVED;

            if (value.Equals("FDPG_LOCATION_VOTE_REVERTED"))
                return TypeEnum.FDPGLOCATIONVOTEREVERTED;

            if (value.Equals("CONTRACT_RESEARCHER_APPROVED"))
                return TypeEnum.CONTRACTRESEARCHERAPPROVED;

            if (value.Equals("CONTRACT_RESEARCHER_REJECTED"))
                return TypeEnum.CONTRACTRESEARCHERREJECTED;

            if (value.Equals("CONTRACT_LOCATION_APPROVED"))
                return TypeEnum.CONTRACTLOCATIONAPPROVED;

            if (value.Equals("CONTRACT_LOCATION_REJECTED"))
                return TypeEnum.CONTRACTLOCATIONREJECTED;

            if (value.Equals("CONTRACT_SYSTEM_REJECTED"))
                return TypeEnum.CONTRACTSYSTEMREJECTED;

            if (value.Equals("CONTRACT_UPDATED"))
                return TypeEnum.CONTRACTUPDATED;

            if (value.Equals("PARTICIPANT_ADDED"))
                return TypeEnum.PARTICIPANTADDED;

            if (value.Equals("PARTICIPANT_REMOVED"))
                return TypeEnum.PARTICIPANTREMOVED;

            if (value.Equals("PARTICIPANT_UPDATED"))
                return TypeEnum.PARTICIPANTUPDATED;

            if (value.Equals("FDPG_DEADLINE_CHANGE"))
                return TypeEnum.FDPGDEADLINECHANGE;

            if (value.Equals("LOCATION_CHECK_DEADLINE_CHANGE"))
                return TypeEnum.LOCATIONCHECKDEADLINECHANGE;

            if (value.Equals("LOCATION_CONTRACTING_DEADLINE_CHANGE"))
                return TypeEnum.LOCATIONCONTRACTINGDEADLINECHANGE;

            if (value.Equals("EXPECT_DATA_DELIVERY_DEADLINE_CHANGE"))
                return TypeEnum.EXPECTDATADELIVERYDEADLINECHANGE;

            if (value.Equals("DATA_CORRUPTED_DEADLINE_CHANGE"))
                return TypeEnum.DATACORRUPTEDDEADLINECHANGE;

            if (value.Equals("FINISHED_PROJECT_DEADLINE_CHANGE"))
                return TypeEnum.FINISHEDPROJECTDEADLINECHANGE;

            if (value.Equals("PROPOSAL_PUBLISHED"))
                return TypeEnum.PROPOSALPUBLISHED;

            if (value.Equals("PROPOSAL_COPY_AS_INTERNAL_REGISTRATION"))
                return TypeEnum.PROPOSALCOPYASINTERNALREGISTRATION;

            if (value.Equals("CONTRACTING_SKIPPED"))
                return TypeEnum.CONTRACTINGSKIPPED;

            if (value.Equals("DMO_REQUEST"))
                return TypeEnum.DMOREQUEST;

            if (value.Equals("DMO_DENY"))
                return TypeEnum.DMODENY;

            if (value.Equals("DMO_ACCEPT"))
                return TypeEnum.DMOACCEPT;

            if (value.Equals("DATA_DELIVERY_STARTED"))
                return TypeEnum.DATADELIVERYSTARTED;

            if (value.Equals("DATA_DELIVERY_MANUAL_ENTRY"))
                return TypeEnum.DATADELIVERYMANUALENTRY;

            if (value.Equals("DATA_DELIVERY_FORWARDED"))
                return TypeEnum.DATADELIVERYFORWARDED;

            if (value.Equals("DATA_DELIVERY_CANCELED"))
                return TypeEnum.DATADELIVERYCANCELED;

            if (value.Equals("DATA_DELIVERY_CONCLUDED"))
                return TypeEnum.DATADELIVERYCONCLUDED;

            if (value.Equals("FDPG_PROJECT_ASSIGNEE_CHANGE"))
                return TypeEnum.FDPGPROJECTASSIGNEECHANGE;

            throw new NotImplementedException($"Could not convert value to type TypeEnum: '{value}'");
        }

        /// <summary>
        /// Returns a <see cref="TypeEnum"/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static TypeEnum? TypeEnumFromStringOrDefault(string value)
        {
            if (value.Equals("PROPOSAL_LOCK_TRUE"))
                return TypeEnum.PROPOSALLOCKTRUE;

            if (value.Equals("PROPOSAL_LOCK_FALSE"))
                return TypeEnum.PROPOSALLOCKFALSE;

            if (value.Equals("PROPOSAL_CREATING"))
                return TypeEnum.PROPOSALCREATING;

            if (value.Equals("PROPOSAL_FDPG_CHECK"))
                return TypeEnum.PROPOSALFDPGCHECK;

            if (value.Equals("PROPOSAL_REWORK"))
                return TypeEnum.PROPOSALREWORK;

            if (value.Equals("PROPOSAL_REJECT"))
                return TypeEnum.PROPOSALREJECT;

            if (value.Equals("PROPOSAL_LOCATION_CHECK"))
                return TypeEnum.PROPOSALLOCATIONCHECK;

            if (value.Equals("PROPOSAL_CONTRACTING"))
                return TypeEnum.PROPOSALCONTRACTING;

            if (value.Equals("PROPOSAL_DATA_DELIVERY"))
                return TypeEnum.PROPOSALDATADELIVERY;

            if (value.Equals("PROPOSAL_DATA_CORRUPT"))
                return TypeEnum.PROPOSALDATACORRUPT;

            if (value.Equals("PROPOSAL_DATA_RESEARCH"))
                return TypeEnum.PROPOSALDATARESEARCH;

            if (value.Equals("PROPOSAL_FINISHED"))
                return TypeEnum.PROPOSALFINISHED;

            if (value.Equals("PROPOSAL_READY_TO_ARCHIVE"))
                return TypeEnum.PROPOSALREADYTOARCHIVE;

            if (value.Equals("PROPOSAL_ARCHIVED"))
                return TypeEnum.PROPOSALARCHIVED;

            if (value.Equals("DIZ_VOTE_ACCEPT"))
                return TypeEnum.DIZVOTEACCEPT;

            if (value.Equals("DIZ_VOTE_DECLINE"))
                return TypeEnum.DIZVOTEDECLINE;

            if (value.Equals("DIZ_ACCEPT_WITH_CONDITIONS"))
                return TypeEnum.DIZACCEPTWITHCONDITIONS;

            if (value.Equals("DIZ_ACCEPT_WITHOUT_CONDITIONS"))
                return TypeEnum.DIZACCEPTWITHOUTCONDITIONS;

            if (value.Equals("DIZ_DECLINE_ON_CONDITIONS"))
                return TypeEnum.DIZDECLINEONCONDITIONS;

            if (value.Equals("UAC_VOTE_ACCEPT"))
                return TypeEnum.UACVOTEACCEPT;

            if (value.Equals("UAC_VOTE_CONDITIONAL_ACCEPT"))
                return TypeEnum.UACVOTECONDITIONALACCEPT;

            if (value.Equals("UAC_VOTE_DECLINE"))
                return TypeEnum.UACVOTEDECLINE;

            if (value.Equals("UAC_CONDITION_ACCEPT"))
                return TypeEnum.UACCONDITIONACCEPT;

            if (value.Equals("UAC_CONDITION_DECLINE"))
                return TypeEnum.UACCONDITIONDECLINE;

            if (value.Equals("FDPG_APPROVED_LOCATION_REMOVED"))
                return TypeEnum.FDPGAPPROVEDLOCATIONREMOVED;

            if (value.Equals("FDPG_LOCATION_VOTE_REVERTED"))
                return TypeEnum.FDPGLOCATIONVOTEREVERTED;

            if (value.Equals("CONTRACT_RESEARCHER_APPROVED"))
                return TypeEnum.CONTRACTRESEARCHERAPPROVED;

            if (value.Equals("CONTRACT_RESEARCHER_REJECTED"))
                return TypeEnum.CONTRACTRESEARCHERREJECTED;

            if (value.Equals("CONTRACT_LOCATION_APPROVED"))
                return TypeEnum.CONTRACTLOCATIONAPPROVED;

            if (value.Equals("CONTRACT_LOCATION_REJECTED"))
                return TypeEnum.CONTRACTLOCATIONREJECTED;

            if (value.Equals("CONTRACT_SYSTEM_REJECTED"))
                return TypeEnum.CONTRACTSYSTEMREJECTED;

            if (value.Equals("CONTRACT_UPDATED"))
                return TypeEnum.CONTRACTUPDATED;

            if (value.Equals("PARTICIPANT_ADDED"))
                return TypeEnum.PARTICIPANTADDED;

            if (value.Equals("PARTICIPANT_REMOVED"))
                return TypeEnum.PARTICIPANTREMOVED;

            if (value.Equals("PARTICIPANT_UPDATED"))
                return TypeEnum.PARTICIPANTUPDATED;

            if (value.Equals("FDPG_DEADLINE_CHANGE"))
                return TypeEnum.FDPGDEADLINECHANGE;

            if (value.Equals("LOCATION_CHECK_DEADLINE_CHANGE"))
                return TypeEnum.LOCATIONCHECKDEADLINECHANGE;

            if (value.Equals("LOCATION_CONTRACTING_DEADLINE_CHANGE"))
                return TypeEnum.LOCATIONCONTRACTINGDEADLINECHANGE;

            if (value.Equals("EXPECT_DATA_DELIVERY_DEADLINE_CHANGE"))
                return TypeEnum.EXPECTDATADELIVERYDEADLINECHANGE;

            if (value.Equals("DATA_CORRUPTED_DEADLINE_CHANGE"))
                return TypeEnum.DATACORRUPTEDDEADLINECHANGE;

            if (value.Equals("FINISHED_PROJECT_DEADLINE_CHANGE"))
                return TypeEnum.FINISHEDPROJECTDEADLINECHANGE;

            if (value.Equals("PROPOSAL_PUBLISHED"))
                return TypeEnum.PROPOSALPUBLISHED;

            if (value.Equals("PROPOSAL_COPY_AS_INTERNAL_REGISTRATION"))
                return TypeEnum.PROPOSALCOPYASINTERNALREGISTRATION;

            if (value.Equals("CONTRACTING_SKIPPED"))
                return TypeEnum.CONTRACTINGSKIPPED;

            if (value.Equals("DMO_REQUEST"))
                return TypeEnum.DMOREQUEST;

            if (value.Equals("DMO_DENY"))
                return TypeEnum.DMODENY;

            if (value.Equals("DMO_ACCEPT"))
                return TypeEnum.DMOACCEPT;

            if (value.Equals("DATA_DELIVERY_STARTED"))
                return TypeEnum.DATADELIVERYSTARTED;

            if (value.Equals("DATA_DELIVERY_MANUAL_ENTRY"))
                return TypeEnum.DATADELIVERYMANUALENTRY;

            if (value.Equals("DATA_DELIVERY_FORWARDED"))
                return TypeEnum.DATADELIVERYFORWARDED;

            if (value.Equals("DATA_DELIVERY_CANCELED"))
                return TypeEnum.DATADELIVERYCANCELED;

            if (value.Equals("DATA_DELIVERY_CONCLUDED"))
                return TypeEnum.DATADELIVERYCONCLUDED;

            if (value.Equals("FDPG_PROJECT_ASSIGNEE_CHANGE"))
                return TypeEnum.FDPGPROJECTASSIGNEECHANGE;

            return null;
        }

        /// <summary>
        /// Converts the <see cref="TypeEnum"/> to the json value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string TypeEnumToJsonValue(TypeEnum value)
        {
            if (value == TypeEnum.PROPOSALLOCKTRUE)
                return "PROPOSAL_LOCK_TRUE";

            if (value == TypeEnum.PROPOSALLOCKFALSE)
                return "PROPOSAL_LOCK_FALSE";

            if (value == TypeEnum.PROPOSALCREATING)
                return "PROPOSAL_CREATING";

            if (value == TypeEnum.PROPOSALFDPGCHECK)
                return "PROPOSAL_FDPG_CHECK";

            if (value == TypeEnum.PROPOSALREWORK)
                return "PROPOSAL_REWORK";

            if (value == TypeEnum.PROPOSALREJECT)
                return "PROPOSAL_REJECT";

            if (value == TypeEnum.PROPOSALLOCATIONCHECK)
                return "PROPOSAL_LOCATION_CHECK";

            if (value == TypeEnum.PROPOSALCONTRACTING)
                return "PROPOSAL_CONTRACTING";

            if (value == TypeEnum.PROPOSALDATADELIVERY)
                return "PROPOSAL_DATA_DELIVERY";

            if (value == TypeEnum.PROPOSALDATACORRUPT)
                return "PROPOSAL_DATA_CORRUPT";

            if (value == TypeEnum.PROPOSALDATARESEARCH)
                return "PROPOSAL_DATA_RESEARCH";

            if (value == TypeEnum.PROPOSALFINISHED)
                return "PROPOSAL_FINISHED";

            if (value == TypeEnum.PROPOSALREADYTOARCHIVE)
                return "PROPOSAL_READY_TO_ARCHIVE";

            if (value == TypeEnum.PROPOSALARCHIVED)
                return "PROPOSAL_ARCHIVED";

            if (value == TypeEnum.DIZVOTEACCEPT)
                return "DIZ_VOTE_ACCEPT";

            if (value == TypeEnum.DIZVOTEDECLINE)
                return "DIZ_VOTE_DECLINE";

            if (value == TypeEnum.DIZACCEPTWITHCONDITIONS)
                return "DIZ_ACCEPT_WITH_CONDITIONS";

            if (value == TypeEnum.DIZACCEPTWITHOUTCONDITIONS)
                return "DIZ_ACCEPT_WITHOUT_CONDITIONS";

            if (value == TypeEnum.DIZDECLINEONCONDITIONS)
                return "DIZ_DECLINE_ON_CONDITIONS";

            if (value == TypeEnum.UACVOTEACCEPT)
                return "UAC_VOTE_ACCEPT";

            if (value == TypeEnum.UACVOTECONDITIONALACCEPT)
                return "UAC_VOTE_CONDITIONAL_ACCEPT";

            if (value == TypeEnum.UACVOTEDECLINE)
                return "UAC_VOTE_DECLINE";

            if (value == TypeEnum.UACCONDITIONACCEPT)
                return "UAC_CONDITION_ACCEPT";

            if (value == TypeEnum.UACCONDITIONDECLINE)
                return "UAC_CONDITION_DECLINE";

            if (value == TypeEnum.FDPGAPPROVEDLOCATIONREMOVED)
                return "FDPG_APPROVED_LOCATION_REMOVED";

            if (value == TypeEnum.FDPGLOCATIONVOTEREVERTED)
                return "FDPG_LOCATION_VOTE_REVERTED";

            if (value == TypeEnum.CONTRACTRESEARCHERAPPROVED)
                return "CONTRACT_RESEARCHER_APPROVED";

            if (value == TypeEnum.CONTRACTRESEARCHERREJECTED)
                return "CONTRACT_RESEARCHER_REJECTED";

            if (value == TypeEnum.CONTRACTLOCATIONAPPROVED)
                return "CONTRACT_LOCATION_APPROVED";

            if (value == TypeEnum.CONTRACTLOCATIONREJECTED)
                return "CONTRACT_LOCATION_REJECTED";

            if (value == TypeEnum.CONTRACTSYSTEMREJECTED)
                return "CONTRACT_SYSTEM_REJECTED";

            if (value == TypeEnum.CONTRACTUPDATED)
                return "CONTRACT_UPDATED";

            if (value == TypeEnum.PARTICIPANTADDED)
                return "PARTICIPANT_ADDED";

            if (value == TypeEnum.PARTICIPANTREMOVED)
                return "PARTICIPANT_REMOVED";

            if (value == TypeEnum.PARTICIPANTUPDATED)
                return "PARTICIPANT_UPDATED";

            if (value == TypeEnum.FDPGDEADLINECHANGE)
                return "FDPG_DEADLINE_CHANGE";

            if (value == TypeEnum.LOCATIONCHECKDEADLINECHANGE)
                return "LOCATION_CHECK_DEADLINE_CHANGE";

            if (value == TypeEnum.LOCATIONCONTRACTINGDEADLINECHANGE)
                return "LOCATION_CONTRACTING_DEADLINE_CHANGE";

            if (value == TypeEnum.EXPECTDATADELIVERYDEADLINECHANGE)
                return "EXPECT_DATA_DELIVERY_DEADLINE_CHANGE";

            if (value == TypeEnum.DATACORRUPTEDDEADLINECHANGE)
                return "DATA_CORRUPTED_DEADLINE_CHANGE";

            if (value == TypeEnum.FINISHEDPROJECTDEADLINECHANGE)
                return "FINISHED_PROJECT_DEADLINE_CHANGE";

            if (value == TypeEnum.PROPOSALPUBLISHED)
                return "PROPOSAL_PUBLISHED";

            if (value == TypeEnum.PROPOSALCOPYASINTERNALREGISTRATION)
                return "PROPOSAL_COPY_AS_INTERNAL_REGISTRATION";

            if (value == TypeEnum.CONTRACTINGSKIPPED)
                return "CONTRACTING_SKIPPED";

            if (value == TypeEnum.DMOREQUEST)
                return "DMO_REQUEST";

            if (value == TypeEnum.DMODENY)
                return "DMO_DENY";

            if (value == TypeEnum.DMOACCEPT)
                return "DMO_ACCEPT";

            if (value == TypeEnum.DATADELIVERYSTARTED)
                return "DATA_DELIVERY_STARTED";

            if (value == TypeEnum.DATADELIVERYMANUALENTRY)
                return "DATA_DELIVERY_MANUAL_ENTRY";

            if (value == TypeEnum.DATADELIVERYFORWARDED)
                return "DATA_DELIVERY_FORWARDED";

            if (value == TypeEnum.DATADELIVERYCANCELED)
                return "DATA_DELIVERY_CANCELED";

            if (value == TypeEnum.DATADELIVERYCONCLUDED)
                return "DATA_DELIVERY_CONCLUDED";

            if (value == TypeEnum.FDPGPROJECTASSIGNEECHANGE)
                return "FDPG_PROJECT_ASSIGNEE_CHANGE";

            throw new NotImplementedException($"Value could not be handled: '{value}'");
        }

        /// <summary>
        /// Type as sent by the API. Read as text, so a type that is newer than this DTO does not break the
        /// deserialization of the whole proposal; see <see cref="Type"/>.
        /// </summary>
        [JsonPropertyName("type")]
        public string? TypeValue { get; set; }

        /// <summary>
        /// Type of the event, <c>null</c> if the API sent a type this DTO does not know yet.
        /// </summary>
        [JsonIgnore]
        public TypeEnum? Type => TypeValue is null ? null : TypeEnumFromStringOrDefault(TypeValue);

        /// <summary>
        /// Gets or Sets ProposalVersion
        /// </summary>
        [JsonPropertyName("proposalVersion")]
        public ModelVersion ProposalVersion { get; set; }

        /// <summary>
        /// Gets or Sets CreatedAt
        /// </summary>
        [JsonPropertyName("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }

        /// <summary>
        /// Gets or Sets Location
        /// </summary>
        [JsonPropertyName("location")]
        public string Location { get; set; }

        /// <summary>
        /// Gets or Sets Data
        /// </summary>
        [JsonPropertyName("data")]
        public Object Data { get; set; }
    }
}