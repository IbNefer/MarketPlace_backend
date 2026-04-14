using Application.DTOs.Request.Categories;
using Application.DTOs.Response.Category;

namespace Application.Contracts.Category
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryResponse>> GetAllCategoriesAsync();
        Task<CategoryDetailResponse?> GetCategoryByIdAsync(int id);
        Task<CategoryResponse> CreateCategoryAsync(CategoryCreateRequest request);
        Task<bool> UpdateCategoryAsync(CategoryUpdateRequest request);
        Task<bool> DeleteCategoryAsync(int id);
    }
}
