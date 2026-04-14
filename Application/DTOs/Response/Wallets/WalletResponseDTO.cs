using Application.DTOs.Request.Transactions;
using Application.DTOs.Response.Transaction;

namespace Application.DTOs.Response.Wallets
{
    public class WalletResponse
    {
        public int Id { get; set; }
        public decimal Balance { get; set; } 

        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public List<TransactionResponse> Transactions { get; set; } = new();
    }
}
