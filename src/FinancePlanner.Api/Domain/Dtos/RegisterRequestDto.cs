namespace FinancePlanner.Api.Domain.Dtos;

public class RegisterRequestDto
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}