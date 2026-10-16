namespace FinancePlanner.Api.Application.Interfaces;

public interface IUnitOfWork
{
    ITransactionRepository Transactions { get; }

    Task<int> SaveChangesAsync(
        CancellationToken ct = default);
}