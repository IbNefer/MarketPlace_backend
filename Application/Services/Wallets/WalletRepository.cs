using Domain.Entity;
using Domain.Interfaces.Wallets;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;


namespace Application.Services.Wallets
{
    public class WalletRepository : GenericRepository<Wallet>, IWalletRepository
    {
        public WalletRepository(AppDbContext context) : base(context) { }

        public async Task<Wallet?> GetByUserIdAsync(int userId)
        {
            return await _context.Wallets
                .FirstOrDefaultAsync(w => w.UserId == userId);
        }
    }
}
