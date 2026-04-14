using Domain.Entity;
using Domain.Interfaces;

namespace Domain.Interfaces.Ressources
{
    public interface IRessourceRepository : IGenericRepository<Ressource>
    {
        Task<Ressource?> GetResourceWithDetailsAsync(int id);
        Task<IEnumerable<Ressource>> GetResourcesBySubjectAsync(int subjectId);
        Task<IEnumerable<Ressource>> SearchResourcesAsync(string searchTerm);
    }
}
