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
        ).RequireAuthorization();
        
        app.MapGet("/api/wallets", async (HttpContext httpContext, TransactionService ts) =>
            {
                ClaimsPrincipal userPrincipal = httpContext.User;
                Claim? userIdClaim = userPrincipal.FindFirst(ClaimTypes.NameIdentifier);

                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Results.Unauthorized();
                }

                /*var userWallets = await ts.GetAllWalletsForUser(userId);*/
                var userWallets = await ts.GetAllWallets();
                return Results.Ok(userWallets);
            }
        ).RequireAuthorization();
        
        app.MapPut("/api/wallets/{Id}", async (int Id, ContractRecords.WalletRecord updatedWalletRecord, HttpContext httpContext, TransactionService ts) =>
            {
                ClaimsPrincipal userPrincipal = httpContext.User;
                Claim? userIdClaim = userPrincipal.FindFirst(ClaimTypes.NameIdentifier);

                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Results.Unauthorized();
                }

                var updatedWallet = await ts.UpdateWallet(Id, updatedWalletRecord, updatedWalletRecord.userWalletUserAccountId ?? userId);
                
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
        ).RequireAuthorization();
        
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
        ).RequireAuthorization();
        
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
        ).RequireAuthorization();
        
        

        return app;
    }
}