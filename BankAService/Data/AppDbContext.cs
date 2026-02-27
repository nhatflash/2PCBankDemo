using BankAService.Models;
using Microsoft.EntityFrameworkCore;

namespace BankAService.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<PendingTransaction> PendingTransactions => Set<PendingTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.AccountNumber).IsUnique();
            entity.Property(u => u.Balance).HasColumnType("decimal(18,2)");
            entity.Property(u => u.LockedAmount).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<PendingTransaction>(entity =>
        {
            entity.HasKey(t => t.TransactionId);
            entity.Property(t => t.Amount).HasColumnType("decimal(18,2)");
            entity.Property(t => t.Type).HasConversion<string>();
            entity.Property(t => t.Status).HasConversion<string>();
        });
    }
}
