using Task_11_Web_api.Contracts;
using Task_11_Web_api.DBConnectStuff;

namespace Task_11_Web_api.CRUDMethods;

public static class UserAccountCRUD
{
    public static WebApplication MapUserAccountCRUDMethods(this WebApplication app)
    {
        app.MapPost("/api/user_account", async (ContractRecords.UserAccountRequest newUserAccount, UserAccountService uaService) =>
        {
            var addedUserAccount = await uaService.CreateUserAccount(newUserAccount);
            return Results.Created($"/api/UserAccount/{addedUserAccount.Id}", addedUserAccount);
        });

        app.MapPost("/login", async (ContractRecords.LoginRequest request, UserAccountService uaService, TokenService tokenService) =>
        {
            var results = await uaService.ValidateUserCredentialsAsync(request.Username,
                request.Password);

            return results.Match(
                user => 
                {
                    var token = tokenService.GenerateToken(user);
                    return Results.Ok(new { Token = token });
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