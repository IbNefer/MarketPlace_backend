namespace Domain.Entity
{
    public class Transaction
    {
        public int Id { get; set; }
        public decimal PricePurchase { get; set; }
        public string Type { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int? RessourceId { get; set; }
        public Ressource Ressource { get; set; } = null!;
    }
};

