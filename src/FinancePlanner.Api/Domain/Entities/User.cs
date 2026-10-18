namespace FinancePlanner.Api.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;

    public ICollection<Account> Accounts { get; set; }
        = new List<Account>();
}