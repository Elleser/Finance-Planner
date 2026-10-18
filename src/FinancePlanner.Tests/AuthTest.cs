namespace FinancePlanner.Tests;

public class AuthTest
{
    private readonly IPasswordHasher<User> _passwordHasher;

    private readonly ITestOutputHelper _testOutputHelper;

    public AuthTest(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
        _passwordHasher = new PasswordHasher<User>(Options.Create(new PasswordHasherOptions()));
    }
    
    [Fact]
    public void HashPassword_SamePassword_ReturnsDifferentHashes()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com"
        };

        const string password = "MyPassword123!";

        // Act
        var hash1 = _passwordHasher.HashPassword(user, password);
        var hash2 = _passwordHasher.HashPassword(user, password);
        
        // Assert
        _testOutputHelper.WriteLine(hash1);
        _testOutputHelper.WriteLine(hash2);
        Assert.NotEqual(hash1, hash2);
    }
}
