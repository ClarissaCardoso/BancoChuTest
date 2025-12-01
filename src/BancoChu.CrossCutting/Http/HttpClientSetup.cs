using Microsoft.Extensions.DependencyInjection;

namespace BancoChu.CrossCutting.Http
{
    public static class HttpClientSetup
    {
        public static IServiceCollection AddHttpClientSetup(this IServiceCollection services)
        {
            services.AddHttpClient("BrazilWorkingDayProvider");

            return services;
        }
    }
}