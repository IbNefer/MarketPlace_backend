using Domain.Entity;
using Domain.Interfaces.Transactions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.TransactionRepository
{
    public class TransactionRepository: GenericRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<IEnumerable<Transaction>> GetUserTransactionsAsync(int userId)
        {
            return await _context.Transactions 
                .Where(t => t.UserId == userId)
                .Include(t => t.Ressource) 
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsByTypeAsync(string type)
        {
            return await _context.Transactions
                .Where(t => t.Type == type)
                .Include(t => t.User)
                .Include(t => t.Ressource)
                .ToListAsync();
        }
    }
}
