using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BancoChu.CrossCutting.Logging
{
    public static class LoggingSetup
    {
        public static IServiceCollection AddLoggingSetup(this IServiceCollection services)
        {
            services.AddLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.AddDebug();
                logging.SetMinimumLevel(LogLevel.Information);
            });

            return services;
        }
    }
}