using Domain.Entity;

namespace Domain.Interfaces.Tags
{
    public interface ITagRepository: IGenericRepository<Tag>
    {
        Task<Tag?> GetBySlugAsync(string slug);

        Task<IEnumerable<Tag>> GetPopularTagsAsync(int count);
    }
}
