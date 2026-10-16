using FinancePlanner.Api.Domain.Enums;

namespace FinancePlanner.Api.Domain.Dtos;

public class TransactionDto
{
    public decimal Amount { get; set; }
    
    public TransactionType Type { get; set; }
    
    public string Description { get; set; }  = string.Empty;
}