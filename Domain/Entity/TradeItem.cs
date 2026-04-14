using System;
namespace Domain.Entity
{
    public class TradeItem
    {
        public int Id { get; set; }
        public int TradeId { get; set; }
        public Trade trade { get; set; } = null!;

        public int RessourcesId { get; set; }
        public Ressource ressource { get; set; } = null!;

        public bool IsFromSender { get; set; }
    }
};


