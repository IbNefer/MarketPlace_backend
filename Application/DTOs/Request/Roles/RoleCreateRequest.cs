using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Roles
{
    public class RoleCreateRequest
    {
        [Required(ErrorMessage = "El nombre del rol es obligatorio")]
        [StringLength(20, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;
    }
}
