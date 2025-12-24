namespace Task_11_Web_api.DBConnectStuff;

public class FakeCurrencyConverter : ICurrencyConverter
{
    private readonly Dictionary<string, decimal> exchangeRates = new Dictionary<string, decimal>
    {
        { "USD", 36.9m },
        { "EUR", 39.5m },
        { ICurrencyConverter.BaseCurrencyCode, 1m },
        { "GBP", 46.2m },
        { "JPY", 0.27m }
    };
    
    public async Task<decimal> ConvertAmount(decimal amount, string fromCurrencyCode, string toCurrencyCode, DateTime date)
    {
        Random rand = new Random();
        int delay = rand.Next(100, 500);
        await Task.Delay(delay).ConfigureAwait(false);
        
        string fromCode = fromCurrencyCode.ToUpper();
        string toCode = toCurrencyCode.ToUpper();
        
        if (!exchangeRates.ContainsKey(fromCode) || !exchangeRates.ContainsKey(toCode))
        {
            throw new ArgumentException("Unsupported currency code.");
        }
        
        decimal baseValue = amount * exchangeRates[fromCode];
        decimal convertedValue = baseValue / exchangeRates[toCode];

        return convertedValue;
    }
}