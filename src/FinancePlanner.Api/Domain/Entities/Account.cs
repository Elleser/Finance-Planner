namespace FinancePlanner.Api.Domain.Entities;

public class Account
{
    public Guid AccountId { get; set; }
    
    public string AccountName { get; set; }  = string.Empty;
    
    public decimal Balance { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    public Guid UserId { get; set; }
    
    public User User { get; set; } = null!;
    
    public ICollection<Transaction> Transactions { get; set; }
        = new List<Transaction>();
}