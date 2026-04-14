namespace Domain.Entity
{
    public class Review
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int UserId { get; set; }
        public User user { get; set; } = null!;

        public int RessourcesId { get; set; }
        public Ressource ressource { get; set; } = null!;

    }
};


