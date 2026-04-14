using Domain.Entity;
using System;

namespace Domain.Interfaces.TradeItems
{
    public interface ITradeItemRepository: IGenericRepository<TradeItem>
    {
        Task<IEnumerable<TradeItem>> GetItemsByTradeAsync(int tradeId);   
    }
}
