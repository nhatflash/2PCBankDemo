using BankAService.Models;
using BankAService.Repositories;
using Grpc.Core;

namespace BankAService.Services;

public class BankTransactionService : BankTransaction.BankTransactionBase
{
    private readonly IUserRepository _userRepository;
    private readonly IPendingTransactionRepository _pendingTransactionRepository;

    public BankTransactionService(IUserRepository userRepository, IPendingTransactionRepository pendingTransactionRepository)
    {
        _userRepository = userRepository;
        _pendingTransactionRepository = pendingTransactionRepository;
    }

    public override async Task<PrepareResponse> Prepare(PrepareRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.TransactionId, out Guid transactionId))
        {
            return new PrepareResponse { Vote = false, Reason = "Invalid transaction Id" };
        }

        User? user = await _userRepository.GetByAccountNumberAsync(request.AccountNumber);
        if (user is null)
        {
            return new PrepareResponse { Vote = false, Reason = "User not found" };
        }

        if (user.IsLocked)
        {
            return new PrepareResponse { Vote = false, Reason = "Account is locked" };
        }

        if (request.Type == TransactionType.Debit && user.Balance < (decimal)request.Amount)
        {
            return new PrepareResponse { Vote = false, Reason = "Insufficient funds" };
        }

        user.IsLocked = true;
        user.LockedAmount = (decimal)request.Amount;
        await _userRepository.UpdateAsync(user);

        await _pendingTransactionRepository.AddAsync(new PendingTransaction
        {
            TransactionId = transactionId,
            AccountNumber = request.AccountNumber,
            Amount        = (decimal)request.Amount,
            Type          = request.Type,
            Status        = TransactionStatus.Prepared
        });

        return new PrepareResponse { Vote = true };
    }

    public override async Task<CommitRollbackResponse> Commit(CommitRollbackRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.TransactionId, out Guid transactionId))
        {
            return new CommitRollbackResponse { Success = false, Message = "Invalid transactionId" };
        }

        PendingTransaction? txn = await _pendingTransactionRepository.GetByIdAsync(transactionId);
        if (txn is null)
        {
            return new CommitRollbackResponse { Success = false, Message = "Transaction not found" };
        }

        User? user = await _userRepository.GetByAccountNumberAsync(txn.AccountNumber);
        if (user is null)
        {
            return new CommitRollbackResponse { Success = false, Message = "User not found" };
        }

        if (txn.Type == TransactionType.Debit)
            user.Balance -= txn.Amount;
        else
            user.Balance += txn.Amount;

        user.IsLocked = false;
        user.LockedAmount = 0;
        await _userRepository.UpdateAsync(user);

        txn.Status = TransactionStatus.Committed;
        await _pendingTransactionRepository.UpdateAsync(txn);

        return new CommitRollbackResponse { Success = true };
    }

    public override async Task<CommitRollbackResponse> Rollback(CommitRollbackRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.TransactionId, out Guid transactionId))
        {
            return new CommitRollbackResponse { Success = false, Message = "Invalid transactionId" };
        }

        PendingTransaction? txn = await _pendingTransactionRepository.GetByIdAsync(transactionId);
        if (txn is null)
        {
            return new CommitRollbackResponse { Success = false, Message = "No transaction found" };
        }

        User? user = await _userRepository.GetByAccountNumberAsync(txn.AccountNumber);
        if (user is null)
        {
            return new CommitRollbackResponse { Success = false, Message = "No user found" };
        }

        user.IsLocked = false;
        user.LockedAmount = 0;
        await _userRepository.UpdateAsync(user);

        txn.Status = TransactionStatus.Rollbacked;
        await _pendingTransactionRepository.UpdateAsync(txn);

        return new CommitRollbackResponse { Success = true };
    }
}
