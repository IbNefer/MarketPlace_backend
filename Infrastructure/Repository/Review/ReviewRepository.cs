using Domain.Entity;
using Domain.Interfaces.Reviews;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.ReviewRepository
{
    public class ReviewRepository: GenericRepository<Review>, IReviewRepository
    {
        public ReviewRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<IEnumerable<Review>> GetReviewsByResourceIdAsync(int resourceId)
        {
            return await _context.Reviews
                .Where(r => r.RessourcesId == resourceId) 
                .Include(r => r.user) 
                .OrderByDescending(r => r.CreatedAt) 
                .ToListAsync();
        }

        public async Task<double> GetAverageRatingAsync(int resourceId)
        {
            var reviews = _context.Reviews.Where(r => r.RessourcesId == resourceId);

            if (!await reviews.AnyAsync()) return 0;

            return await reviews.AverageAsync(r => r.Rating);
        }
    }
}
