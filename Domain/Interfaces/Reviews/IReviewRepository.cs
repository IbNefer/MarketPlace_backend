using Domain.Entity;

namespace Domain.Interfaces.Reviews
{
    public interface IReviewRepository: IGenericRepository<Review>
    {
        Task<IEnumerable<Review>> GetReviewsByResourceIdAsync(int resourceId);
        Task<double> GetAverageRatingAsync(int resourceId);
    }
}
