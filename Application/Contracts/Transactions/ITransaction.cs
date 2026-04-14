namespace Application.Contracts.Transactions
{
    public interface ITransaction
    {
        Task<bool> ExecutePurchaseAsync(int buyerId, int resourceId);
    }
}
