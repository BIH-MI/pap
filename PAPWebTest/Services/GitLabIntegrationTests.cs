using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PAP.Web.Models.ExtDataService;
using PAP.Web.Models.GitLab;
using PAP.Web.Services.ExternalDataService;
using PAP.Web.Services.GitLab;

namespace PAP.Web.Test.Services
{
    public class GitLabIntegrationTests
    {
        private readonly IExternalService<ProjectTemplate, UpdateIssueModel, GitLabIssue> _gitLabService = default!;

        public GitLabIntegrationTests()
        {
            var basePath = AppContext.BaseDirectory;

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.Test.json", optional: false, reloadOnChange: false)
                .AddEnvironmentVariables()
                .Build();

            var services = new ServiceCollection();
            services.Configure<Dictionary<string, ExternalDataServiceOptions>>(
                configuration.GetSection("ExternalServices"));

            services.AddHttpClient<IExternalService<ProjectTemplate, UpdateIssueModel, GitLabIssue>, GitLabService>();
            services.AddLogging();

            _gitLabService = services.BuildServiceProvider().GetRequiredService<IExternalService<ProjectTemplate, UpdateIssueModel, GitLabIssue>>();
        }

        [Fact(Skip = "real test")]
        public async Task CanFetchRealIssue()
        {
            var issue = await _gitLabService.FindProjectAsync("7ee8edda95d346e6d147d41cbdf075090d03fe5bf0b9e0c8e2a0465ebd5226d1");
            Assert.NotNull(issue);
            Assert.False(string.IsNullOrEmpty(issue?.Title));
        }

        [Fact(Skip = "real test")]
        public async Task CanCommentRealIssue()
        {
            var issue = await _gitLabService.FindProjectAsync("7ee8edda95d346e6d147d41cbdf075090d03fe5bf0b9e0c8e2a0465ebd5226d1");
            Assert.NotNull(issue);

            if (_gitLabService is IExternalCommentService commentService)
            {
                // leave a comment
                var test = await commentService.AddCommentAsync(issue!.Iid.ToString(), "TestComment1");
                Assert.True(test);
            }
            else
            {
                Assert.True(false);
            }
        }
    }
}