using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Reviews
{
    public class ReviewUpdateRequest
    {
        [Required]
        public int Id { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        public string? Comment { get; set; }
    }
}
