namespace FinancePlanner.Api.Application.Interfaces;

/// <summary>
/// Контракт для работы с базой данных транзакций
/// </summary>
public interface ITransactionRepository
{
    /// <summary>
    /// Получение транзакции по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор транзакции</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Сущность транзакции</returns>
    Task<Transaction?> GetByIdAsync(Guid id,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Добавление транзакции в системе
    /// </summary>
    /// <param name="transaction">Транзакция(Доходы/Расходы)</param>
    /// <param name="cancellationToken">Токен отмены</param>
    Task AddAsync(Transaction transaction, 
        CancellationToken cancellationToken = default);
}