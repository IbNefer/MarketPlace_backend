using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Roles
{
    public class RoleUpdateRequest
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string Name { get; set; } = string.Empty;
    }
}
