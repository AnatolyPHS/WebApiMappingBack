namespace Task_11_Web_api.DBConnectStuff;

public interface ICurrencyConverter
{
    public static string BaseCurrencyCode = "UAH";
    
    Task<decimal> ConvertAmount(decimal amount, string fromCurrencyCode, string toCurrencyCode, DateTime date);
}