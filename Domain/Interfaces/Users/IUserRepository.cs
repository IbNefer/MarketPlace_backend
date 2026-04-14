using Domain.Entity;

namespace Domain.Interfaces.Users
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetUserWithProfileAsync(int id);
    }
};