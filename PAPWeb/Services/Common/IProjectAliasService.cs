namespace PAP.Web.Services.Common
{
    public interface IProjectAliasService
    {
        string CreatePetName(string projectId, bool includeSuffix = true);
        string CreateDisplayName(string projectId, bool includeSuffix = true);
        string CreateShortCode(string projectId, int length = 6);
        string CreateAcronymFromTitle(string title, string? uniqueId = null);
    }
}
