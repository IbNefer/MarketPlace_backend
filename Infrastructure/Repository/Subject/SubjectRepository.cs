using Domain.Entity;
using Domain.Interfaces.Subjects;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.SubjectRepository
{
    public class SubjectRepository: GenericRepository<Subject>, ISubjectRepository
    {
        public SubjectRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<IEnumerable<Subject>> GetBySubcategoryIdAsync(int subcategoryId)
        {
            return await _context.Subjects
                .Where(s => s.subcategoryId == subcategoryId)
                .Include(s => s.subcategory) 
                .ToListAsync();
        }
    }
}
