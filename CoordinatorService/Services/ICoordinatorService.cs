using System;
using CoordinatorService.Dtos;

namespace CoordinatorService.Services;

public interface ICoordinatorService
{
    Task<TransferResult> TransferAsync(TransferRequest request);
}
