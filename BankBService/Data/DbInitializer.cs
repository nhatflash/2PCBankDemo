using BankBService.Models;
using Microsoft.EntityFrameworkCore;

namespace BankBService.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.MigrateAsync();

        if (await db.Users.AnyAsync()) return;

        db.Users.AddRange(
            new User
            {
                AccountNumber = "BKB-001",
                FullName      = "Diana Prince",
                Balance       = 2000,
                LockedAmount  = 0,
                IsLocked      = false
            },
            new User
            {
                AccountNumber = "BKB-002",
                FullName      = "Edward Norton",
                Balance       = 8000,
                LockedAmount  = 0,
                IsLocked      = false
            },
            new User
            {
                AccountNumber = "BKB-003",
                FullName      = "Fiona Green",
                Balance       = 500,
                LockedAmount  = 0,
                IsLocked      = false
            }
        );

        await db.SaveChangesAsync();
    }
}
