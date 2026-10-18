using FinancePlanner.Api.Infrastructure.Persistence;

namespace FinancePlanner.Api.Infrastructure;

public sealed class UnitOfWork(
    FinanceDbContext context,
    ITransactionRepository transactions) : IUnitOfWork
{
    public ITransactionRepository Transactions { get; } = transactions;

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}