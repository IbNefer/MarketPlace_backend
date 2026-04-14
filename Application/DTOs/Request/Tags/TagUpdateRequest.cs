using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Tags
{
    public class TagUpdateRequest
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Slug { get; set; } = string.Empty;
    }
}
