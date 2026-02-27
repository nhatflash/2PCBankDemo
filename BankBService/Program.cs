using BankBService.Data;
using BankBService.Repositories;
using BankBService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var bankBConnectionStr = builder.Configuration.GetConnectionString("BankBConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(bankBConnectionStr);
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
