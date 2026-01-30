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
        }).RequireAuthorization();
        
        app.MapGet("/api/expense_types", async (TransactionService trService) =>
        {
            var expenseTypes = await trService.GetExpenseTypes();
            return Results.Ok(expenseTypes);
        }).RequireAuthorization();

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
        }).RequireAuthorization();
        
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
        }).RequireAuthorization();
        
        return app;
    }
}