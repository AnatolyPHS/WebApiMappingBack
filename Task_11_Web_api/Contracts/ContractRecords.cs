using Task_11_Web_api.DBConnectStuff;

namespace Task_11_Web_api.Contracts;

public enum UserRole
{
    None = 0,
    User = 1,
    Admin = 2,
}

public class ContractRecords
{
    public record UserAccountRequest (string Username, string Password, UserRole Role, ICollection<UserWallet> userAccountWallets);
    public record LoginRequest(string Username, string Password);
    public record UnauthorizedUser(string userName);
    public record WrongUserPassword();
    
    public record ExpenseRecordRedactable(string Name, string? Description);
    public record ExpenseRecordFull(int Id, string Name, string? Description);
    public record TransactionFullRecord(int Id, int? walletId, int expensesId,  DateTime Date, int Amount, string? note, string name);
    public record TransactionCreateRecord(int? walletId, int expensesId,  DateTime Date, int Amount, string? note);
    public record DailyReport(DateTime Date, decimal TotalIncome, decimal TotalExpense, decimal NetAmount, List<TransactionFullRecord> queryDayTransactions);
    public record PeriodReport(DateTime From, DateTime To, decimal TotalIncome, decimal TotalExpense, decimal NetAmount, List<TransactionFullRecord> QueryPeriodTransactions);
    public record WalletRecord(int Id, string Currency, int? userWalletUserAccountId);
    public record WalletCreateRecord(string Currency, int? userWalletUserAccountId);
    public record ReportRequest (DateTime? DateFrom, DateTime? DateTo, int WalletID);
    public record UserPublicInfo (int Id, string Username, UserRole Role, ICollection<UserWallet> Wallets);
}