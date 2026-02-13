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
        }).WithName("GetTransactionsByWalletId")
            .WithOpenApi(operation =>
        {
            operation.Summary = "Get Transactions by Wallet ID";
            operation.Description = "Retrieves a list of transactions associated with a specific wallet ID.";
            return operation;
        }).Produces<List<Transaction>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();

        app.MapGet("/api/transactions/{id}", async (int id, TransactionDbContext context) =>
        {
            var transaction = await context.Transactions.FindAsync(id);
            return transaction is null ? Results.NotFound() : Results.Ok(transaction);
        }).WithName("GetTransactionById")
            .WithOpenApi(operation =>
        {
            operation.Summary = "Get Transaction by ID";
            operation.Description = "Retrieves a transaction based on its unique identifier.";
            return operation;
        }).Produces<Transaction>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();

        app.MapPost("/api/transactions", async (ContractRecords.TransactionCreateRecord transactionRecord, TransactionService trService) =>
        {
            var transaction = await trService.CreateNewTransaction(transactionRecord);
            return Results.Created($"/api/transactions/{transaction.Name}", transactionRecord);
        }).WithName("CreateTransaction")
            .WithOpenApi(operation =>
        {
            operation.Summary = "Create a New Transaction";
            operation.Description = "Creates a new transaction based on the provided transaction record.";
            return operation;
        }).Produces<Transaction>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();
        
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
        }).WithName("UpdateTransaction")
            .WithOpenApi(operation =>
        {
            operation.Summary = "Update an Existing Transaction";
            operation.Description = "Updates an existing transaction based on the provided transaction ID and updated transaction data.";
            return operation;
        }).Produces<Transaction>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();
        
        app.MapDelete("/api/transactions/{id}", async (int id, TransactionService trService) =>
        {
            await trService.DeleteTransaction(id);
            return Results.NoContent();
        }).WithName("DeleteTransaction")
            .WithOpenApi(operation =>
        {
            operation.Summary = "Delete a Transaction";
            operation.Description = "Deletes a transaction based on its unique identifier.";
            return operation;
        }).Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();

        return app;
    }
}