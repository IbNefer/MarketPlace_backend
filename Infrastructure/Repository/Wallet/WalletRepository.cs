using Domain.Entity;
using Domain.Interfaces.Wallets;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.WalletRepository
{
    public class WalletRepository: GenericRepository<Wallet>, IWalletRepository
    {
        public WalletRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<Wallet?> GetByUserIdAsync(int userId)
        {
            return await _context.Wallets 
                .Include(w => w.user)
                .FirstOrDefaultAsync(w => w.UserId == userId);
        }
    }
}
