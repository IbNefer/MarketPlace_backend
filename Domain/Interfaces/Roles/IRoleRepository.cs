using Domain.Entity;

namespace Domain.Interfaces.Roles
{
    public interface IRoleRepository: IGenericRepository<Role>
    {
        Task<Role?> GetByNameAsync(string roleName);
    }
}
