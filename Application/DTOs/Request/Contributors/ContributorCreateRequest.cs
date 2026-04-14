using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Contributors
{
    public class ContributorCreateRequest
    {
        [Required]
        [StringLength(500, MinimumLength = 10)]
        public string Bio { get; set; } = string.Empty;

        public string AvatarUrl { get; set; } = string.Empty;
    }
}
