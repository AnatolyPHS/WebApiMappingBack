using System.Net;
using System.Net.Http.Json;
using Task_11_Web_api.Contracts;
using Task_11_Web_api.DBConnectStuff;

namespace Task_11_Web_api.IntegrationTests;

public class UserTests : IClassFixture<TestFactory>
{
    private readonly HttpClient _client;
    
    public UserTests(TestFactory factory)
    {
        _client = factory.CreateClient();
    }
    
    [Fact]
    public async Task CreateUser_ShouldSuccess_WhenAllOk()
    {
        var request = new ContractRecords.UserAccountRequest("newuser",
            "newpassword", UserRole.User, new List<UserWallet>());
        
        var result = await _client.PostAsJsonAsync("/api/useraccounts", request);
        
        
        Assert.Equal(HttpStatusCode.Created, result.StatusCode);
    }
   
    
    [Fact]
    public async Task Login_ShouldSuccess_WhenCredentialsAreValid()
    {
        var request = new ContractRecords.LoginRequest("testuser", "testpassword");
        var result = await _client.PostAsJsonAsync("/api/auth/login", request);
        
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task Login_ShouldFail_WhenPasswordIsWrong()
    {
        var request = new ContractRecords.LoginRequest("testuser", "testwrongpassword");
        var result = await _client.PostAsJsonAsync("/api/auth/login", request);

        Assert.Equal(HttpStatusCode.Unauthorized, result.StatusCode);
    }

    [Fact]
    public async Task Login_ShouldFail_WhenUserNotFound()
    {
        var request = new ContractRecords.LoginRequest("nonexistentuser", "somepassword");
        var result = await _client.PostAsJsonAsync("/api/auth/login", request);
        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }
}