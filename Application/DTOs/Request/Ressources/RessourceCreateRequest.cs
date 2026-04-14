using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Ressources
{
    public class RessourceCreateRequest
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Range(0, 10000)] 
        public decimal Price { get; set; } 

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string FileUrl { get; set; } = string.Empty;

        public string ThumbnailUrl { get; set; } = string.Empty;

        [Required]
        public int SubjectId { get; set; }

        public List<string> TagNames { get; set; } = new();
    }
}
