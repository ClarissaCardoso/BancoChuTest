using BancoChu.Application.DTOs.Transfers;
using FluentValidation;

namespace BancoChu.Application.Validators
{
    public class CreateTransferRequestValidator : AbstractValidator<CreateTransferRequest>
    {
        public CreateTransferRequestValidator()
        {
            RuleFor(x => x.SourceAccountId)
                .NotEmpty().WithMessage("SourceAccountId is required.");

            RuleFor(x => x.TargetAccountId)
                .NotEmpty().WithMessage("TargetAccountId is required.")
                .NotEqual(x => x.SourceAccountId).WithMessage("Source and target accounts must be different.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Amount must be greater than zero.")
                .LessThanOrEqualTo(100000).WithMessage("Transfer amount cannot exceed 100,000."); 
        }
    }
}