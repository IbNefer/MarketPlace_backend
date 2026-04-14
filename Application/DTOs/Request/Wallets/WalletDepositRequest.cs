using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Wallets
{
    public class WalletDepositRequest
    {
        [Required]
        [Range(1, 10000)]
        public decimal Amount { get; set; }
    }
}
