using Task_11_Web_api.Contracts;
using Task_11_Web_api.DBConnectStuff;

namespace Task_11_Web_api.CRUDMethods;

public static class ExpenseCRUD
{
    public static WebApplication MapExpenseCRUDMethods(this WebApplication app)
    {
        app.MapPost("/api/expense_types", async (ContractRecords.ExpenseRecordRedactable newExpenseRecordRedactable, TransactionService trService) =>
        {
            var addedExpenseType = await trService.AddExpenseType(newExpenseRecordRedactable);
            return Results.Created($"/api/ExpenseType/{addedExpenseType.Id}", addedExpenseType);
        }).WithName("CreateExpenseType")
            .WithOpenApi(operation =>
        {
            operation.Summary = "Create a new Expense Type";
            operation.Description = "Creates a new expense type with the provided name and description.";
            return operation;
        }).Produces<Expense>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();
        
        app.MapGet("/api/expense_types", async (TransactionService trService) =>
        {
            var expenseTypes = await trService.GetExpenseTypes();
            return Results.Ok(expenseTypes);
        }).WithName("GetExpenseTypes")
            .WithOpenApi(operation =>
        {
            operation.Summary = "Get all Expense Types";
            operation.Description = "Retrieves a list of all expense types.";
            return operation;
        }).Produces<List<ContractRecords.ExpenseRecordFull>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();

        app.MapPut("/api/expense_types/{id}", async (int id, ContractRecords.ExpenseRecordRedactable updatedExpenseRecordRedactable, TransactionService trService) =>
        {
            if(await trService.TryUpdateExpenseType(id, updatedExpenseRecordRedactable) == false)
            {
                return Results.Problem(
                    detail: $"Could not find the expense type {id}",
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Expense type Not Found"
                );
            }
            
            return Results.Ok(updatedExpenseRecordRedactable);
        }).WithName("UpdateExpenseType")
            .WithOpenApi(operation =>
        {
            operation.Summary = "Update an existing Expense Type";
            operation.Description = "Updates the name and description of an existing expense type based on the provided ID.";
            return operation;
        }).Produces<ContractRecords.ExpenseRecordRedactable>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound)
            .RequireAuthorization();
        
        app.MapDelete("/api/expense_types/{id}", async (int id, int? replacementID, TransactionService trService) =>
        {
            if (replacementID.HasValue && replacementID.Value > 0)
            {
                await trService.DeleteExpenseType(id, replacementID.Value);
            }
            else
            {
                await trService.DeleteExpenseType(id);
            }
    
            return Results.Ok();
        }).WithName("DeleteExpenseType")
            .WithOpenApi(operation =>
        {
            operation.Summary = "Delete an Expense Type";
            operation.Description = "Deletes an existing expense type based on the provided ID. Optionally, a replacement ID can be provided to reassign transactions associated with the deleted expense type.";
            return operation;
        }).Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();
        
        return app;
    }
}