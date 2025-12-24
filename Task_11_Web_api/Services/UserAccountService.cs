using OneOf;
using Microsoft.EntityFrameworkCore;
using Task_11_Web_api.Contracts;

namespace Task_11_Web_api.DBConnectStuff;

public class UserAccountService
{
    private readonly TransactionDbContext _dbContext;
    
    public UserAccountService(TransactionDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<UserAccount> CreateUserAccount(ContractRecords.UserAccountRequest userAccount)
    {
        var userAccountEntity = new UserAccount
        {
            Username = userAccount.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(userAccount.Password),
            Role = userAccount.Role,
            Wallets = new List<UserWallet>()
        };
        
        _dbContext.UserAccounts.Add(userAccountEntity);
        await _dbContext.SaveChangesAsync();

        userAccountEntity.PasswordHash = string.Empty;
        
        return userAccountEntity;
    }

    public async Task<OneOf<UserAccount,ContractRecords.UnauthorizedUser, ContractRecords.WrongUserPassword>> ValidateUserCredentialsAsync(string requestUsername, string requestPassword)
    {
        var userAccountEntity = await _dbContext.UserAccounts
            .FirstOrDefaultAsync(u => u.Username == requestUsername);
        
        if (userAccountEntity == null)
        {
            return new ContractRecords.UnauthorizedUser(requestUsername);
        }

        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(requestPassword, userAccountEntity.PasswordHash);
        if (!isPasswordValid)
        {
            return new ContractRecords.WrongUserPassword();
        }

        userAccountEntity.PasswordHash = string.Empty;
        return userAccountEntity;
    }
}