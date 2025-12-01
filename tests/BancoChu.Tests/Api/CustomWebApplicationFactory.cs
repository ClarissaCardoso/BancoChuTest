using BancoChu.Infrastructure.Data;
using BancoChu.Tests.Utils;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using static BancoChu.Api.ProgramPartial;

namespace BancoChu.Tests.Api
{
    public class CustomWebApplicationFactory
        : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                // Remove contexto real
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>)
                );

                if (descriptor != null)
                    services.Remove(descriptor);

                // Adiciona InMemory
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseInMemoryDatabase("BancoChu_TestDB_Shared");
                });

                //// 🔹 Substitui autenticação (desativa JWT nos testes)
                //var authDescriptor = services.SingleOrDefault(
                //    d => d.ServiceType.FullName?.Contains("IAuthenticationService") == true
                //);
                //if (authDescriptor != null)
                //    services.Remove(authDescriptor);

                services.AddAuthentication(FakeAuthHandler.AuthenticationScheme)
                        .AddScheme<AuthenticationSchemeOptions, FakeAuthHandler>(
                            FakeAuthHandler.AuthenticationScheme, options => { });

                // Garante que o esquema fake é usado por padrão
                services.PostConfigure<Microsoft.AspNetCore.Authentication.AuthenticationOptions>(options =>
                {
                    options.DefaultAuthenticateScheme = FakeAuthHandler.AuthenticationScheme;
                    options.DefaultChallengeScheme = FakeAuthHandler.AuthenticationScheme;
                });

                // Inicializa banco
                var provider = services.BuildServiceProvider();
                using var scope = provider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();
            });
        }
    }
}
