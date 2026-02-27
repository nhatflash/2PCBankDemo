using BankBService.Models;

namespace BankBService.Repositories;

public interface IUserRepository
{
    Task<User?> GetByAccountNumberAsync(string accountNumber);
    Task UpdateAsync(User user);
}
