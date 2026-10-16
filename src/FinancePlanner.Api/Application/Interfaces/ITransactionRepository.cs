using FinancePlanner.Api.Domain.Entities;

namespace FinancePlanner.Api.Application.Interfaces;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(Guid id,
        CancellationToken cancellationToken = default);
    
    Task AddAsync(Transaction transaction, 
        CancellationToken cancellationToken = default);
}