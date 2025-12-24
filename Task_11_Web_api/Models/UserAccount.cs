using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Task_11_Web_api.Contracts;

namespace Task_11_Web_api.DBConnectStuff;

public class UserAccount
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Username { get; set; }
    
    [Required]
    [MinLength(5)]
    public string PasswordHash { get; set; }
    
    [Required]
    public UserRole Role { get; set; } = UserRole.User;
    
    public ICollection<UserWallet> Wallets { get; set; } = new List<UserWallet>();
}