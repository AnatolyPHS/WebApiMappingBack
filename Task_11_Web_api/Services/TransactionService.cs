using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Task_11_Web_api.Contracts;
using Task_11_Web_api.DBConnectStuff.Validations;

namespace Task_11_Web_api.DBConnectStuff;

public class TransactionService
{
    private readonly TransactionDbContext _dbContext;
    private readonly ICurrencyConverter _converter;
    
    public TransactionService(TransactionDbContext dbContext, ICurrencyConverter converter)
    {
        _dbContext = dbContext;
        _converter = converter;
    }
    
    public async Task<Expense> AddExpenseType(ContractRecords.ExpenseRecordRedactable newExpenseRecordRedactable)
    {
        var expenseEntity = new Expense
        {
            Name = newExpenseRecordRedactable.Name,
            Description = newExpenseRecordRedactable.Description
        };
        _dbContext.Expenses.Add(expenseEntity);
        await _dbContext.SaveChangesAsync();
        
        return expenseEntity;
    }

    public async Task<List<ContractRecords.ExpenseRecordFull>> GetExpenseTypes()
    {
        return await _dbContext.Expenses
            .Select(e => new ContractRecords.ExpenseRecordFull(e.Id, e.Name, e.Description))
            .ToListAsync();
    }

    public async Task<Transaction> CreateNewTransaction(ContractRecords.TransactionCreateRecord newTransaction)
    {
        Expense expense = await _dbContext.Expenses.FindAsync(newTransaction.expensesId) ?? throw new InvalidOperationException();
        UserWallet wallet = await _dbContext.UserWallets.FindAsync(newTransaction.walletId) ?? throw new InvalidOperationException();
        
        string walletCurrency = wallet.CurrencyCode;
        int constInBaseCurrency = (int) await _converter.ConvertAmount(newTransaction.Amount, walletCurrency,
            ICurrencyConverter.BaseCurrencyCode, DateTime.Now);
        
        var transactionEntity = new Transaction
        {
            Name = expense.Name + " Transaction",
            WalletId = newTransaction.walletId,
            Date = newTransaction.Date,
            Amount = constInBaseCurrency,
            Description = newTransaction.note,
            ExpenseId = newTransaction.expensesId
        };
        
        _dbContext.Transactions.Add(transactionEntity);
        await _dbContext.SaveChangesAsync();
        
        return transactionEntity;
    }

    public async Task<bool> TryUpdateExpenseType(int id, ContractRecords.ExpenseRecordRedactable updatedExpenseRecordRedactable)
    {
        var expenseEntity = await _dbContext.Expenses.FindAsync(id);
        if (expenseEntity == null)
        {
            return false;
        }

        expenseEntity.Name = updatedExpenseRecordRedactable.Name;
        expenseEntity.Description = updatedExpenseRecordRedactable.Description;
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task DeleteExpenseType(int id)
    {
        var expenseEntity = await _dbContext.Expenses.FindAsync(id);
        if (expenseEntity == null)
        {
            return;
        }
        
        _dbContext.Expenses.Remove(expenseEntity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> TryUpdateTransaction(int id, Transaction updatedTransaction)
    {
        var transactionEntity = await _dbContext.Transactions.FindAsync(id);
        if (transactionEntity == null)
        {
            return false;
        }

        transactionEntity.Date = updatedTransaction.Date;
        transactionEntity.Amount = updatedTransaction.Amount;
        transactionEntity.Description = updatedTransaction.Description;
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task DeleteTransaction(int id)
    {
        var transactionEntity = await _dbContext.Transactions.FindAsync(id);
        if (transactionEntity == null)
        {
            return;
        }
        
        _dbContext.Transactions.Remove(transactionEntity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<ContractRecords.DailyReport> GenerateSummaryReport(DateTime date, int walletID)
    {
        var queryDayTransactions = await _dbContext
            .Transactions.Where(tr => tr.Date.Date == date.Date && tr.WalletId == walletID).ToListAsync();
        
        int totalDayIncome = queryDayTransactions
            .Where(tr => tr.Amount > 0)
            .Sum(tr => tr.Amount);
        
        int totalDayExpense = queryDayTransactions
            .Where(tr => tr.Amount < 0).Sum(tr => tr.Amount);
        
        int netResult = totalDayIncome + totalDayExpense;
        
        List<ContractRecords.TransactionFullRecord> transactionRecords = queryDayTransactions
            .Select(tr => new ContractRecords.TransactionFullRecord(tr.TransactionId, tr.WalletId, tr.ExpenseId, tr.Date, tr.Amount, tr.Description, tr.Name))
            .ToList();

        return new ContractRecords.DailyReport(date, totalDayIncome, totalDayExpense, netResult, transactionRecords);
    }

    public async Task<ContractRecords.PeriodReport> GenerateSummaryReport(DateTime from, DateTime to, int walletID)
    {
        var queryPeriodTransactions = await _dbContext
            .Transactions.Where(tr => tr.Date.Date >= from.Date 
                                      && tr.Date.Date <= to.Date && tr.WalletId == walletID)
            .ToListAsync();
        
        int totalPeriodIncome = queryPeriodTransactions
            .Where(tr => tr.Amount > 0)
            .Sum(tr => tr.Amount);
        
        int totalPeriodExpense = queryPeriodTransactions
            .Where(tr => tr.Amount < 0).Sum(tr => tr.Amount);  
       
        ValidationResult validationResult = await new PeriodReportValidation()
            .ValidateAsync(new PeriodReportValidationValues(from, to, totalPeriodIncome, totalPeriodExpense));
        if (!validationResult.IsValid)
        {
            throw new Exception(validationResult.ToString("~"));
        }

        int netResult = totalPeriodIncome + totalPeriodExpense;
        
        List<ContractRecords.TransactionFullRecord> transactionRecords = queryPeriodTransactions
            .Select(tr => new ContractRecords.TransactionFullRecord(tr.TransactionId, tr.WalletId, tr.ExpenseId, tr.Date, tr.Amount, tr.Description, tr.Name))
            .ToList();
        
        return new ContractRecords.PeriodReport(from, to, totalPeriodIncome,
            totalPeriodExpense, netResult, transactionRecords);
    }

    public async Task<UserWallet?> CreateWallet(ContractRecords.WalletCreateRecord walletRecord, int userId)
    {
        if (await _dbContext.UserAccounts.FindAsync(userId) == null)
        {
            return null;
        }
        
        var userWallet = new UserWallet
        {
            CurrencyCode = walletRecord.Currency,
            UserAccountId = userId
        };
        _dbContext.UserWallets.Add(userWallet);
        await _dbContext.SaveChangesAsync();
        
        return userWallet;
    }

    public async Task<List<UserWallet>> GetAllWalletsForUser(int userId)
    {
        return await _dbContext.UserWallets
            .Where(w => w.UserAccountId == userId)
            .ToListAsync();
    }

    public async Task<UserWallet> UpdateWallet(int walletID, ContractRecords.WalletRecord updatedWalletRecord, int userId)
    {
        UserWallet targetWallet = await _dbContext.UserWallets.FindAsync(walletID) ?? throw new InvalidOperationException();
        
        targetWallet.CurrencyCode = updatedWalletRecord.Currency;
        targetWallet.UserAccountId = userId;
        await _dbContext.SaveChangesAsync();

        return targetWallet;
    }

    public async Task DeleteExpenseType(int id, int replacementId)
    {
        var expenseEntity = await _dbContext.Expenses.FindAsync(id);
        if (expenseEntity == null)
        {
            return;
        }

        var replacementExpenseEntity = await _dbContext.Expenses.FindAsync(replacementId);
        if (replacementExpenseEntity == null)
        {
            throw new InvalidOperationException("Replacement expense type not found");
        }
        
        var transactionsToUpdate = await _dbContext.Transactions
            .Where(t => t.ExpenseId == id)
            .ToListAsync();
        
        foreach (var transaction in transactionsToUpdate)
        {
            transaction.ExpenseId = replacementId;
        }
        
        _dbContext.Expenses.Remove(expenseEntity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<UserWallet?> GetWalletById(int id, int userId)
    {
        var wallet = await _dbContext.UserWallets.FindAsync(id);
        var userAccount = await _dbContext.UserAccounts.FindAsync(userId);
        if (wallet == null || (wallet.UserAccountId != userId && userAccount?.Role != UserRole.Admin))
        {
            return null;
        }
        
        return wallet;
    }

    public async Task DeleteWallet(int id)
    {
        var wallet = await _dbContext.UserWallets.FindAsync(id);
        if (wallet == null)
        {
            return;
        }
        
        _dbContext.UserWallets.Remove(wallet);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<List<UserWallet?>> GetAllWallets()
    {
        return await _dbContext.UserWallets.ToListAsync();
    }
}