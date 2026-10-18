namespace FinancePlanner.Api.Application.Services;

public class TransactionService(IUnitOfWork unitOfWork)
{
    public async Task<Guid> CreateTransaction(TransactionDto transactionDto, CancellationToken cancellationToken)
    {
        var transaction = new Transaction
        {
            Amount = transactionDto.Amount,
            Type = transactionDto.Type,
        };

        await unitOfWork.Transactions.AddAsync(transaction, cancellationToken);
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return transaction.Id;
    }
}