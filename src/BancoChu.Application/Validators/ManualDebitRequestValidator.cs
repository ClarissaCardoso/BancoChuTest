using BancoChu.Application.DTOs.Accounts;
using FluentValidation;

namespace BancoChu.Application.Validators
{
    public class ManualDebitRequestValidator : AbstractValidator<ManualDebitRequest>
    {
        public ManualDebitRequestValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Amount must be greater than zero.")
                .LessThanOrEqualTo(100_000).WithMessage("Transfer amount cannot exceed 100,000.");
        }
    }
}