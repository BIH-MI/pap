using System.Text.Json.Serialization;

namespace PAP.Web.Services.GitLab
{
    public class GitlabOwner
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("username")]
        public string Username { get; set; }

    }
}