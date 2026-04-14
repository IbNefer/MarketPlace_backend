using Application.Contracts.Transactions;
using AutoMapper;
using Domain.Entity;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.Transactions
{
    public class TransactionService(IUnitOfWork _unitOfWork, IMapper _mapper) : ITransaction
    {
        public async Task<bool> ExecutePurchaseAsync(int buyerId, int resourceId)
        {
            var resource = await _unitOfWork.Ressources.GetQueryable()
                .Include(r => r.Contributor)
                    .ThenInclude(c => c.user)
                        .ThenInclude(u => u.Wallet)
                .FirstOrDefaultAsync(r => r.id == resourceId); 

            if (resource == null) throw new Exception("El recurso no existe.");
            if (resource.StatusId != 2) throw new Exception("Este recurso no está aprobado para la venta.");

            if (resource.Contributor.UserId == buyerId)
                throw new Exception("No puedes comprar tu propio recurso.");

            var buyerWallet = await _unitOfWork.Wallets.GetByUserIdAsync(buyerId);
            var sellerWallet = resource.Contributor?.user?.Wallet;

            if (buyerWallet == null || sellerWallet == null)
                throw new Exception("Error: Una de las billeteras no está activa.");

            if (buyerWallet.Balance < resource.Price)
                throw new Exception("Saldo insuficiente.");

            buyerWallet.Balance -= resource.Price;
            sellerWallet.Balance += resource.Price;

            var transaction = new Transaction
            {
                UserId = buyerId,
                RessourceId = resourceId,
                PricePurchase = resource.Price,
                Type = "Purchase",
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Transactions.AddAsync(transaction);

            return await _unitOfWork.SaveAsync() > 0;
        }
    }
}
