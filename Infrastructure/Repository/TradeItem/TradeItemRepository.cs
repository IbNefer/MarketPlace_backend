using Microsoft.EntityFrameworkCore;
using Domain.Entity;
using Domain.Interfaces.TradeItems;

namespace Infrastructure.Repository.TradeItemRepository
{
    public class TradeItemRepository: GenericRepository<TradeItem>, ITradeItemRepository
    {
        public TradeItemRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<TradeItem>> GetItemsByTradeAsync(int tradeId)
        {
            return await _context.TradeItems
                .Include(ti => ti.trade)
                .Include(ti => ti.ressource)
                .Where(ti => ti.TradeId == tradeId)
                .ToListAsync();
        }
    }
}
