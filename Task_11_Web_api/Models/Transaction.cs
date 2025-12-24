using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task_11_Web_api.DBConnectStuff;

public class Transaction
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("TRANSANCTION_ID")]
    public int TransactionId { get; set; }
    
    [Required]
    [StringLength(200)]
    [Column("NAME")]
    public string Name { get; set; }
    
    [StringLength(400)]
    [Column("DESCRIPTION")]
    public string? Description { get; set; }
    
    [Column("DATE")]
    public DateTime Date { get; set; }
    
    [Column("AMOUNT")]
    public int Amount { get; set; }
    
    public int ExpenseId { get; set; }
    
    [ForeignKey(nameof(ExpenseId))]
    public Expense ExpenseType { get; set; }
    
    public int? WalletId { get; set; }
    
    [ForeignKey(nameof(WalletId))]
    public UserWallet Wallet { get; set; }
}