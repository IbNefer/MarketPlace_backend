using Domain.Entity;

namespace Domain.Interfaces.Subcategories
{
    public interface ISubcategoryRepository: IGenericRepository<Subcategory>
    {
        Task<IEnumerable<Subcategory>> GetByCategoryIdAsync(int categoryId);
    }
}
