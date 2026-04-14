using Domain.Entity;

namespace Domain.Interfaces.Transactions
{
    public interface ITransactionRepository: IGenericRepository<Transaction>
    {
        Task<IEnumerable<Transaction>> GetUserTransactionsAsync(int userId);
        Task<IEnumerable<Transaction>> GetTransactionsByTypeAsync(string type);
    }
}
