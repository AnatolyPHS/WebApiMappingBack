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
            }).WithName("GetAllUserAccounts").WithOpenApi(operation =>
            {
                operation.Summary = "Get All User Accounts";
                operation.Description =
                    "Get all user accounts in the system. Password hashes are not included in the response.";
                return operation;
            }).Produces<List<ContractRecords.UserPublicInfo>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);
        
        app.MapGet("/api/useraccounts/{id}", async (int id, UserAccountService uaService) =>
        {
            var user = await uaService.GetUserById(id);
            return user != null ? Results.Ok(user) : Results.NotFound();
        }).WithName("GetUserAccountById").WithOpenApi(operation =>
        {
            operation.Summary = "Get User Account By ID";
            operation.Description =
                "Get a specific user account by its ID. Password hash is not included in the response.";
            return operation;
        }).Produces<ContractRecords.UserPublicInfo>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);
        
        app.MapPost("/api/useraccounts", async (ContractRecords.UserAccountRequest newUserAccount, UserAccountService uaService) =>
        {
            var addedUserAccount = await uaService.CreateUserAccount(newUserAccount);
            return Results.Created($"/api/UserAccount/{addedUserAccount.Id}", addedUserAccount);
        }).WithName("CreateUserAccount").WithOpenApi(operation =>
        {
            operation.Summary = "Create User Account";
            operation.Description =
                "Create a new user account. The request body should include the username, password, role, and optionally associated wallets.";
            return operation;
        }).Accepts<ContractRecords.UserAccountRequest>("application/json")
            .Produces<ContractRecords.UserPublicInfo>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest);

        app.MapDelete("/api/useraccounts/{id}", async (int id, UserAccountService uaService) =>
        {
            var success = await uaService.DeleteUser(id);
            return success ? Results.NoContent() : Results.NotFound();
        }).WithName("DeleteUserAccount").WithOpenApi(operation =>
        {
            operation.Summary = "Delete User Account";
            operation.Description =
                "Delete a user account by its ID. This action is irreversible.";
            return operation;
        }).Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        app.MapPut("/api/useraccounts/{id}",
            async (int id, ContractRecords.UserAccountRequest updatedUser, UserAccountService uaService) =>
            {
                var result = await uaService.UpdateUser(id, updatedUser);
                return result != null ? Results.Ok(result) : Results.NotFound();
            }).WithName("UpdateUserAccount").WithOpenApi(operation =>
            {
                operation.Summary = "Update User Account";
                operation.Description =
                    "Update an existing user account by its ID. The request body should include the new username, password, role, and optionally associated wallets.";
                return operation;
            }).Produces<ContractRecords.UserPublicInfo>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);
        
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
        }).WithName("UserLogin").WithOpenApi(operation =>
        {
            operation.Summary = "User Login";
            operation.Description =
                "Authenticate a user and receive a JWT token for authorized access to protected endpoints. The request body should include the username and password.";
            return operation;
        }).Accepts<ContractRecords.LoginRequest>("application/json")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }
}