using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Web.Models.ExtDataService;
using PAP.Web.Models.RedCap;
using PAP.Web.Services.ExternalDataService;
using PAP.Web.Services.RedCap;
using PAP.Web.Shared.Projects;
using PAP.Web.Test.Shared;

namespace PAP.Web.Test.Services
{
    public class RedCapIntegrationTests : IClassFixture<TestDatabase>
    {
        private readonly IExternalService<ProjectRecord, ProjectRecord, ProjectRecord> _redcapService = default!;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly PAPContext _context;
        public RedCapIntegrationTests(TestDatabase dbFixture)
        {
            _context = dbFixture.Context;

            _configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.Test.json", optional: false)
                .AddEnvironmentVariables()
                .Build();

            var services = new ServiceCollection();

            // IConfiguration registrieren
            services.AddSingleton<IConfiguration>(_configuration);

            services.AddAutoMapper(_ => { },
                AppDomain.CurrentDomain.GetAssemblies()); // add mappings in whole assembly

            services.AddSingleton<IntHasher>();

            services.Configure<Dictionary<string, ExternalDataServiceOptions>>(
                _configuration.GetSection("ExternalServices"));

            services.AddHttpClient<IExternalService<ProjectRecord, ProjectRecord, ProjectRecord>, RedCapService>();
            services.AddLogging();

            _redcapService = services.BuildServiceProvider().GetRequiredService<IExternalService<ProjectRecord, ProjectRecord, ProjectRecord>>();
            _mapper = services.BuildServiceProvider().GetRequiredService<IMapper>();
        }

        [Fact]
        public async Task ConfigIsInitialised()
        {
            Assert.NotNull(_configuration);
            await Task.FromResult(true);
        }

        [Fact]
        public async Task DatabaseIsInitialised()
        {
            Assert.NotNull(_context);
            await Task.FromResult(true);
        }

        [Fact]
        public async Task GetProjectNotNull()
        {
            var project = await _context.Projects.FirstOrDefaultAsync();
            Assert.NotNull(project);
        }


        [Fact(Skip = "real test")]
        public async Task CanFetchRealProject()
        {
            var issue = await _redcapService.FindProjectAsync("784e9240155834852dff458a730cceb50229df32");
            Assert.NotNull(issue);
            Assert.False(string.IsNullOrEmpty(issue?.akronym));
        }

        [Fact(Skip = "real test")]
        public async Task CanFetchRealProjectUrl()
        {
            var link = _redcapService.GetProjectUrl("fe45c6af66ea7ffe93ce28a417d39135164bb66d5ff2d737670004b7ecf9f74c");

            Assert.NotNull(link);
            Assert.False(string.IsNullOrEmpty(link));
            await Task.FromResult(true);
        }

        [Fact(Skip = "real test")]
        //[Fact]
        public async Task CanMapAndCreateRealProject()
        {
            var project = await _context.Projects.FirstOrDefaultAsync();
            Assert.NotNull(project);

            // map project to record
            var model = _mapper.Map<ProjectRecord>(project.DataRequests.First());

            // create project in redcap
            var createdResult = await _redcapService.CreateProjectAsync(model);
            Assert.NotNull(createdResult);
            Assert.True(createdResult.Success);
        }

        [Fact(Skip = "real test")]
        public async Task CanCreateRealProject()
        {
            // 1. Datensatz anlegen
            var record = new ProjectRecord
            {
                record_id = "b33978a8a055426e85bb774f37cb5826",
                title = "Testprojekt 223445",
                akronym = "akro20zeichen1223445", // nur kleinbuchstaben und zahlen
                short_desc = "Kurzbeschreibung",
                desc = "Beschreibung, wenn mehr als 255 Zeichen",
                contact_pi_email = "pi@charite.de",
                contact_pi = "Dr. Pia Mustermann",
                contact_pi_ad = "pimu",
                org_other = "Charité - Universitätsmedizin Berlin",
                contact_email = "mario@charite.de",
                contact_ad = "domhardm",

                legal_basis_other = "other -> Forschung",
                ethics_clearance = "no",
                ethics_clearance_no_need = "Nicht benötigt, da keine Patientendaten",
                privacy_clearance = "no",
                privacy_clearance_cto_code = "CTO",
                privacy_clearance_no_need = "Nicht benötigt, da keine Patientendaten",
                pseudo_no_need = "Keine Pseudonymisierung notwendig",
                financing_other = "other -> Andere Finanzierung",
                scope_other = "other -> international",
                type_other = "other -> Forschungsprojekt",
                data_categories_other = "other -> Diagnosen",
                hpc_needed = "0"
            };

            var createdResult = await _redcapService.CreateProjectAsync(record);
            Assert.NotNull(createdResult);
            Assert.True(createdResult.Success);
            Assert.Equal("b33978a8a055426e85bb774f37cb5826", createdResult.ExternalId);
        }

        [Fact(Skip = "real test")]
        public async Task CanUploadFile()
        {
            var files = Directory.GetFiles(@"");

            if (files.Length <= 3)
            {
                for (int i = 1; i < files.Length + 1; i++)
                {

                    if (_redcapService is IExternalFileUploadService uploadService)
                    {
                        // leave a comment
                        var test = await uploadService.UploadFileAsync("6528cb7a0acd07d10f2622004d403d2011aaaf14f56c2b1b07c02c9a40fa7575",
                            $"doc_upload{(i > 1 ? i.ToString() : "")}", files[i - 1]);
                        Assert.True(test);
                    }
                    else
                    {
                        Assert.True(false);
                    }
                }
            }
            if (_redcapService is IExternalFileUploadService uploadService2)
            {
                // ethic votum
                var test = await uploadService2.UploadFileAsync("6528cb7a0acd07d10f2622004d403d2011aaaf14f56c2b1b07c02c9a40fa7575",
                    "ethics_clearance_upload2", files.Single(f => f.EndsWith("ethicsvote.txt")));
                Assert.True(test);
            }
        }
    }
}