using Application.Contracts.Ressources;
using Application.DTOs.Request.Ressources;
using Application.DTOs.Response.Pagination;
using Application.DTOs.Response.Ressource;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Domain.Entity;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Application.Services.Ressource
{
    public class RessourceServices(IUnitOfWork _unitOfWork, IMapper _mapper, IHttpContextAccessor _httpContextAccessor) : IRessource
    {
        public async Task<RessourceResponseDTO?> CreateResourceAsync(int userId, RessourceCreateRequest request)
        {
            var contributor = await _unitOfWork.Contributors.GetByIdAsync(userId);
            if (contributor == null) return null;

            var subject = await _unitOfWork.Subjects.GetByIdAsync(request.SubjectId);
            if (subject == null) return null;

            var resourceTags = new List<Tag>();
            foreach (var tagName in request.TagNames)
            {
                var tagsFound = await _unitOfWork.Tags.GetByFilterAsync(t => t.Name.ToLower() == tagName.ToLower());
                var existingTag = tagsFound.FirstOrDefault();

                if (existingTag != null)
                    resourceTags.Add(existingTag);
                else
                    resourceTags.Add(new Tag { Name = tagName, Slug = tagName.ToLower().Replace(" ", "-") });
            }

            var newResource = new Domain.Entity.Ressource
            {
                Title = request.Title,
                Description = request.Description,
                FileUrl = request.FileUrl,
                Price = request.Price,
                ThumbnailUrl = request.ThumbnailUrl,
                StatusId = 1,
                SubjectId = request.SubjectId,
                ContributorId = userId,
                Tags = resourceTags,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Ressources.AddAsync(newResource);
            await _unitOfWork.SaveAsync();

            return await GetResourceByIdAsync(newResource.id);
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            return int.TryParse(userIdClaim, out int id) ? id : null;
        }

        public async Task<PagedResponse<RessourceResponseDTO>> GetAllResourcesPublicAsync(RessourceFilterParameters filter)
        {
            int? userId = GetCurrentUserId();

            var purchasedIds = new List<int>();
            if (userId.HasValue)
            {
                purchasedIds = await _unitOfWork.Transactions.GetQueryable()
                    .Where(t => t.UserId == userId.Value && t.Type == "Purchase")
                    .Select(t => t.RessourceId ?? 0)
                    .ToListAsync();
            }


            
            var query = _unitOfWork.Ressources.GetQueryable() 
                .Include(r => r.subject)
                .Include(r => r.Status)
                .Include(r => r.Contributor)
                .ThenInclude(c => c.user)
                .Include(r => r.Tags)
                .AsQueryable();

            if (purchasedIds.Any())
            {
                query = query.Where(r => !purchasedIds.Contains(r.id));
            }

            if (filter.SubjectIds != null && filter.SubjectIds.Any())
                query = query.Where(r => filter.SubjectIds.Contains(r.SubjectId));
            else if (filter.SubjectId.HasValue)
                query = query.Where(r => r.SubjectId == filter.SubjectId.Value);

            query = query.Where(r => r.StatusId == 2);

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

        public async Task<RessourceResponseDTO?> GetResourceByIdAsync(int id)
        {
            var r = (await _unitOfWork.Ressources.GetAllWithIncludesAsync(
                r => r.subject,
                r => r.Contributor.user,
                r => r.Status,
                r => r.Tags
            )).FirstOrDefault(x => x.id == id);

            if (r == null) return null;

            return _mapper.Map<RessourceResponseDTO>(r);
        }

        public async Task<bool> DeleteResourceAsync(int resourceId, int userId)
        {
            var resource = await _unitOfWork.Ressources.GetByIdAsync(resourceId);

            if (resource == null || resource.ContributorId != userId)
                return false;

            await _unitOfWork.Ressources.DeleteAsync(resourceId);
            await _unitOfWork.SaveAsync();

            return true;
        }
    }
};