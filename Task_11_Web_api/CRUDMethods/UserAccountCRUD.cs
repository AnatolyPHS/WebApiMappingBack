using Task_11_Web_api.Contracts;
using Task_11_Web_api.DBConnectStuff;

namespace Task_11_Web_api.CRUDMethods;

public static class UserAccountCRUD
{
    public static WebApplication MapUserAccountCRUDMethods(this WebApplication app)
    {
        app.MapGet("/api/useraccounts", async (UserAccountService uaService) =>
        {
            var users = await uaService.GetAllUsers();
            List<ContractRecords.UserPublicInfo> publicInfos = users
                .Select(u => new ContractRecords.UserPublicInfo(u.Id, u.Username, u.Role, u.Wallets))
                .ToList();
            return Results.Ok(users);
        });
        
        app.MapGet("/api/useraccounts/{id}", async (int id, UserAccountService uaService) =>
        {
            var user = await uaService.GetUserById(id);
            return user != null ? Results.Ok(user) : Results.NotFound();
        });
        
        app.MapPost("/api/useraccounts", async (ContractRecords.UserAccountRequest newUserAccount, UserAccountService uaService) =>
        {
            var addedUserAccount = await uaService.CreateUserAccount(newUserAccount);
            return Results.Created($"/api/UserAccount/{addedUserAccount.Id}", addedUserAccount);
        });

        app.MapDelete("/api/useraccounts/{id}", async (int id, UserAccountService uaService) =>
        {
            var success = await uaService.DeleteUser(id);
            return success ? Results.NoContent() : Results.NotFound();
        });

        app.MapPut("/api/useraccounts/{id}",
            async (int id, ContractRecords.UserAccountRequest updatedUser, UserAccountService uaService) =>
            {
                var result = await uaService.UpdateUser(id, updatedUser);
                return result != null ? Results.Ok(result) : Results.NotFound();
            });
        
        app.MapPost("/api/auth/login", async (ContractRecords.LoginRequest request, UserAccountService uaService, TokenService tokenService) =>
        {
            var results = await uaService.ValidateUserCredentialsAsync(request.Username,
                request.Password);
            
            return results.Match(
                user => 
                {
                    var token = tokenService.GenerateToken(user);
                    return Results.Ok(new { Token = token, UserName = user.Username, UserRole = user.Role.ToString(), Id = user.Id.ToString() });
                },
                unauthorizedUser => Results.Problem(
                    detail: $"User '{unauthorizedUser.userName}' not found.",
                    statusCode: StatusCodes.Status404NotFound,
                    title: "User Not Found"
                    ),
                wrongPassword => Results.Problem(
                    detail: "Wrong password provided.",
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Unauthorized Access"
                    )
            );
        });

        return app;
    }
}