using Domain.Entity;

namespace Domain.Interfaces.Wallets
{
    public interface IWalletRepository: IGenericRepository<Wallet>
    {
        Task<Wallet?> GetByUserIdAsync(int userId);
    }
}
