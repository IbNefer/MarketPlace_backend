using Domain.Entity;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Contributor> Contributors { get; set; }
    public DbSet<Ressource> Ressources { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Subcategory> Subcategories { get; set; }
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<Trade> Trades { get; set; } 
    public DbSet<TradeItem> TradeItems { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Wallet> Wallets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Trade>()
            .HasOne(t => t.Sender)
            .WithMany()
            .HasForeignKey(t => t.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Trade>()
            .HasOne(t => t.Receiver)
            .WithMany()
            .HasForeignKey(t => t.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TradeItem>()
            .HasOne(ti => ti.ressource)
            .WithMany()
            .HasForeignKey(ti => ti.RessourcesId);

        modelBuilder.Entity<User>()
            .HasOne(u => u.Wallet)
            .WithOne(w => w.user)
            .HasForeignKey<Wallet>(w => w.UserId);

        modelBuilder.Entity<User>()
            .HasOne(u => u.Contributor)
            .WithOne(c => c.user)
            .HasForeignKey<Contributor>(c => c.UserId);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.ressource)
            .WithMany()
            .HasForeignKey(r => r.RessourcesId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.Ressource)
            .WithMany()
            .HasForeignKey(t => t.RessourceId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Wallet>()
            .Property(w => w.Balance)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Transaction>()
            .Property(t => t.PricePurchase)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<User>()
            .HasOne(u => u.Wallet)
            .WithOne(w => w.user)
            .HasForeignKey<Wallet>(w => w.UserId);

        modelBuilder.Entity<Wallet>()
            .Property(w => w.Balance)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Transaction>()
            .Property(t => t.PricePurchase)
            .HasPrecision(18, 2);

        modelBuilder.Entity<StatusRessource>().HasData(
             new StatusRessource { Id = 1, Name = "Pending", Description = "Esperando revisión del administrador", ColorHex = "#FFA500" },
             new StatusRessource { Id = 2, Name = "Available", Description = "Visible para todos los usuarios", ColorHex = "#28A745" },
             new StatusRessource { Id = 3, Name = "Rejected", Description = "No cumple con las normas", ColorHex = "#DC3545" }
    );
    }
}