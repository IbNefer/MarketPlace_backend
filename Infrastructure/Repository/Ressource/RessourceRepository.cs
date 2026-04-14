using Domain.Entity;
using Domain.Interfaces.Ressources;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.RessourceRepository
{
    public class RessourceRepository : GenericRepository<Ressource>, IRessourceRepository
    {
        public RessourceRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<Ressource?> GetResourceWithDetailsAsync(int id)
        {
            return await _context.Ressources
                .Include(r => r.subject)
                .Include(r => r.Tags)
                .Include(r => r.Contributor)
                    .ThenInclude(c => c.user) 
                .FirstOrDefaultAsync(r => r.id == id);
        }

        public async Task<IEnumerable<Ressource>> GetResourcesBySubjectAsync(int subjectId)
        {
            return await _context.Ressources
                .Where(r => r.SubjectId == subjectId)
                .Include(r => r.subject)
                .Include(r => r.Contributor).ThenInclude(c => c.user)
                .ToListAsync();
        }

        public async Task<IEnumerable<Ressource>> SearchResourcesAsync(string searchTerm)
        {
            return await _context.Ressources
                .Where(r => r.Title.Contains(searchTerm) || r.Description.Contains(searchTerm))
                .Include(r => r.subject)
                .Include(r => r.Tags)
                .ToListAsync();
        }
    }
}
