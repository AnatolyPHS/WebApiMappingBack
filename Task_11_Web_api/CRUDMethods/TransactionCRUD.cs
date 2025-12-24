using Microsoft.EntityFrameworkCore;
using Task_11_Web_api.Contracts;
using Task_11_Web_api.DBConnectStuff;

namespace Task_11_Web_api.CRUDMethods;

public static class TransactionCRUD
{
    public static WebApplication MapTransactionCRUDMethods(this WebApplication app)
    {
        app.MapGet("/api/{walletId}/transactions", async (int walletId, TransactionDbContext context) =>
        {
            return await context.Transactions
                .Where(tr => tr.WalletId == walletId).ToListAsync();
        }).RequireAuthorization();

        app.MapGet("/api/transactions/{id}", async (int id, TransactionDbContext context) =>
        {
            var transaction = await context.Transactions.FindAsync(id);
            return transaction is null ? Results.NotFound() : Results.Ok(transaction);
        }).RequireAuthorization();

        app.MapPost("/api/transactions", async (ContractRecords.TransactionCreateRecord transactionRecord, TransactionService trService) =>
        {
            var transaction = await trService.CreateNewTransaction(transactionRecord);
            return Results.Created($"/api/transactions/{transaction.Name}", transactionRecord);
        }).RequireAuthorization();
        
        app.MapPut("/api/transactions/{id}", async (int id, Transaction updatedTransaction, TransactionService trService) =>
        {
            if (await trService.TryUpdateTransaction(id, updatedTransaction) == false)
            {
                return Results.Problem(
                    detail: $"Could not find transaction.{id}",
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Transaction Not Found"
                );
            }
            
            return Results.Ok(updatedTransaction);
        }).RequireAuthorization();
        
        app.MapDelete("/api/transactions/{id}", async (int id, TransactionService trService) =>
        {
            await trService.DeleteTransaction(id);
            return Results.NoContent();
        }).RequireAuthorization();

        return app;
    }
}