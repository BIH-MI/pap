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
    /// UserProjectDto
    /// </summary>
    public class UserProjectDto
    {
        /// <summary>
        /// Gets or Sets GeneralProjectInformation
        /// </summary>
        [JsonPropertyName("generalProjectInformation")]
        public GeneralProjectInformationDto GeneralProjectInformation { get; set; } = new();

        /// <summary>
        /// Gets or Sets Feasibility
        /// </summary>
        [JsonPropertyName("feasibility")]
        public FeasibilityDto Feasibility { get; set; } = new();

        /// <summary>
        /// Gets or Sets ProjectDetails
        /// </summary>
        [JsonPropertyName("projectDetails")]
        public ProjectDetailsDto ProjectDetails { get; set; } = new();

        /// <summary>
        /// Gets or Sets EthicVote
        /// </summary>
        [JsonPropertyName("ethicVote")]
        public EthicVoteDto EthicVote { get; set; } = new();

        /// <summary>
        /// Gets or Sets ResourceAndRecontact
        /// </summary>
        [JsonPropertyName("resourceAndRecontact")]
        public ResourceAndRecontact ResourceAndRecontact { get; set; } = new();

        /// <summary>
        /// Gets or Sets PropertyRights
        /// </summary>
        [JsonPropertyName("propertyRights")]
        public PropertyRightsDto PropertyRights { get; set; } = new();

        /// <summary>
        /// Gets or Sets PlannedPublication
        /// </summary>
        [JsonPropertyName("plannedPublication")]
        public PlannedPublicationDto PlannedPublication { get; set; } = new();

        /// <summary>
        /// Gets or Sets Addressees
        /// </summary>
        [JsonPropertyName("addressees")]
        public AddresseesDto Addressees { get; set; } = new();

        /// <summary>
        /// Gets or Sets TypeOfUse
        /// </summary>
        [JsonPropertyName("typeOfUse")]
        public TypeOfUseDto TypeOfUse { get; set; } = new();

        /// <summary>
        /// Gets or Sets InformationOnRequestedBioSamples
        /// </summary>
        [JsonPropertyName("informationOnRequestedBioSamples")]
        public InformationOnRequestedBioSamples InformationOnRequestedBioSamples { get; set; } = new();

        /// <summary>
        /// Gets or Sets VariableSelection
        /// </summary>
        [JsonPropertyName("variableSelection")]
        public VariableSelectionDataDto VariableSelection { get; set; } = new();

        /// <summary>
        /// Gets or Sets SelectionOfCases
        /// </summary>
        [JsonPropertyName("selectionOfCases")]
        public SelectionOfCasesDto SelectionOfCases { get; set; } = new();

        /// <summary>
        /// Gets or Sets Cohorts
        /// </summary>
        [JsonPropertyName("cohorts")]
        public CohortDto Cohorts { get; set; } = new();
    }
}