
using Application.DTOs.Response.Subcategory;

namespace Application.DTOs.Response.Category
{
    public class CategoryDetailResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<SubcategoryResponse> Subcategories { get; set; } = new List<SubcategoryResponse>();
    }
}
