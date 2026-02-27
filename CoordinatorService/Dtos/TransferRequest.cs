using System;

namespace CoordinatorService.Dtos;

public class TransferRequest
{
    public required string FromAccountNumber { get; set; }

    public required string ToAccountNumber { get; set; }

    public required decimal Amount { get; set; }
}
