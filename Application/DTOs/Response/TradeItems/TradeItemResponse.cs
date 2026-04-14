
namespace Application.DTOs.Response.TradeItems
{
    public class TradeItemResponse
    {
        public int RessourceId { get; set; }
        public string RessourceTitle { get; set; } = string.Empty;
        public string RessourceThumbnail { get; set; } = string.Empty;
        public bool IsFromSender { get; set; } 
    }
}
