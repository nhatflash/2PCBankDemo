using BankAService.Models;
using Microsoft.EntityFrameworkCore;

namespace BankAService.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.MigrateAsync();

        if (await db.Users.AnyAsync()) return;

        db.Users.AddRange(
            new User
            {
                AccountNumber = "BKA-001",
                FullName      = "Alice Johnson",
                Balance       = 5000,
                LockedAmount  = 0,
                IsLocked      = false
            },
            new User
            {
                AccountNumber = "BKA-002",
                FullName      = "Bob Smith",
                Balance       = 3000,
                LockedAmount  = 0,
                IsLocked      = false
            },
            new User
            {
                AccountNumber = "BKA-003",
                FullName      = "Charlie Brown",
                Balance       = 100,
                LockedAmount  = 0,
                IsLocked      = false
            }
        );

        await db.SaveChangesAsync();
    }
}
