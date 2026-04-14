using Domain.Entity;
using Domain.Interfaces.Contributors;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Repository.ContributorRepository
{
    public class ContributorRepository: GenericRepository<Contributor>, IContributorRepository
    {
        public ContributorRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<Contributor?> GetContributorProfileAsync(int userId)
        {
            return await _context.Contributors
                .Include(c => c.user) 
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }
    }
}
