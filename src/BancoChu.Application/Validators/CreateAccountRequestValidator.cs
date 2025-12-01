using BancoChu.Application.DTOs.Accounts;
using FluentValidation;
using System.Text.RegularExpressions;

namespace BancoChu.Application.Validators
{
    public class CreateAccountRequestValidator : AbstractValidator<CreateAccountRequest>
    {
        public CreateAccountRequestValidator()
        {
            RuleFor(x => x.HolderName)
                .NotEmpty().WithMessage("Holder name is required.")
                .Must(name =>
                {
                    var parts = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    return parts.Length >= 2 && parts.All(p => p.Length >= 2);
                })
            .WithMessage("Holder name must contain first name and last name, each with at least 2 characters.");

            RuleFor(x => x.Document)
                .NotEmpty().WithMessage("Document is required.")
                .Must(BeValidCpfOrCnpj).WithMessage("Document must be a valid CPF or CNPJ.");

            RuleFor(x => x.AccountNumber)
                .NotEmpty()
                .WithMessage("Account number is required.");
        }
        private bool BeValidCpfOrCnpj(string document)
        {
            if (string.IsNullOrWhiteSpace(document)) return false;

            document = Regex.Replace(document, @"[^\d]", "");

            if (document.Length == 11) return IsValidCpf(document);
            if (document.Length == 14) return IsValidCnpj(document);

            return false;
        }

        private bool IsValidCpf(string cpf)
        {
            if (cpf.Length != 11 || new string(cpf[0], 11) == cpf)
                return false;

            int[] mult1 = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] mult2 = { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            var tempCpf = cpf.Substring(0, 9);
            int sum = 0;
            for (int i = 0; i < 9; i++)
                sum += int.Parse(tempCpf[i].ToString()) * mult1[i];

            int remainder = sum % 11;
            int digit1 = remainder < 2 ? 0 : 11 - remainder;

            tempCpf += digit1;
            sum = 0;
            for (int i = 0; i < 10; i++)
                sum += int.Parse(tempCpf[i].ToString()) * mult2[i];

            remainder = sum % 11;
            int digit2 = remainder < 2 ? 0 : 11 - remainder;

            return cpf.EndsWith(digit1.ToString() + digit2.ToString());
        }

        private bool IsValidCnpj(string cnpj)
        {
            if (cnpj.Length != 14 || new string(cnpj[0], 14) == cnpj)
                return false;

            int[] mult1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] mult2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            var tempCnpj = cnpj.Substring(0, 12);
            int sum = 0;
            for (int i = 0; i < 12; i++)
                sum += int.Parse(tempCnpj[i].ToString()) * mult1[i];

            int remainder = sum % 11;
            int digit1 = remainder < 2 ? 0 : 11 - remainder;

            tempCnpj += digit1;
            sum = 0;
            for (int i = 0; i < 13; i++)
                sum += int.Parse(tempCnpj[i].ToString()) * mult2[i];

            remainder = sum % 11;
            int digit2 = remainder < 2 ? 0 : 11 - remainder;

            return cnpj.EndsWith(digit1.ToString() + digit2.ToString());
        }
    }
}