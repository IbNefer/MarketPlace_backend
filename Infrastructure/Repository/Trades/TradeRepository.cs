
using Domain.Entity;
using Domain.Interfaces.Trade;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.Trades
{
    public class TradeRepository : GenericRepository<Trade>, ITradeRepository
    {
        public TradeRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Trade?> GetTradeWithDetailsAsync(int id)
        {
            return await _context.Trades
                .Include(t => t.Sender)    
                .Include(t => t.Receiver) 
                .Include(t => t.TradeItems) 
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<Trade>> GetUserTradeHistoryAsync(int userId)
        {
            return await _context.Trades
                .Where(t => t.SenderId == userId || t.ReceiverId == userId)
                .Include(t => t.Sender)
                .Include(t => t.Receiver)
                .OrderByDescending(t => t.CreateAt)
                .ToListAsync();
        }
    }
}
