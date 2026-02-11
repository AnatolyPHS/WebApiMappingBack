using System.Net;
using System.Net.Http.Json;
using Task_11_Web_api.Contracts;
using Task_11_Web_api.DBConnectStuff;

namespace Task_11_Web_api.IntegrationTests;

public class WalletsTests : IClassFixture<TestFactory>
{
    private readonly HttpClient _client;

    public WalletsTests(TestFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateWallet_ShouldSuccess_WhenAllOk()
    {
        // Arrange
        var request = new ContractRecords.WalletCreateRecord("EUR", 1);

        // Act
        var result = await _client.PostAsJsonAsync("/api/wallets", request);
        
        // Assert
        Assert.Equal(HttpStatusCode.Created, result.StatusCode);
    }

    [Fact]
    public async Task GetWallets_Successs_WhenAllOk()
    {
        var result = await _client.GetAsync("/api/wallets");
        
        int walletCount = await result.Content.ReadFromJsonAsync<List<UserWallet>>()
            .ContinueWith(t => t.Result?.Count ?? 0);
        
        Assert.Equal(walletCount, 1);
    }
    
    [Theory]
    [InlineData("CAD", "USD")]
    public async Task UpdateWallet_ShouldSuccess_WhenAllOk(string inputCurrency, string updatedCurrency)
    {
        var request = new ContractRecords.WalletCreateRecord(inputCurrency, 1);
        var result = await _client.PutAsJsonAsync("/api/wallets/1", request);
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        
        UserWallet? wallet = await  _client.GetFromJsonAsync<List<UserWallet>>("/api/wallets")
            .ContinueWith(t => t.Result?.FirstOrDefault(w => w.CurrencyCode == request.Currency));
        
        Assert.Equal(wallet.CurrencyCode, inputCurrency);
        
        var updateRequest = await _client.PutAsJsonAsync($"/api/wallets/{wallet.Id}",
            new ContractRecords.WalletRecord(wallet.Id, updatedCurrency, 1));
        
        Assert.Equal(HttpStatusCode.OK, updateRequest.StatusCode);
        UserWallet updatedWalleet = await updateRequest.Content.ReadFromJsonAsync<UserWallet>();
        Assert.Equal(updatedCurrency, updatedWalleet.CurrencyCode);
    }
}