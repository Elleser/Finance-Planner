using FinancePlanner.Api.Application.Interfaces;
using FinancePlanner.Api.Domain.Entities;
using FinancePlanner.Api.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace FinancePlanner.Api.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly FinanceDbContext _context;
    
    public TransactionRepository(FinanceDbContext context)
    {
        _context = context;
    }

    public Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return  _context.Transactions.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        await _context.Transactions.AddAsync(transaction, cancellationToken);
    }
}