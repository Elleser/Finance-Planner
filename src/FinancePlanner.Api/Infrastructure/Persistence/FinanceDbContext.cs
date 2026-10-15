using FinancePlanner.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinancePlanner.Api.Infrastructure.Context;

public class FinanceDbContext : DbContext
{
    public FinanceDbContext(DbContextOptions<FinanceDbContext> options) : base(options)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
    }
    
    public DbSet<Account>  Accounts { get; set; }
    
    public DbSet<Transaction>  Transactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Transaction>(entity =>
        {
            // Связь Account -> Transactions (один ко многим)
            entity.HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            // Точность денежного значения
            entity.Property(t => t.Amount)
                .HasPrecision(18, 2);
        });
    }
    
    
}