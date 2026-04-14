using System.ComponentModel.DataAnnotations;

namespace Domain.Entity
{
    public class Contributor
    {
        public string Bio { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
        public int TotalSales { get; set; }
        public int TotalPoint { get; set; }

        [Key]
        public int UserId { get; set; }
        public User user { get; set; } = null!;
    }
}
