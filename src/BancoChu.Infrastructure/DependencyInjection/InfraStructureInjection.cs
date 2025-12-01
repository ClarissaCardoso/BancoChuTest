using BancoChu.Application.Interfaces;
using BancoChu.Domain.Repositories;
using BancoChu.Infrastructure.Data;
using BancoChu.Infrastructure.External;
using BancoChu.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BancoChu.Infrastructure
{
    public static class InfraStructureInjection
    {
        public static void Register(IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient<IWorkingDayProvider, BrazilWorkingDayProvider>();

            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
        }
    }
}