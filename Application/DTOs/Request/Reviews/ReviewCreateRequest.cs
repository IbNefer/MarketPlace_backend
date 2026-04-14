using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Reviews
{
    public class ReviewCreateRequest
    {
        [Required]
        [Range(1, 5, ErrorMessage = "La calificación debe estar entre 1 y 5")]
        public int Rating { get; set; }

        [StringLength(500)]
        public string Comment { get; set; } = string.Empty;

        [Required]
        public int RessourcesId { get; set; } 
    }
}
