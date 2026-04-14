using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Trades
{
    public class TradeStatusRequest
    {
        [Required]
        public int TradeId { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;
    }
 }
