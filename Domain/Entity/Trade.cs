using System;
namespace Domain.Entity
{
    public class Trade
    {
        public int Id { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;

        public int SenderId { get; set; }
        public User Sender { get; set; } = null!;

        public int ReceiverId { get; set; }
        public User Receiver { get; set; } = null!;

        public List<TradeItem> TradeItems { get; set; } = new();

    }
};


