namespace PAP.Web.Services.ExternalDataService
{
    public interface IExternalService<TCreate, TUpdate, TGet>
    {
        Task<ExternalProjectResult<TGet>> CreateProjectAsync(TCreate model);
        Task<TGet?> GetProjectAsync(string externalId);
        Task<ExternalProjectResult<TGet>> UpdateProjectAsync(string externalId, TUpdate model);
        Task<TGet?> FindProjectAsync(string search);
        string GetProjectApiUrl(string externalId);
        string GetProjectUrl(string externalId);
        string GetProjectUrl(string externalId, string area);
    }
}