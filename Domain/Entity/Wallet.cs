namespace Domain.Entity
{
    public class Wallet
    {
        public int Id { get; set; }
        public decimal Balance { get; set; }

        public int UserId { get; set; }
        public User user { get; set; } = null!;
    }

};
