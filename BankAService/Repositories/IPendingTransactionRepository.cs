using BankAService.Models;

namespace BankAService.Repositories;

public interface IPendingTransactionRepository
{
    Task AddAsync(PendingTransaction transaction);
    Task<PendingTransaction?> GetByIdAsync(Guid transactionId);
    Task UpdateAsync(PendingTransaction transaction);
}
