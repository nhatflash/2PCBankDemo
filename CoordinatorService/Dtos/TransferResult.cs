using System;

namespace CoordinatorService.Dtos;

public class TransferResult
{
    public bool Success { get; set; }

    public required string Message { get; set; }
}
