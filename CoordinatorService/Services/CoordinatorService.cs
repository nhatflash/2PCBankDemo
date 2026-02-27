using System;
using CoordinatorService.Dtos;
using Grpc.Net.Client;

namespace CoordinatorService.Services;

public class CoordinatorService : ICoordinatorService
{
    private readonly BankTransaction.BankTransactionClient _bankAClient;
    private readonly BankTransaction.BankTransactionClient _bankBClient;

    public CoordinatorService(IConfiguration configuration)
    {
        GrpcChannel bankAChannel = GrpcChannel.ForAddress(configuration["BankA:Url"]!);
        GrpcChannel bankBChannel = GrpcChannel.ForAddress(configuration["BankB:Url"]!);
        _bankAClient = new BankTransaction.BankTransactionClient(bankAChannel);
        _bankBClient = new BankTransaction.BankTransactionClient(bankBChannel);
    }

    public async Task<TransferResult> TransferAsync(TransferRequest request)
    {
        string transactionId = Guid.NewGuid().ToString();

        // Phase 1 (Prepare)
        PrepareResponse prepareA = await _bankAClient.PrepareAsync(new PrepareRequest
        {
            TransactionId = transactionId,
            AccountNumber = request.FromAccountNumber,
            Amount = (double)request.Amount,
            Type = TransactionType.Debit
        });
        
        PrepareResponse prepareB = await _bankBClient.PrepareAsync(new PrepareRequest
        {
            TransactionId = transactionId,
            AccountNumber = request.ToAccountNumber,
            Amount = (double)request.Amount,
            Type = TransactionType.Credit
        });

        CommitRollbackRequest commitReq = new CommitRollbackRequest
        {
            TransactionId = transactionId
        };

        // Phase 2 (Commit or Rollback)
        if (prepareA.Vote && prepareB.Vote)
        {
            await _bankAClient.CommitAsync(commitReq);
            await _bankBClient.CommitAsync(commitReq);
            return new TransferResult
            {
                Success = true,
                Message = "Transfer completed successfully"
            };
        } else
        {
            string reason = prepareA.Reason;
            if (prepareA.Vote)
            {
                await _bankAClient.RollbackAsync(commitReq);
                reason = prepareB.Reason;
            }
            if (prepareB.Vote)
            {
                await _bankBClient.RollbackAsync(commitReq);
            }

            return new TransferResult
            {
                Success = false,
                Message = $"Transfer failed: {reason}"
            };
            
        }
    }
}
