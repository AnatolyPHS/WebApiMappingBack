using Task_11_Web_api.Contracts;
using Task_11_Web_api.DBConnectStuff;

namespace Task_11_Web_api.CRUDMethods;

public static class Reports
{
    public static WebApplication MapReportMethods(this WebApplication app)
    {
        app.MapGet("/api/reports/day_summary", async (DateTime date, int walletID, TransactionService trService) =>
        {
            ContractRecords.DailyReport report = await trService.GenerateSummaryReport(date, walletID);
            return Results.Ok(report);
        }).RequireAuthorization();
        
        app.MapGet("/api/reports/period_summary",async (DateTime from, DateTime to, int walletID, TransactionService trService) =>
        {
            ContractRecords.PeriodReport report = await trService.GenerateSummaryReport(from, to, walletID);
            return Results.Ok(report);
        }).RequireAuthorization();

        app.MapPost("api/report", async (ContractRecords.ReportRequest request, TransactionService trService) =>
        {
            DateTime from = request.DateFrom ?? DateTime.Now;
            DateTime to = request.DateTo ?? DateTime.Now;
            
            ContractRecords.PeriodReport report = await trService.GenerateSummaryReport(from, to, request.WalletID);
            return Results.Ok(report);
        }).RequireAuthorization();
        
        return app;
    }
}
