using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Subcategories
{
    public class SubcategoryCreateRequest
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int CategoryId { get; set; }
    }
}
