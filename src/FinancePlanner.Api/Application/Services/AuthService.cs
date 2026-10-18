using Microsoft.AspNetCore.Identity;

namespace FinancePlanner.Api.Application.Services;

public class AuthService
{
    private readonly FinanceDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthService(FinanceDbContext context, IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<Guid> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken)
    {
        var exists = await _context.Users
            .AnyAsync(e => e.Email == request.Email, cancellationToken: cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException("Такой пользователь существует");
        }

        var user = new User()
        {
            Id = Guid.NewGuid(),
            Email = request.Email
        };
        
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        _context.Users.Add(user);
        
        await _context.SaveChangesAsync(cancellationToken);
        return user.Id;
    }
}