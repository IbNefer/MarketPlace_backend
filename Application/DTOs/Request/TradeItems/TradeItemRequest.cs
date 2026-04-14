using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.TradeItems
{
    public class TradeItemRequest
    {
        [Required]
        public int RessourcesId { get; set; }

        [Required]
        public bool IsFromSender { get; set; }
    }
}
