using Microsoft.EntityFrameworkCore;

namespace Task_11_Web_api.DBConnectStuff;

public class TransactionDbContext : DbContext
{
    private const string TableName = "TRANSACTIONS";
    
    public TransactionDbContext(DbContextOptions<TransactionDbContext> options) : base(options)
    {
    }

    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<UserAccount> UserAccounts { get; set; }
    
    public DbSet<UserWallet> UserWallets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>().ToTable(TableName);
        
        modelBuilder.Entity<UserAccount>()
            .Property(u => u.Role)
            .HasConversion<string>();
        
        modelBuilder.Entity<UserAccount>()
            .HasIndex(u => u.Username)
            .IsUnique();
    }
}