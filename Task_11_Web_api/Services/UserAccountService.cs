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
            Wallets = userAccount.userAccountWallets ?? new List<UserWallet>()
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

    public async Task<List<UserAccount>> GetAllUsers()
    {
        var users = await _dbContext.UserAccounts.ToListAsync();
        users.ForEach(u => u.PasswordHash = string.Empty);
        return users;
    }

    public async Task<UserAccount?> GetUserById(int id)
    {
        var user = await _dbContext.UserAccounts.FindAsync(id);
        if (user != null)
        {
            user.PasswordHash = string.Empty;
        }
        return user;
    }

    public async Task<bool> DeleteUser(int id)
    {
        var user = await _dbContext.UserAccounts.FindAsync(id);
        if (user == null)
        {
            return false;
        }

        _dbContext.UserAccounts.Remove(user);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<UserAccount?> UpdateUser(int id, ContractRecords.UserAccountRequest updatedUser)
    {
        var user = await _dbContext.UserAccounts.FindAsync(id);
        if (user == null)
        {
            return null;
        }

        user.Username = updatedUser.Username;
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(updatedUser.Password);
        user.Role = updatedUser.Role;
        user.Wallets = updatedUser.userAccountWallets ?? new List<UserWallet>();
        
        await _dbContext.SaveChangesAsync();
        
        user.PasswordHash = string.Empty;
        return user;
    }
}