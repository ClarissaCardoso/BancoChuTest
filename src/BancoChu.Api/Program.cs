using BancoChu.Api.Extensions;
using BancoChu.CrossCutting.DI;
using BancoChu.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

Console.WriteLine("Iniciando BancoChu API...");

builder.Services.AddApiConfiguration();
builder.Services.AddCrossCuttingSetup(builder.Configuration);

var app = builder.Build();

Console.WriteLine($"Ambiente: {app.Environment.EnvironmentName}");

try
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    Console.WriteLine("Aplicando migrações do banco de dados...");
    db.Database.Migrate();
    Console.WriteLine("Migrações aplicadas");
}
catch (Exception ex)
{
    Console.WriteLine($"Migration failed: {ex.Message}");
}

app.UseAuthentication();
app.UseAuthorization();

app.UseApiConfiguration(app.Environment);

app.MapApiEndpoints();

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("API inicializada");
Console.ResetColor();

app.Run();