using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Categories
{
    public class CategoryCreateRequest
    {
        [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
