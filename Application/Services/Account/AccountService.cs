using Application.Contracts.Account;
using Application.DTOs.Request.Transactions;
using Application.DTOs.Request.Users;
using Application.DTOs.Response.Transaction;
using Application.DTOs.Response.Users;
using Application.DTOs.Response.Wallets;
using AutoMapper;
using Domain.Entity;
using Domain.Interfaces;using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Generators;
using BCrypt.Net;
using static System.Net.Mime.MediaTypeNames;

namespace Application.Services.Account
{
    public class AccountService : IAccount
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AccountService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<UserResponseDTO?> GetProfileAsync(int userId)
        {
            var user = (await _unitOfWork.Users.GetAllWithIncludesAsync(u => u.role, u => u.Wallet))
                .FirstOrDefault(u => u.Id == userId);

            if (user == null) return null;

            return _mapper.Map<UserResponseDTO>(user);
        }

        public async Task<bool> UpdateProfileAsync(int userId, UpdateUserDTO request)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return false;

            _mapper.Map(request, user);

            if (!string.IsNullOrEmpty(request.CurrentPassword) && !string.IsNullOrEmpty(request.NewPassword))
            {
                bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash);

                if (!isPasswordCorrect)
                    throw new Exception("La contraseña actual no es correcta.");

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            }

            user.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Users.Update(user);

            return await _unitOfWork.SaveAsync() > 0;
        }

        public async Task<WalletResponse?> GetWalletDetailsAsync(int userId)
        {
            var wallet = await _unitOfWork.Wallets.GetByUserIdAsync(userId);

            if (wallet == null)
            {
                wallet = new Wallet { UserId = userId, Balance = 0.0m };
                await _unitOfWork.Wallets.AddAsync(wallet);
                await _unitOfWork.SaveAsync();
            }

            var userTransactions = await _unitOfWork.Transactions.GetQueryable()
                .Include(t => t.Ressource)
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            var response = _mapper.Map<WalletResponse>(wallet);
            response.Transactions = _mapper.Map<List<TransactionResponse>>(userTransactions);

            return response;
        }

        public async Task<bool> UpdateAvatarUrlAsync(int userId, string avatarUrl)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return false;

            user.AvatarUrl = avatarUrl;
            user.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Users.Update(user);
            return await _unitOfWork.SaveAsync() > 0;
        }
    }
}
