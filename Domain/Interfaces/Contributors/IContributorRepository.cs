using Domain.Entity;

namespace Domain.Interfaces.Contributors
{
    public interface IContributorRepository: IGenericRepository<Contributor>
    {
        Task<Contributor?> GetContributorProfileAsync(int userId);
    }
}
