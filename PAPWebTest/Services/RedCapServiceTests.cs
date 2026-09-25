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
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Moq.Protected;
using PAP.Web.Models.ExtDataService;
using PAP.Web.Models.RedCap;
using PAP.Web.Services.ExternalDataService;
using PAP.Web.Services.RedCap;
using PAP.Web.Shared.Projects;
using System.Net;

namespace PAP.Web.Test.Services
{
    public class RedCapServiceTests
    {
        private readonly ServiceProvider _provider;

        public RedCapServiceTests()
        {
            // 1. Test-Daten für ExternalServices bereitstellen
            var inMemorySettings = new Dictionary<string, string?>
            {
                ["ExternalServices:GitLab:BaseUrl"] = "https://gitlab.example.com/api/v4",
                ["ExternalServices:GitLab:AccessToken"] = "fake-token",
                ["ExternalServices:GitLab:PathSegment"] = "projects",
                ["ExternalServices:GitLab:TemplateFilePath"] = ".gitlab/.issue_templates/master.md",
                ["ExternalServices:GitLab:NameSpace:ProjectId"] = "3575",
                ["ExternalServices:GitLab:NameSpace:Name"] = "biobank",

                ["ExternalServices:Redcap:BaseUrl"] = "https://redcap.example.com/api",
                ["ExternalServices:Redcap:AccessToken"] = "redcap-token",
                ["Hashing:Salt"] = "q9vL8F3GZJ4h7tVnP2aK8Xr6H0dQy5tJ3bNwC6v+e8U="
            };

            IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

            var services = new ServiceCollection();

            // Options registrieren
            services.Configure<Dictionary<string, ExternalDataServiceOptions>>(
                configuration.GetSection("ExternalServices"));

            services.AddSingleton<IConfiguration>(configuration);

            // Mock HttpMessageHandler, damit kein echter HTTP-Call rausgeht
            var handlerMock = new Mock<HttpMessageHandler>();
            handlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("[{\"title\":\"Testprojekt 2025-09-12 14:28:06\",\"akronym\":\"akro20zeichen1\",\"short_desc\":\"Kurzbeschreibung\",\"desc\":\"Beschreibung, wenn mehr als 255 Zeichen\",\"doc_upload\":\"API-Best-Practices-and-Guide-1.docx\",\"doc_upload2\":\"\",\"doc_upload3\":\"\",\"begin_date\":\"\",\"end_date\":\"\",\"contact_pi_email\":\"pi@charite.de\",\"contact_pi\":\"Dr. Pia Mustermann\",\"contact_pi_ad\":\"pimu\",\"contact_pi_ad_dn\":\"\",\"org\":\"999\",\"org_other\":\"Charité - Universitätsmedizin Berlin\",\"contact_email\":\"mario@charite.de\",\"contact\":\"\",\"contact_ad\":\"domhardm\",\"contact_ad_dn\":\"\",\"contact2_email\":\"\",\"contact2\":\"\",\"contact2_ad\":\"\",\"contact2_ad_dn\":\"\",\"contact3_email\":\"\",\"contact3\":\"\",\"contact3_ad\":\"\",\"contact3_ad_dn\":\"\",\"contact4_email\":\"\",\"contact4\":\"\",\"contact4_ad\":\"\",\"contact4_ad_dn\":\"\",\"contact5_email\":\"\",\"contact5\":\"\",\"contact5_ad\":\"\",\"contact5_ad_dn\":\"\",\"legal_basis___research\":\"0\",\"legal_basis___care\":\"0\",\"legal_basis___qa\":\"0\",\"legal_basis___infection_protection\":\"0\",\"legal_basis___other\":\"1\",\"legal_basis_other\":\"other -> Forschung\",\"legal_basis_research\":\"\",\"ethics_clearance\":\"no\",\"ethics_clearance_no\":\"\",\"ethics_clearance_upload\":\"\",\"ethics_clearance_upload2\":\"\",\"ethics_clearance_no_need\":\"Nicht benötigt, da keine Patientendaten\",\"privacy_clearance\":\"no\",\"privacy_clearance_cto_code\":\"CTO\",\"privacy_clearance_no_need\":\"Nicht benötigt, da keine Patientendaten\",\"pseudo_type\":\"0\",\"pseudo_no_need\":\"Keine Pseudonymisierung notwendig\",\"financing___third_party_funding\":\"0\",\"financing___clinical_funding\":\"0\",\"financing___other\":\"1\",\"financing___na\":\"0\",\"financing_other\":\"other -> Andere Finanzierung\",\"scope___local\":\"0\",\"scope___regional\":\"0\",\"scope___national\":\"0\",\"scope___european\":\"0\",\"scope___international\":\"0\",\"scope___other\":\"1\",\"scope_other\":\"other -> international\",\"hdp_involvement___data_provision\":\"0\",\"hdp_involvement___implementation\":\"0\",\"hdp_involvement___infrastructure\":\"0\",\"hdp_involvement___service\":\"0\",\"hdp_involvement___other\":\"0\",\"hdp_involvement_other\":\"\",\"type___audit\":\"0\",\"type___qm\":\"0\",\"type___cdss\":\"0\",\"type___research_project\":\"0\",\"type___funding_programme\":\"0\",\"type___infrastructure\":\"0\",\"type___patient_recruitment\":\"0\",\"type___poc\":\"0\",\"type___service\":\"0\",\"type___study\":\"0\",\"type___collaborative_research\":\"0\",\"type___care_research\":\"0\",\"type___other\":\"1\",\"type_other\":\"other -> Forschungsprojekt\",\"status\":\"\",\"stataus_other\":\"\",\"stataus_other_2\":\"\",\"data_categories___1\":\"0\",\"data_categories___2\":\"0\",\"data_categories___3\":\"0\",\"data_categories___4\":\"0\",\"data_categories___5\":\"0\",\"data_categories___6\":\"0\",\"data_categories___7\":\"0\",\"data_categories___8\":\"0\",\"data_categories___9\":\"0\",\"data_categories___17\":\"0\",\"data_categories___10\":\"0\",\"data_categories___11\":\"0\",\"data_categories___12\":\"0\",\"data_categories___13\":\"0\",\"data_categories___14\":\"0\",\"data_categories___15\":\"0\",\"data_categories___16\":\"0\",\"data_categories___18\":\"0\",\"data_categories___999\":\"1\",\"data_categories_other\":\"other -> Diagnosen\",\"hpc_needed\":\"0\",\"hpc_ressources___2\":\"0\",\"hpc_ressources___3\":\"0\",\"hpc_ressources___4\":\"0\",\"hpc_ressources___999\":\"0\",\"hpc_ressources_other\":\"\",\"neues_projekt_complete\":\"2\",\"wf_akronym\":\"akro20zeichen1\",\"wf_wiki_id\":\"\",\"wf_project_status\":\"\",\"wf_project_notes\":\"\",\"wf_wiki_sync_yn\":\"\",\"wf_wiki_sync_log\":\"\",\"wf_gitlab_sync_yn\":\"\",\"wf_gitlab_sync_done_yn\":\"\",\"wf_gitlab_sync_log\":\"\",\"wf_gitlab_sync_link\":\"\",\"wf_gitlab_issue_tpl\":\"\",\"wf_hdl_onboarding_yn\":\"\",\"wf_hdl_onboarding_log\":\"\",\"wf_hdl_onboarding_link\":\"\",\"wf_hdl_onboarding_usr_link\":\"\",\"wf_hdl_onboarding_tpl\":\"\",\"wf_hdl_onboarding_usr_tpl\":\"\",\"workflow_complete\":\"0\"}]")
                });

            var httpClient = new HttpClient(handlerMock.Object);

            services.AddSingleton<HttpClient>(httpClient);

            // Logging
            services.AddLogging();

            // Deinen Service registrieren
            services.AddScoped<IExternalService<ProjectRecord, ProjectRecord, ProjectRecord>, RedCapService>();

            services.AddSingleton<IntHasher>();

            _provider = services.BuildServiceProvider();
        }

        [Fact]
        public void CreateIntHash_ShouldReturnValueNotNull()
        {
            var projectId = 41;
            var intHasher = _provider.GetRequiredService<IntHasher>();

            var result1 = intHasher.HashInt(projectId);

            Assert.NotNull(result1);
        }

        [Fact(Skip = "no test")]
        public async Task GetProjectAsync_ShouldReturnProject_WhenApiReturnsOk()
        {
            // Arrange
            var service = _provider.GetRequiredService<IExternalService<ProjectRecord, ProjectRecord, ProjectRecord>>();

            string pUrl = service.GetProjectUrl("123");
            string pApiUrl = service.GetProjectApiUrl("123");

            // Act
            var project = await service.GetProjectAsync("123");

            // Assert
            Assert.NotNull(pUrl);
            Assert.NotNull(pApiUrl);

            Assert.NotNull(project);
            Assert.Equal("akro20zeichen1", project?.akronym);
        }
    }
}