
using Application.DTOs.Response.TradeItems;

namespace Application.DTOs.Response.Trades
{
    public class TradeResponse
    {
        public int Id { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreateAt { get; set; }

        public int SenderId { get; set; }
        public string SenderName { get; set; } = string.Empty;

        public int ReceiverId { get; set; }
        public string ReceiverName { get; set; } = string.Empty;

        public List<TradeItemResponse> Items { get; set; } = new();
    }
}
