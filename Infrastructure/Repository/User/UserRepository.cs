using Domain.Entity;
using Domain.Interfaces.Users;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.UserRepository
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users 
                .Include(u => u.role)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserWithProfileAsync(int id)
        {
            return await _context.Users
                .Include(u => u.role)
                .Include(u => u.Wallet)
                .Include(u => u.Contributor)
                .FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}
