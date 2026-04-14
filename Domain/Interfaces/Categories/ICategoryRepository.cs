
using Domain.Entity;

namespace Domain.Interfaces.Categories
{
    public interface ICategoryRepository: IGenericRepository<Category>
    {
        Task<IEnumerable<Category>> GetCategoriesWithSubcategoriesAsync();
    }
}
