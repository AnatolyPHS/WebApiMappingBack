using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task_11_Web_api.DBConnectStuff;

public class UserWallet
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int? UserAccountId { get; set; }

    [Required][MaxLength(3)] 
    public string CurrencyCode { get; set; } = "UAH";
}