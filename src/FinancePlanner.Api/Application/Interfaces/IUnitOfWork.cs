namespace FinancePlanner.Api.Application.Interfaces;

/// <summary>
/// Контракт для работы со всеми базами данных
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Транзакции
    /// </summary>
    ITransactionRepository Transactions { get; }

    /// <summary>
    /// Сохранение изменений
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Код операции</returns>
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}