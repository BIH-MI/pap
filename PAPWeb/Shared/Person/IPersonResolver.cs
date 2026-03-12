namespace PAP.Web.Shared.Person
{
    public interface IPersonResolver
    {
        Task<Domain.Models.PAP.User.Person?> GetCurrentPersonAsync(CancellationToken cancellationToken = default);
    }
}
