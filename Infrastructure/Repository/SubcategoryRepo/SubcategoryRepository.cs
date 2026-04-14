using Domain.Interfaces.Subcategories;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Repository.Subcategory
{
    public class SubcategoryRepository : GenericRepository<Domain.Entity.Subcategory>, ISubcategoryRepository
    {
        public SubcategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Domain.Entity.Subcategory>> GetByCategoryIdAsync(int categoryId)
        {
            return await _context.Subcategories
                .Where(s => s.CategoryId == categoryId)
                .Include(s => s.category)
                .ToListAsync();
        }
    }
}
