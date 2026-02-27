using BankAService.Models;

namespace BankAService.Repositories;

public interface IUserRepository
{
    Task<User?> GetByAccountNumberAsync(string accountNumber);
    Task UpdateAsync(User user);
}
