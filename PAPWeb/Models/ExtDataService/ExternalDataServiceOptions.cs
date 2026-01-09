namespace PAP.Web.Models.ExtDataService
{
    public class ExternalDataServiceOptions
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string? AccessToken { get; set; }
        public string? PathSegment { get; set; }   // e.g. "projects" or "records"
        public string? TemplateFilePath { get; set; }
        public NamespaceOptions? NameSpace { get; set; }
    }
}