using BankAService.Data;
using BankAService.Repositories;
using BankAService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var bankAConnectionStr = builder.Configuration.GetConnectionString("BankAConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(bankAConnectionStr);
});
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPendingTransactionRepository, PendingTransactionRepository>();

builder.Services.AddGrpc();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbInitializer.SeedAsync(db);
}

app.MapGrpcService<BankTransactionService>();

app.Run();
