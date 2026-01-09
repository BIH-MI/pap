namespace PAP.Web.Test.Services
{
    public static class TestHelper
    {
        public static bool HasGitLabToken =>
            !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ExternalServices__GitLab__AccessToken"));

        public static string? GitLabToken =>
            Environment.GetEnvironmentVariable("ExternalServices__GitLab__AccessToken");

        public static bool HasRedCapToken =>
            !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ExternalServices__Redcap__AccessToken"));

        public static string? RedCapToken =>
            Environment.GetEnvironmentVariable("ExternalServices__Redcap__AccessToken");
    }
}