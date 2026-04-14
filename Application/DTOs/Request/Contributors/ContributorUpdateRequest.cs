using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Contributors
{
    public class ContributorUpdateRequest
    {
        [StringLength(500)]
        public string? Bio { get; set; }

        public string? AvatarUrl { get; set; }
    }
}
