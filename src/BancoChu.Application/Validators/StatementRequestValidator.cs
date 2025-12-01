using BancoChu.Application.DTOs.Statements;
using BancoChu.Application.DTOs.Transfers;
using FluentValidation;

namespace BancoChu.Application.Validators
{
    public class StatementRequestValidator : AbstractValidator<GetStatementRequest>
    {
        public StatementRequestValidator()
        {
            RuleFor(x => x.AccountId)
                .NotEmpty().WithMessage("AccountId is required.");

            RuleFor(x => x.StartDate)
                .LessThanOrEqualTo(x => x.EndDate)
                .When(x => x.StartDate.HasValue && x.EndDate.HasValue)
                .WithMessage("StartDate must be earlier than EndDate.");
        }
    }
}