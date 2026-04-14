using Domain.Entity;
using Domain.Interfaces.Categories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.CategoryRepository
{
    public class CategoryRepository: GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<IEnumerable<Category>> GetCategoriesWithSubcategoriesAsync()
        {
            return await _context.Categories
                .Include(c => c.Subcategories) 
                .ToListAsync();
        }
    }
}
