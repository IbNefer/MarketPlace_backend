namespace Application.DTOs.Response.Trees
{
    public class CategoryTreeDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<SubcategoryTreeDTO> Subcategories { get; set; } = new();
    }
}
