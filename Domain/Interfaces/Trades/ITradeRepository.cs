using Domain.Entity;

namespace Domain.Interfaces.Trade
{
    public interface ITradeRepository
    {
        Task<Domain.Entity.Trade?> GetTradeWithDetailsAsync(int id);

        Task<IEnumerable<Domain.Entity.Trade>> GetUserTradeHistoryAsync(int userId);
    }
}
