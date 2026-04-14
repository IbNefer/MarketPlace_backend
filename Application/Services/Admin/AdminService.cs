using Application.Contracts.Admin;
using Application.DTOs.Request.Admin;
using Application.DTOs.Request.Ressources;
using Application.DTOs.Request.Users;
using Application.DTOs.Response.Contributors;
using Application.DTOs.Response.Pagination;
using Application.DTOs.Response.Ressource;
using Application.DTOs.Response.SystemStats;
using Application.DTOs.Response.Transaction;
using Application.DTOs.Response.Users;
using Application.DTOs.Response.Wallets;
using AutoMapper;
using Azure.Core;
using Domain.Entity;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace Application.Services.Admin
{
    public class AdminService(IUnitOfWork _unitOfWork, IMapper _mapper) : IAdminService
    {
        public async Task<UserResponseDTO?> ChangeRoleAsync(ChangeUserRoleDTO request)
        {
            var user = (await _unitOfWork.Users.GetAllWithIncludesAsync(u => u.role))
                .FirstOrDefault(u => u.Id == request.UserId);

            if (user == null) return null;

            var newRole = await _unitOfWork.Roles.GetByIdAsync(request.NewRoleId);
            if (newRole == null) return null;

            user.RoleId = newRole.Id;

            if (newRole.Name == "Contributor")
            {
                var existingContributor = (await _unitOfWork.Contributors
                    .GetByFilterAsync(c => c.UserId == user.Id)).FirstOrDefault();

                if (existingContributor == null)
                {
                    var newContributor = new Domain.Entity.Contributor
                    {
                        UserId = user.Id,
                        Bio = "Nuevo contribuyente en CalConnect",
                        AvatarUrl = "default-avatar.png",
                        TotalSales = 0,
                        TotalPoint = 0 
                    };
                    await _unitOfWork.Contributors.AddAsync(newContributor);
                }
            }

            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveAsync();

            return _mapper.Map<UserResponseDTO>(user);
        }

        public async Task<UserResponseDTO?> DeactivateUserAsync(DesactivateUserDTO request)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(request.Id);
            if (user == null) return null;

            user.Status = request.NewStatus;
            user.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveAsync();

            return _mapper.Map<UserResponseDTO>(user);
        }

        public async Task<bool> EliminateUserAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return false;

            await _unitOfWork.Users.DeleteAsync(userId);
            return await _unitOfWork.SaveAsync() > 0;
        }

        public async Task<PagedResponse<UserResponseDTO>> GetAllUsersAsync(PaginationParameter filter)
        {
            var allUsers = await _unitOfWork.Users.GetAllWithIncludesAsync(u => u.role, u => u.Wallet);

            var query = allUsers.AsQueryable();
            var totalRecords = query.Count();

            var pagedUsers = query
                .OrderBy(u => u.Id)
                .Skip((filter.PageNumber - 1) * filter.pageSize)
                .Take(filter.pageSize)
                .ToList();

            var dtos = _mapper.Map<List<UserResponseDTO>>(pagedUsers);

            return new PagedResponse<UserResponseDTO>(dtos, filter.PageNumber, filter.pageSize, totalRecords);
        }

        public async Task<UserResponseDTO?> GetUserByIdAsync(int id)
        {
            var user = (await _unitOfWork.Users.GetAllWithIncludesAsync(u => u.role, u => u.Wallet))
                .FirstOrDefault(u => u.Id == id);

            return user == null ? null : _mapper.Map<UserResponseDTO>(user);
        }

        public async Task<IEnumerable<ContributorResponse>> GetAllContributorsAsync()
        {
            var contributors = await _unitOfWork.Contributors.GetAllWithIncludesAsync(c => c.user);
            return _mapper.Map<IEnumerable<ContributorResponse>>(contributors);
        }

        public async Task<ContributorResponse?> GetContributorByIdAsync(int userId)
        {
            var contributor = (await _unitOfWork.Contributors.GetAllWithIncludesAsync(c => c.user))
                .FirstOrDefault(c => c.UserId == userId);

            return contributor == null ? null : _mapper.Map<ContributorResponse>(contributor);
        }

        public async Task<PagedResponse<RessourceResponseDTO>> GetAllResourcesForAdminAsync(RessourceFilterParameters filter)
        {
            var query = _unitOfWork.Ressources.GetQueryable()
                .Include(r => r.subject)
                .Include(r => r.Status)
                .Include(r => r.Contributor.user)
                .Include(r => r.Tags)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filter.Status))
            {
                query = query.Where(r => r.Status.Name == filter.Status);
            }
            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                var search = filter.SearchTerm.ToLower();
                query = query.Where(r => r.Title.ToLower().Contains(search) ||
                                         r.Description.ToLower().Contains(search));
            }

            if (filter.SubjectId.HasValue)
            {
                query = query.Where(r => r.SubjectId == filter.SubjectId.Value);
            }

            var totalRecords = await query.CountAsync();

            var pagedData = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.pageSize)
                .Take(filter.pageSize)
                .ToListAsync();

            var resourcesDto = _mapper.Map<List<RessourceResponseDTO>>(pagedData);

            return new PagedResponse<RessourceResponseDTO>(resourcesDto, filter.PageNumber, filter.pageSize, totalRecords);
        }

        public async Task<WalletResponse> ProcessTransactionAsync(AdminWalletActionRequest request, string type)
        {
            var wallet = await _unitOfWork.Wallets.GetByUserIdAsync(request.UserId);

            if (wallet == null) throw new Exception("El estudiante no tiene una billetera activa.");

            if (type == "Deposit")
            {
                wallet.Balance += request.Amount;
            }
            else if (type == "Withdraw")
            {
                if (wallet.Balance < request.Amount) throw new Exception("Saldo insuficiente para el retiro.");
                wallet.Balance -= request.Amount;
            }

            var transaction = new Transaction
            {
                UserId = request.UserId,
                PricePurchase = request.Amount,
                Type = type,
                CreatedAt = DateTime.UtcNow,
                RessourceId = null
            };

            await _unitOfWork.Transactions.AddAsync(transaction);
            await _unitOfWork.SaveAsync();

            return _mapper.Map<WalletResponse>(wallet);
        }



        //Systems Stats

        public async Task<SystemStatsDTO> GetSystemStatsAsync()
        {
            var totalUsers = (await _unitOfWork.Users.GetAllAsync()).Count();

            var pendingResources = (await _unitOfWork.Ressources
                .GetByFilterAsync(r => r.StatusId == 1)).Count();

            var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
            var monthlySales = (await _unitOfWork.Transactions
                .GetByFilterAsync(t => t.CreatedAt >= startOfMonth))
                .Sum(t => t.PricePurchase);

            var totalContributors = (await _unitOfWork.Contributors.GetAllAsync()).Count();

            return new SystemStatsDTO
            {
                TotalUsers = totalUsers,
                PendingResources = pendingResources,
                MonthlySales = monthlySales,
                TotalContributors = totalContributors
            };
        }

        public async Task<bool> ToggleResourceStatusAsync(int resourceId, int statusId)
        {
            var resource = await _unitOfWork.Ressources.GetByIdAsync(resourceId);
            if (resource == null) return false;

            resource.StatusId = statusId;

            _unitOfWork.Ressources.Update(resource);

            return await _unitOfWork.SaveAsync() > 0;
        }

        public async Task<IEnumerable<TransactionResponse>> GetPlatformTransactionsAsync()
        {
            var transactions = await _unitOfWork.Transactions
                .GetAllWithIncludesAsync(t => t.User, t => t.Ressource);

            var sortedTransactions = transactions.OrderByDescending(t => t.CreatedAt);

            return _mapper.Map<IEnumerable<TransactionResponse>>(sortedTransactions);
        }
    }
}
