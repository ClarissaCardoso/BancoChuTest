using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace BancoChu.Application.Validators
{
    public static class ValidatorRegistration
    {
        public static IServiceCollection AddAppValidators(this IServiceCollection services)
        {
            // procura automaticamente todos os AbstractValidator<> no assembly
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            return services;
        }
    }
}