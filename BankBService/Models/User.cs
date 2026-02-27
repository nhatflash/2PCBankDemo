using System;

namespace BankBService.Models;

public class User
{   
    public long Id { get; set; }

    public required string AccountNumber { get; set; }

    public required string FullName { get; set; }

    public decimal Balance { get; set; }

    public decimal LockedAmount { get; set; }

    public bool IsLocked { get; set; }
}
