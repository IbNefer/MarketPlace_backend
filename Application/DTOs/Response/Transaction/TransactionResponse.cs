
namespace Application.DTOs.Response.Transaction
{
    public class TransactionResponse
    {
        public int Id { get; set; }
        public decimal Price { get; set; } 
        public string Type { get; set; } = string.Empty;
        public DateTime Date { get; set; }  
        public int RessourceId { get; set; }
        public string ResourceTitle { get; set; } = string.Empty;

        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
    }
}
