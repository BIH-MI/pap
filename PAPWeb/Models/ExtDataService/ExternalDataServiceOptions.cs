namespace PAP.Web.Models.ExtDataService
{
    public class ExternalDataServiceOptions
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string? AccessToken { get; set; }
        public string? PathSegment { get; set; }   // e.g. "projects" or "records"
        public NamespaceOptions? NameSpace { get; set; }

        /// <summary>GitLab only: label of the master issues (default "Project Master").</summary>
        public string? MasterIssueLabel { get; set; }

        /// <summary>GitLab only: title prefix of the master issues (default "Project Master Issue:").</summary>
        public string? MasterIssueTitlePrefix { get; set; }
    }
}