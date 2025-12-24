using FluentValidation;
using Task_11_Web_api.Contracts;

namespace Task_11_Web_api.DBConnectStuff.Validations;

public class PeriodReportValidation : AbstractValidator<PeriodReportValidationValues> 
{
    public PeriodReportValidation()
    {
        RuleFor(report => report.From)
            .LessThanOrEqualTo(report => report.To)
            .WithMessage("'From' date must be earlier than or equal to 'To' date.");

        RuleFor(report => report.From)
            .LessThanOrEqualTo(DateTime.Now)
            .WithMessage("'From' date cannot be in the future.");

        RuleFor(report => report.From).GreaterThanOrEqualTo(new DateTime(2000, 1, 1))
            .WithMessage("'From' date must be after January 1, 2000.");

        RuleFor(report => report.TotalIncome)
            .GreaterThanOrEqualTo(0).WithMessage("'TotalIncome' must be greater than or equal to 0.");

        RuleFor(report => report.TotalExpense).LessThanOrEqualTo(0)
            .WithMessage("'TotalExpense' must be greater than or equal to 0.");
    }
}

public record PeriodReportValidationValues(DateTime From, DateTime To, decimal TotalIncome, decimal TotalExpense);
