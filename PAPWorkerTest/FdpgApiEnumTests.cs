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

using System.Text.Json;
using PAPIntegration.Dtos;
using PAPIntegration.Serialization;
using PAPWorker.Services;

namespace PAPWorker.Test
{
    /// <summary>Enum values of the FDPG API (swagger) that were added after the DTOs were generated.</summary>
    public class FdpgApiEnumTests
    {
        // same options as PAPWorker/Program.cs
        private static readonly JsonSerializerOptions Options = CreateOptions();

        private static JsonSerializerOptions CreateOptions()
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            options.Converters.Add(new DtoEnumConverterFactory());
            options.Converters.Add(new DtoDecimalConverterFactory());
            return options;
        }

        private static T Read<T>(string json) => JsonSerializer.Deserialize<T>(json, Options)!;

        [Theory]
        [InlineData("DATA_DELIVERY_STARTED", HistoryEventGetDto.TypeEnum.DATADELIVERYSTARTED)]
        [InlineData("DATA_DELIVERY_MANUAL_ENTRY", HistoryEventGetDto.TypeEnum.DATADELIVERYMANUALENTRY)]
        [InlineData("FDPG_PROJECT_ASSIGNEE_CHANGE", HistoryEventGetDto.TypeEnum.FDPGPROJECTASSIGNEECHANGE)]
        [InlineData("PROPOSAL_LOCK_TRUE", HistoryEventGetDto.TypeEnum.PROPOSALLOCKTRUE)]
        public void HistoryEvent_ReadsKnownTypes(string value, HistoryEventGetDto.TypeEnum expected) =>
            Assert.Equal(expected, Read<HistoryEventGetDto>($$"""{"type":"{{value}}"}""").Type);

        [Fact]
        public void UnknownHistoryEvent_DoesNotBreakTheProposal_AndIsRemoved()
        {
            var details = Read<ProposalDetailsDto>("""
                {"history":[{"type":"DATA_DELIVERY_STARTED"},{"type":"SOMETHING_NEW"},{"type":null},{"type":"SOMETHING_NEW"}]}
                """);

            var removed = ProposalService.RemoveUnknownHistoryEvents(details);

            Assert.Equal(["SOMETHING_NEW", "(null)", "SOMETHING_NEW"], removed);
            Assert.Equal(HistoryEventGetDto.TypeEnum.DATADELIVERYSTARTED, Assert.Single(details.History).Type);
        }

        [Theory]
        [InlineData("READY_TO_PUBLISH", ProposalDto.StatusEnum.READYTOPUBLISH)]
        [InlineData("PUBLISHED", ProposalDto.StatusEnum.PUBLISHED)]
        public void ProposalStatus_ReadsNewValues(string value, ProposalDto.StatusEnum expected) =>
            Assert.Equal(expected, ProposalDto.StatusEnumFromString(value));

        [Fact]
        public void OwnerRole_ReadsDataManagementOffice()
        {
            Assert.Equal(Owner.RoleEnum.DataManagementOffice, Owner.RoleEnumFromString("DataManagementOffice"));
            Assert.Equal(OwnerDto.RoleEnum.DataManagementOffice, OwnerDto.RoleEnumFromString("DataManagementOffice"));
        }

        [Fact]
        public void Mimetype_ReadsAndWritesGif()
        {
            Assert.Equal(UploadGetDto.MimetypeEnum.ImageGif, UploadGetDto.MimetypeEnumFromString("image/gif"));
            Assert.Equal("image/gif", UploadGetDto.MimetypeEnumToJsonValue(UploadGetDto.MimetypeEnum.ImageGif));
        }

        [Fact]
        public void EveryEnumValue_RoundTrips()
        {
            foreach (var v in Enum.GetValues<HistoryEventGetDto.TypeEnum>())
                Assert.Equal(v, HistoryEventGetDto.TypeEnumFromString(HistoryEventGetDto.TypeEnumToJsonValue(v)));
            foreach (var v in Enum.GetValues<ProposalDto.StatusEnum>())
                Assert.Equal(v, ProposalDto.StatusEnumFromString(ProposalDto.StatusEnumToJsonValue(v)));
            foreach (var v in Enum.GetValues<Owner.RoleEnum>())
                Assert.Equal(v, Owner.RoleEnumFromString(Owner.RoleEnumToJsonValue(v)));
            foreach (var v in Enum.GetValues<OwnerDto.RoleEnum>())
                Assert.Equal(v, OwnerDto.RoleEnumFromString(OwnerDto.RoleEnumToJsonValue(v)));
            foreach (var v in Enum.GetValues<UploadGetDto.MimetypeEnum>())
                Assert.Equal(v, UploadGetDto.MimetypeEnumFromString(UploadGetDto.MimetypeEnumToJsonValue(v)));
        }
    }
}
