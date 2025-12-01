using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using BancoChu.Application.Validators;

namespace BancoChu.CrossCutting.Validation
{
    public static class ValidationSetup
    {
        public static IServiceCollection AddValidationSetup(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(typeof(CreateTransferRequestValidator).Assembly);


            services.AddValidatorsFromAssemblyContaining<CreateAccountRequestValidator>();
            services.AddValidatorsFromAssemblyContaining<CreateTransferRequestValidator>();
            services.AddValidatorsFromAssemblyContaining<ManualCreditRequestValidator>();
            services.AddValidatorsFromAssemblyContaining<ManualDebitRequestValidator>();
            services.AddValidatorsFromAssemblyContaining<UpdateAccountRequestValidator>();

            return services;
        }
    }
}