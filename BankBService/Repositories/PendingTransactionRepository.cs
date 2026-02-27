using BankBService.Data;
using BankBService.Models;
using Microsoft.EntityFrameworkCore;

namespace BankBService.Repositories;

public class PendingTransactionRepository : IPendingTransactionRepository
{
    private readonly AppDbContext _db;

    public PendingTransactionRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(PendingTransaction transaction)
    {
        _db.PendingTransactions.Add(transaction);
        await _db.SaveChangesAsync();
    }

    public Task<PendingTransaction?> GetByIdAsync(Guid transactionId)
        => _db.PendingTransactions.FirstOrDefaultAsync(t => t.TransactionId == transactionId);

    public async Task UpdateAsync(PendingTransaction transaction)
    {
        _db.PendingTransactions.Update(transaction);
        await _db.SaveChangesAsync();
    }
}
