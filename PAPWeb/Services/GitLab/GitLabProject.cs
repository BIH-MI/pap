using PAP.Web.Models.GitLab;
using System.Text.Json.Serialization;

namespace PAP.Web.Services.GitLab
{
    public class GitLabProject
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("created_at")]
        public DateTimeOffset CreatedAt { get; set; }

        [JsonPropertyName("default_branch")]
        public string DefaultBranch { get; set; }

        [JsonPropertyName("web_url")]
        public string WebUrl { get; set; }

        [JsonPropertyName("namespace")]
        public GitlabNamespace Namespace { get; set; }

        [JsonPropertyName("owner")]
        public GitlabOwner Owner { get; set; }

    }
}