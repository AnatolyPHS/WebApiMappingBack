using System.Net.Http.Json;
using Task_11_Web_api.Contracts;
using Task_11_Web_api.DBConnectStuff;

namespace Task_11_Web_api.IntegrationTests;

public class TransactionTests : IClassFixture<TestFactory>
{
    private readonly HttpClient _client;
    
    public TransactionTests(TestFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateTransaction_ShouldSuccess_WhenAllOk()
    {
        var wallets = await _client.GetFromJsonAsync<List<UserWallet>>("/api/wallets");
        UserWallet wallet = wallets.FirstOrDefault();
        
        var expenseType =  await _client.GetAsync("/api/expense_types");
        var expenseTypes = await expenseType.Content.ReadFromJsonAsync<List<ContractRecords.ExpenseRecordFull>>();
        ContractRecords.ExpenseRecordFull firstExpenseType = expenseTypes.FirstOrDefault();
            
        var request = new ContractRecords.TransactionCreateRecord(wallet.Id, firstExpenseType.Id,
            DateTime.Now, 123, "a second transaction"); 
        
        var result = await _client.PostAsJsonAsync("/api/transactions", request);
        Assert.Equal(System.Net.HttpStatusCode.Created, result.StatusCode);
    }

    [Fact]
    public async Task GetTransactions_ShouldSuccess_WhenAllOk()
    {
        UserWallet? wallet = await _client.GetFromJsonAsync<List<UserWallet>>("/api/wallets")
            .ContinueWith(t => t.Result?.FirstOrDefault());
        
        var resultTransaction = await _client.GetAsync($"/api/{wallet.Id}/transactions");
        Assert.Equal(System.Net.HttpStatusCode.OK, resultTransaction.StatusCode);
        
        int numberOfTransactions = await resultTransaction.Content.ReadFromJsonAsync<List<Transaction>>()
            .ContinueWith(t => t.Result?.Count ?? 0);
        Assert.True(numberOfTransactions >= 1);
    }
}