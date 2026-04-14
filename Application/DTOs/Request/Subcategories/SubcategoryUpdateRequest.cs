using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Subcategories
{
    public class SubcategoryUpdateRequest
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int CategoryId { get; set; }
    }
}
