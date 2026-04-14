using Domain.Interfaces;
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
using Infrastructure.Repository.CategoryRepository;
using Infrastructure.Repository.ContributorRepository;
using Infrastructure.Repository.RessourceRepository;
using Infrastructure.Repository.ReviewRepository;
using Infrastructure.Repository.RoleRepository;
using Infrastructure.Repository.Subcategory;
using Infrastructure.Repository.SubjectRepository;
using Infrastructure.Repository.TagRepository;
using Infrastructure.Repository.TradeItemRepository;
using Infrastructure.Repository.TransactionRepository;
using Infrastructure.Repository.UserRepository;
using Infrastructure.Repository.WalletRepository;

namespace Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IUserRepository Users { get; private set; }
    public IRessourceRepository Ressources { get; private set; }
    public IWalletRepository Wallets { get; private set; }
    public ICategoryRepository Categories { get; private set; }
    public ISubcategoryRepository Subcategories { get; private set; }
    public ITradeItemRepository TradeItems { get; private set; }
    public ITransactionRepository Transactions { get; private set; }
    public ITagRepository Tags { get; private set; }
    public ISubjectRepository Subjects { get; private set; }
    public IRoleRepository Roles { get; private set; }
    public IReviewRepository Reviews { get; private set; }
    public IContributorRepository Contributors { get; private set; }


    public UnitOfWork(AppDbContext context)
    {
        _context = context;

        Users = new UserRepository(_context);
        Ressources = new RessourceRepository(_context);
        Wallets = new WalletRepository(_context);
        Categories = new CategoryRepository(_context);
        Subcategories = new SubcategoryRepository(_context);
        TradeItems = new TradeItemRepository(_context);
        Transactions = new TransactionRepository(_context);
        Tags = new TagRepository(_context);
        Subjects = new SubjectRepository(_context);
        Roles = new RoleRepository(_context);
        Reviews = new ReviewRepository(_context);
        Contributors = new ContributorRepository(_context);
    }

    public async Task<int> SaveAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this); 
    }
}