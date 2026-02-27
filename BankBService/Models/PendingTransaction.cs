using System;

namespace BankBService.Models;

public class PendingTransaction
{
    public Guid TransactionId { get; set; }

    public required string AccountNumber { get; set; }

    public required decimal Amount { get; set; }

    public required TransactionType Type { get; set; }

    public required TransactionStatus Status { get; set; }
}
