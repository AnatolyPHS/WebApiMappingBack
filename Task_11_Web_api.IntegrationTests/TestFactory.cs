using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Task_11_Web_api.Contracts;
using Task_11_Web_api.DBConnectStuff;
using Testcontainers.PostgreSql;

namespace Task_11_Web_api.IntegrationTests;

public class TestFactory : WebApplicationFactory<Program>,IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .Build();

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();
        
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TransactionDbContext>();
        await dbContext.Database.EnsureCreatedAsync();

        var userId = await AddTestUser(dbContext);
        var walletId = await AddTEstWallet(dbContext, userId);
        var expenseId = await AddTestExpense(dbContext);
        await AddTestTransaction(dbContext, walletId, expenseId);
    }
    
    public async Task DisposeAsync()
    {
        await _dbContainer.StopAsync();
    }
    
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<TransactionDbContext>));
            if (descriptor != null) services.Remove(descriptor);
            
            services.AddDbContext<TransactionDbContext>(options =>
                options.UseNpgsql(_dbContainer.GetConnectionString()));
            
            services.RemoveAll(typeof(IAuthenticationService));
            services.RemoveAll(typeof(IAuthenticationHandlerProvider));
            services.RemoveAll(typeof(IAuthenticationSchemeProvider));
            
            services.AddAuthentication("Test")
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", options => { });
            
            services.AddAuthorization(options =>
            {
                options.FallbackPolicy = null;
            });
        });
    }
    
    private async Task AddTestTransaction(TransactionDbContext dbContext, int walletId, int expenseId)
    {
        dbContext.Transactions.Add(new Transaction
        {
            Name = "Test Transaction",
            Amount = 100,
            Date = DateTime.UtcNow,
            Description = "This is a test transaction",
            WalletId = walletId,
            ExpenseId = expenseId
        });
        
        await dbContext.SaveChangesAsync();
    }

    private async Task<int> AddTestExpense(TransactionDbContext dbContext)
    {
        Expense newExpense = new Expense
        {
            Name = "Test Expense",
            Description = "This is the best test expense we've ever had"
        };
        
        dbContext.Expenses.Add(newExpense);
        
        await dbContext.SaveChangesAsync();
        return newExpense.Id;
    }

    private async Task<int> AddTEstWallet(TransactionDbContext dbContext, int userId)
    {
        UserWallet newWallet = new UserWallet
        {
            CurrencyCode = "USD",
            UserAccountId = userId,
        };
        
        dbContext.UserWallets.Add(newWallet);
        
        await dbContext.SaveChangesAsync();
        
        return newWallet.Id;
    }

    private async Task<int> AddTestUser(TransactionDbContext dbContext)
    {
        string hashedPassword = BCrypt.Net.BCrypt.HashPassword("testpassword");
        
        UserAccount newUser = new UserAccount 
        { 
            Username = "testuser",
            PasswordHash = hashedPassword,
            Role = UserRole.Admin
        };
        dbContext.UserAccounts.Add(newUser);
        
        await dbContext.SaveChangesAsync();
        
        return newUser.Id;
    }

}