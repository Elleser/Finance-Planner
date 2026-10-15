using FinancePlanner.Api.Application.Interfaces;
using FinancePlanner.Api.Infrastructure.Context;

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