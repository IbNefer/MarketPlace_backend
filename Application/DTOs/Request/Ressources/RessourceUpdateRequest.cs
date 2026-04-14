using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Ressources
{
    public class RessourceUpdateRequest
    {
        [Required]
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? Status { get; set; }
    }
}
