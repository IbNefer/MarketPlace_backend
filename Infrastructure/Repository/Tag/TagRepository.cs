using Domain.Entity;
using Domain.Interfaces.Tags;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.TagRepository
{
    public class TagRepository: GenericRepository<Tag>, ITagRepository
    {
        public TagRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<Tag?> GetBySlugAsync(string slug)
        {
            return await _context.Tags
                .Include(t => t.Resources) 
                .FirstOrDefaultAsync(t => t.Slug == slug);
        }

        public async Task<IEnumerable<Tag>> GetPopularTagsAsync(int count)
        {
            return await _context.Tags
                .OrderByDescending(t => t.Resources.Count)
                .Take(count)
                .ToListAsync();
        }
    }
}
