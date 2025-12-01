using BancoChu.Application.DTOs.Accounts;
using FluentValidation;

namespace BancoChu.Application.Validators
{
    public class UpdateAccountRequestValidator : AbstractValidator<UpdateAccountRequest>
    {
        public UpdateAccountRequestValidator()
        {
            RuleFor(x => x.HolderName)
            .Must(name =>
            {
                if (string.IsNullOrWhiteSpace(name))
                    return true;

                var parts = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                return parts.Length >= 2 && parts.All(p => p.Length >= 2);
            })
            .WithMessage("Holder name must contain first name and last name, each with at least 2 characters.");
        }
    }
}