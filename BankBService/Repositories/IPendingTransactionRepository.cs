using BankBService.Models;

namespace BankBService.Repositories;

public interface IPendingTransactionRepository
{
    Task AddAsync(PendingTransaction transaction);
    Task<PendingTransaction?> GetByIdAsync(Guid transactionId);
    Task UpdateAsync(PendingTransaction transaction);
}
