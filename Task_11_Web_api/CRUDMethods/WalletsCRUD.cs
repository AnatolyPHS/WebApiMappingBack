using System.Security.Claims;
using Task_11_Web_api.Contracts;
using Task_11_Web_api.DBConnectStuff;

namespace Task_11_Web_api.CRUDMethods;

public static class WalletsCRUD
{
    public static WebApplication MapWalletsCRUDMethods(this WebApplication app)
    {
        app.MapPost("/api/wallets", async (ContractRecords.WalletCreateRecord walletRecord, HttpContext httpContext, TransactionService ts) =>
            {
                ClaimsPrincipal userPrincipal = httpContext.User;
                Claim? userIdClaim = userPrincipal.FindFirst(ClaimTypes.NameIdentifier);

                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Results.Unauthorized();
                }
                
                UserWallet newWallet = await ts.CreateWallet(walletRecord, walletRecord.userWalletUserAccountId ?? userId);

                if (newWallet == null)
                {
                    return Results.BadRequest("Could not create wallet. Please check the provided data. UserID:" + userId);
                }
                else
                {
                    return Results.Created($"/api/wallets/{newWallet.Id}", newWallet);
                }
                
            }
        ).WithName("CreateWallet").WithOpenApi(operation =>
        {
            operation.Summary = "Creates a new user wallet";
            operation.Description = "Requires an authenticated user to create a wallet linked to their ID.";
            return operation;
        }).Produces<UserWallet>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status400BadRequest)
        .RequireAuthorization();
        
        app.MapGet("/api/wallets", async (HttpContext httpContext, TransactionService ts) =>
            {
                ClaimsPrincipal userPrincipal = httpContext.User;
                Claim? userIdClaim = userPrincipal.FindFirst(ClaimTypes.NameIdentifier);

                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Results.Unauthorized();
                }

                var userWallets = await ts.GetAllWallets();
                return Results.Ok(userWallets);
            }
        ).WithName("GetWallets").WithOpenApi(operation =>
        {
            operation.Summary = "Get all user wallets";
            operation.Description = "Requires an authenticated user to retrieve all wallets linked to their ID.";
            return operation;
        }).Produces<List<UserWallet>?>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status400BadRequest).RequireAuthorization();

        app.MapPut("/api/wallets/{Id}", async (int Id, ContractRecords.WalletRecord updatedWalletRecord,
                    HttpContext httpContext, TransactionService ts) =>
                {
                    ClaimsPrincipal userPrincipal = httpContext.User;
                    Claim? userIdClaim = userPrincipal.FindFirst(ClaimTypes.NameIdentifier);

                    if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                    {
                        return Results.Unauthorized();
                    }

                    var updatedWallet = await ts.UpdateWallet(Id, updatedWalletRecord,
                        updatedWalletRecord.userWalletUserAccountId ?? userId);

                    if (updatedWallet == null)
                    {
                        return Results.Problem(
                            detail: $"Could not find wallet {Id}",
                            statusCode: StatusCodes.Status404NotFound,
                            title: "Wallet Not Found"
                        );
                    }

                    return Results.Ok(updatedWallet);
                }
            ).WithName("UpdateWallet").WithOpenApi(operation =>
            {
                operation.Summary = "Updates an existing user wallet";
                operation.Description =
                    "Requires an authenticated user to update a wallet linked to their ID. The wallet ID must be provided in the URL.";
                return operation;
            }).Produces<UserWallet>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound).RequireAuthorization();
        
        app.MapGet("/api/wallets/{id}", async (int id, HttpContext httpContext, TransactionService ts) =>
            {
                ClaimsPrincipal userPrincipal = httpContext.User;
                Claim? userIdClaim = userPrincipal.FindFirst(ClaimTypes.NameIdentifier);

                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Results.Unauthorized();
                }

                var wallet = await ts.GetWalletById(id, userId);
        
                if (wallet == null)
                {
                    return Results.NotFound($"Wallet with ID {id} not found");
                }

                return Results.Ok(wallet);
            }
        ).WithName("GetWalletById").WithOpenApi(operation =>
        {
            operation.Summary = "Get a user wallet by ID";
            operation.Description =
                "Requires an authenticated user to retrieve a wallet linked to their ID. The wallet ID must be provided in the URL.";
            return operation;
        }).Produces<UserWallet>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound).RequireAuthorization();
        
        app.MapDelete("/api/wallets/{id}", async (int id, HttpContext httpContext, TransactionService ts) =>
            {
                ClaimsPrincipal userPrincipal = httpContext.User;
                Claim? userIdClaim = userPrincipal.FindFirst(ClaimTypes.NameIdentifier);

                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Results.Unauthorized();
                }

                await ts.DeleteWallet(id);
                return Results.NoContent();
            }
        ).WithName("DeleteWallet").WithOpenApi(operation =>
        {
            operation.Summary = "Deletes a user wallet";
            operation.Description =
                "Requires an authenticated user to delete a wallet linked to their ID. The wallet ID must be provided in the URL.";
            return operation;
        }).Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound).RequireAuthorization();

        return app;
    }
}