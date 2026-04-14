using Domain.Interfaces.Categories;
using Domain.Interfaces.Contributors;
using Domain.Interfaces.Ressources;
using Domain.Interfaces.Reviews;
using Domain.Interfaces.Roles;
using Domain.Interfaces.Subcategories;
using Domain.Interfaces.Subjects;
using Domain.Interfaces.Tags;
using Domain.Interfaces.TradeItems;
using Domain.Interfaces.Transactions;
using Domain.Interfaces.Users;
using Domain.Interfaces.Wallets;


namespace Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IRessourceRepository Ressources { get; }
        IWalletRepository Wallets { get; }
        ICategoryRepository Categories { get; }
        ISubcategoryRepository Subcategories { get; }
        ITradeItemRepository TradeItems { get; }
        ITransactionRepository Transactions { get; }
        ITagRepository Tags { get; }
        ISubjectRepository Subjects { get; }
        IRoleRepository Roles { get; }
        IReviewRepository Reviews { get; }
        IContributorRepository Contributors { get; }


        Task<int> SaveAsync(); 
    }
}
