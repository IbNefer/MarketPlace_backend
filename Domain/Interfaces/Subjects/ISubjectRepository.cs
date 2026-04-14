using Domain.Entity;

namespace Domain.Interfaces.Subjects
{
    public interface ISubjectRepository: IGenericRepository<Subject>
    {
        Task<IEnumerable<Subject>> GetBySubcategoryIdAsync(int subcategoryId);
    }
}
