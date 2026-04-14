using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Transactions
{
    public class TransactionCreateRequest
    {
        [Required]
        public int RessourceId { get; set; }
    }
}
