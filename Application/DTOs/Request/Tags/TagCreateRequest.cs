using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Tags
{
    public class TagCreateRequest
    {
        [Required(ErrorMessage = "El nombre del tag es obligatorio")]
        [StringLength(30, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
    }
}
