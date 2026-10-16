namespace FinancePlanner.Api.Domain.Entities;

public class Account
{
    public int AccountId { get; set; }
    
    public string AccountName { get; set; }  = string.Empty;
    
    public decimal Balance { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    public ICollection<Transaction> Transactions { get; set; }
        = new List<Transaction>();
}