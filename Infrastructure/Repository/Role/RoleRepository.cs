using Domain.Entity;
using Domain.Interfaces.Roles;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Repository.RoleRepository
{
    public class RoleRepository: GenericRepository<Role>, IRoleRepository
    {
        public RoleRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<Role?> GetByNameAsync(string roleName)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.Name == roleName);
        }
    }
}
