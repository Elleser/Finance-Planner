using FinancePlanner.Api.Application.Interfaces;
using FinancePlanner.Api.Domain.Dtos;
using FinancePlanner.Api.Domain.Entities;

namespace FinancePlanner.Api.Application.Services;

public class TransactionService
{
    private readonly IUnitOfWork _unitOfWork;
    
    public TransactionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> CreateTransaction(TransactionDto transactionDto, CancellationToken cancellationToken)
    {
        var transaction = new Transaction
        {
            Amount = transactionDto.Amount,
            Type = transactionDto.Type,
        };

        await _unitOfWork.Transactions.AddAsync(transaction, cancellationToken);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return transaction.Id;
    }
}