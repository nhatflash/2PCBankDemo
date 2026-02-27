using BankAService.Data;
using BankAService.Models;
using Microsoft.EntityFrameworkCore;

namespace BankAService.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<User?> GetByAccountNumberAsync(string accountNumber)
        => _db.Users.FirstOrDefaultAsync(u => u.AccountNumber == accountNumber);

    public async Task UpdateAsync(User user)
    {
        _db.Users.Update(user);
        await _db.SaveChangesAsync();
    }
}
