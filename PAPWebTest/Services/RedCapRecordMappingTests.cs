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

using Microsoft.Extensions.Configuration;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Models.Profiles;
using PAP.Web.Models.RedCap;
using PAP.Web.Shared.Projects;

namespace PAP.Web.Test.Services
{
    /// <summary>
    /// Mapping of an approved data request to the REDCap record, offline instead of creating a record in REDCap.
    /// </summary>
    public class RedCapRecordMappingTests
    {
        private static readonly IntHasher Hasher = new(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Hashing:Salt"] = "JkYsYRxMREr+xt3Wm4PH3ulQxUnY/y4c7R38Jx9pC2w=" })
            .Build());

        private static Person NewPerson(string first, string email, PrincipalType type = PrincipalType.User) =>
            new(Guid.NewGuid().ToString(), email) { FirstName = first, LastName = "Test", PrincipalType = type };

        private static DataRequest NewRequest(Project project) =>
            new() { Project = project, DataDescription = "Requested data", HpcRequired = true };

        private static ProjectRecord Map(DataRequest request) =>
            new DataRequestToProjectRecordConverter(new IntHashResolver(Hasher)).Convert(request, null!, null!);

        [Fact]
        public void HumanRequester_IsContactAndPrincipalInvestigator()
        {
            var project = new Project
            {
                ID = 41, Name = "Study", PetName = "study-2026", Description = "Short description",
                Requester = NewPerson("Requester", "requester@example.org"), RequesterIsPI = true, CentrumOther = "Centre"
            };

            var record = Map(NewRequest(project));

            Assert.Equal(Hasher.HashInt(41), record.record_id);
            Assert.Equal("Study", record.title);
            Assert.Equal("study-2026", record.akronym);
            Assert.Equal("Short description", record.short_desc);
            Assert.Equal("", record.desc);
            Assert.Equal("requester@example.org", record.contact_email);
            Assert.Equal("requester@example.org", record.contact_pi_email);
            Assert.Equal("Requester Test", record.contact_pi);
            Assert.Equal("Centre", record.org_other);
            Assert.Equal("1", record.hpc_needed);
            Assert.Equal("no", record.ethics_clearance);
            Assert.EndsWith("Datenbeschreibung:\nRequested data", record.data_categories_other);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public void WithoutOrganisation_SendsThePlaceholder(string? centrumOther)
        {
            var project = new Project
            {
                ID = 43, Name = "Study", PetName = "noorg-2026", Description = "Short description",
                Requester = NewPerson("Requester", "requester@example.org"), RequesterIsPI = true, CentrumOther = centrumOther
            };

            Assert.Equal("Keine Einrichtung angegeben", Map(NewRequest(project)).org_other);
        }

        [Fact]
        public void LongDescription_MovesToTheDescriptionField()
        {
            var description = new string('x', 256);
            var project = new Project
            {
                ID = 42, Name = new string('n', 300), PetName = "long-2026", Description = description,
                Requester = NewPerson("Requester", "requester@example.org"), Superior = "Principal", SuperiorEmail = "pi@example.org"
            };

            var record = Map(NewRequest(project));

            Assert.Equal(255, record.title.Length);
            Assert.Equal("Siehe Beschreibung!", record.short_desc);
            Assert.Equal(description, record.desc);
            Assert.Equal("pi@example.org", record.contact_pi_email);
            Assert.Equal("Principal", record.contact_pi);
        }

        [Fact]
        public void ServicePrincipalRequester_UsesTheAssignedCoordinatorsAsContacts()
        {
            var project = new Project
            {
                ID = 43, Name = "Imported", PetName = "imported-2026", Description = "Siehe Anlage Projektantrag",
                Requester = NewPerson("Import", "import@example.org", PrincipalType.ServicePrincipal),
                PrimaryCoordinator = NewPerson("First", "first@example.org"),
                SecondaryCoordinator = NewPerson("Second", "second@example.org")
            };

            var record = Map(NewRequest(project));

            // the placeholder text of the interface is not a description
            Assert.Equal(string.Empty, record.short_desc);
            Assert.Equal("first@example.org", record.contact_email);
            Assert.Equal("first@example.org", record.contact_pi_email);
            Assert.Equal("second@example.org", record.contact2_email);
            Assert.Equal("Second Test", record.contact2);
        }
    }
}
