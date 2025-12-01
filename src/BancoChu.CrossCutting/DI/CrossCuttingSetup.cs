using BancoChu.Application.Interfaces;
using BancoChu.Application.Services;
using BancoChu.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using BancoChu.CrossCutting.Http;
using BancoChu.CrossCutting.Authentication;
using BancoChu.CrossCutting.Validation;
using BancoChu.CrossCutting.Versioning;
using Microsoft.Extensions.Configuration;
using BancoChu.CrossCutting.Logging;

namespace BancoChu.CrossCutting.DI;

public static class CrossCuttingSetup
{
    public static IServiceCollection AddCrossCuttingSetup(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMemoryCache();

        services.AddValidationSetup();

        services.AddLoggingSetup();

        services.AddApiVersioningSetup();

        services.AddHttpClientSetup();

        services.AddAuthenticationSetup(configuration);

        RegisterServices(services);

        InfraStructureInjection.Register(services, configuration);

        return services;
    }

    public static void RegisterServices(IServiceCollection services)
    {
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ITransferService, TransferService>();
        services.AddScoped<IStatementService, StatementService>();
    }
}